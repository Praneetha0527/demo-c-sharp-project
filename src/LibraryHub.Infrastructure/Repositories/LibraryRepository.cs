using System.Data.Common;
using System.Text;
using System.Text.Json;
using Dapper;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Exceptions;
using LibraryHub.Application.Interfaces;

namespace LibraryHub.Infrastructure.Repositories;

public partial class LibraryRepository(
    IDbConnectionFactory dbConnectionFactory, IPasswordService passwordService) : ILibraryRepository
{
    private sealed record RecordDefinition(
        string Table, string Key, string MenuCode, string Columns, bool TracksActor = false)
    {
        public string Snapshot(string alias) => $"to_jsonb({alias}) - 'password_hash'";
    }

    // These definitions are the sole source of interpolated SQL identifiers.
    private static RecordDefinition Define(LibraryModule module) => module switch
    {
        LibraryModule.Category => new("categories", "category_id", "CATEGORY_MASTER",
            "category_name description is_active", true),
        LibraryModule.Author => new("authors", "author_id", "AUTHOR_MASTER",
            "author_name nationality biography is_active", true),
        LibraryModule.Book => new("books", "book_id", "BOOK_MASTER",
            "book_title isbn category_id author_id publisher publication_year total_quantity shelf_location description is_active", true),
        LibraryModule.Member => new("members", "member_id", "MEMBER_MASTER",
            "member_code full_name email phone address joined_date is_active", true),
        LibraryModule.Role => new("roles", "role_id", "ROLE_MANAGEMENT",
            "role_name description is_active"),
        LibraryModule.Menu => new("menus", "menu_id", "MENU_MANAGEMENT",
            "menu_code menu_name parent_menu_id route_path icon_name display_order is_active"),
        LibraryModule.User => new("users", "user_id", "USER_MANAGEMENT",
            "username full_name email is_active"),
        _ => throw new ArgumentOutOfRangeException(nameof(module))
    };

    public Task<JsonElement> GetRecordsAsync(LibraryModule module)
    {
        var definition = Define(module);
        var details = module switch
        {
            LibraryModule.Book => """
                 || jsonb_build_object('category_name', c.category_name, 'author_name', a.author_name,
                     'available_quantity', v.available_quantity)
                """,
            LibraryModule.User => """
                 || jsonb_build_object('role_ids', ARRAY(
                     SELECT ur.role_id FROM public.user_roles ur
                     WHERE ur.user_id = item.user_id ORDER BY ur.role_id))
                """,
            _ => ""
        };
        var joins = module == LibraryModule.Book ? """
            JOIN public.categories c USING (category_id)
            JOIN public.authors a USING (author_id)
            JOIN public.book_availability v USING (book_id)
            """ : "";

        return ReadJsonAsync($"""
            SELECT COALESCE(jsonb_agg(({definition.Snapshot("item")}) {details}
                ORDER BY item.{definition.Key}), '[]'::jsonb)::text
            FROM public.{definition.Table} item {joins}
            """);
    }

    public async Task<int> SaveRecordAsync(LibraryModule module, int? id, LibraryRecordRequest request, int actorId)
    {
        var definition = Define(module);
        var columns = definition.Columns.Split(' ').ToList();
        var parameters = new DynamicParameters();
        parameters.Add("Id", id);
        parameters.Add("ActorId", actorId);

        foreach (var column in columns)
        {
            var property = string.Concat(column.Split('_').Select(part => char.ToUpperInvariant(part[0]) + part[1..]));
            var value = request.GetType().GetProperty(property)!.GetValue(request);
            if (value is string input)
            {
                var trimmed = input.Trim();
                value = trimmed.Length == 0 ? null : trimmed;
            }
            parameters.Add(column, value is DateOnly date ? date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) : value);
        }

        if (request is CreateUserRequest user)
        {
            columns.Add("password_hash");
            parameters.Add("password_hash", HashTemporaryPassword(user.Password));
        }
        if (module == LibraryModule.Menu && id.HasValue)
            columns.Remove("menu_code");

        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        if (module is LibraryModule.Menu or LibraryModule.Role or LibraryModule.User)
            await LockAdministrationAsync(transaction);

        var before = id.HasValue ? await ReadSnapshotAsync(transaction, definition, id.Value) : null;
        if (request is MenuRequest menu)
            await ValidateMenuAsync(transaction, id, menu);
        if (request is BookRequest book)
            await ValidateBookAsync(transaction, id, book);

        int recordId;
        if (id.HasValue)
        {
            var assignments = columns.Select(column => $"{column} = {ValueExpression(column)}");
            var actor = definition.TracksActor ? ", updated_by = @ActorId" : "";
            var update = $"""
                UPDATE public.{definition.Table}
                SET {string.Join(", ", assignments)}, updated_at = CURRENT_TIMESTAMP {actor}
                WHERE {definition.Key} = @Id
                """;
            await connection.ExecuteAsync(update, parameters, transaction);
            recordId = id.Value;
        }
        else
        {
            var values = columns.Select(ValueExpression).ToList();
            if (definition.TracksActor)
            {
                columns.Add("created_by");
                values.Add("@ActorId");
            }
            var insert = $"""
                INSERT INTO public.{definition.Table} ({string.Join(", ", columns)})
                VALUES ({string.Join(", ", values)}) RETURNING {definition.Key}
                """;
            recordId = await connection.QuerySingleAsync<int>(insert, parameters, transaction);
        }

        var after = await ReadSnapshotAsync(transaction, definition, recordId);
        await AuditWriter.WriteAsync(transaction, actorId, definition.MenuCode, id.HasValue ? "MODIFY" : "NEW",
            definition.Table, recordId.ToString(), before, after);
        if (module is LibraryModule.Menu or LibraryModule.Role or LibraryModule.User)
            await EnsureAdministratorAsync(transaction);
        await transaction.CommitAsync();
        return recordId;
    }

    private static string ValueExpression(string column) =>
        column == "joined_date" ? "CAST(@joined_date AS date)" : $"@{column}";

    private static async Task<string> ReadSnapshotAsync(
        DbTransaction transaction, RecordDefinition definition, int id)
    {
        var sql = $"""
            SELECT ({definition.Snapshot("item")})::text
            FROM public.{definition.Table} item
            WHERE {definition.Key} = @Id FOR UPDATE
            """;
        return await transaction.Connection!.QuerySingleOrDefaultAsync<string>(
            sql, new { Id = id }, transaction) ?? throw new BusinessValidationException("Record was not found.");
    }

    private async Task<JsonElement> ReadJsonAsync(string sql, object? parameters = null)
    {
        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        var json = await connection.QuerySingleAsync<string>(sql, parameters);
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private string HashTemporaryPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || Encoding.UTF8.GetByteCount(password) > 72)
            throw new BusinessValidationException("Use at least 8 characters and at most 72 UTF-8 bytes.");
        return passwordService.HashPassword(password);
    }

    private static async Task ValidateBookAsync(DbTransaction transaction, int? id, BookRequest request)
    {
        if (!id.HasValue)
            return;
        var count = await transaction.Connection!.QuerySingleAsync<int>("""
            SELECT count(*)::integer FROM public.book_issues WHERE book_id = @Id AND status = 'ISSUED'
            """, new { Id = id }, transaction);
        if (request.TotalQuantity < count)
            throw new BusinessValidationException("Quantity cannot be lower than the number of outstanding loans.");
    }

    public Task<JsonElement> GetBookOptionsAsync() => ReadJsonAsync("""
        SELECT jsonb_build_object(
            'categories', (SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'id', category_id, 'label', category_name, 'active', is_active) ORDER BY category_name), '[]') FROM public.categories),
            'authors', (SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'id', author_id, 'label', author_name, 'active', is_active) ORDER BY author_name), '[]') FROM public.authors)
        )::text
        """);
}
