using System.Data.Common;
using System.Globalization;
using System.Text.Json;
using Dapper;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Exceptions;

namespace LibraryHub.Infrastructure.Repositories;

public partial class LibraryRepository
{
    private static readonly RecordDefinition Issues = new("book_issues", "issue_id", "BOOK_ISSUE", "");

    public Task<JsonElement> GetDashboardAsync() => ReadJsonAsync("""
        SELECT jsonb_build_object(
            'book_titles', (SELECT count(*) FROM public.books WHERE is_active),
            'available_copies', (SELECT COALESCE(sum(available_quantity), 0) FROM public.book_availability WHERE is_active),
            'active_members', (SELECT count(*) FROM public.members WHERE is_active),
            'out_on_loan', (SELECT count(*) FROM public.book_issues WHERE status = 'ISSUED'),
            'overdue', (SELECT count(*) FROM public.book_issues WHERE status = 'ISSUED' AND due_date < CURRENT_DATE),
            'returned', (SELECT count(*) FROM public.book_issues WHERE status = 'RETURNED')
        )::text
        """);

    public Task<JsonElement> GetIssuesAsync(bool returns) => ReadJsonAsync("""
        SELECT COALESCE(jsonb_agg(to_jsonb(d) || jsonb_build_object(
            'issue_remarks', i.issue_remarks, 'return_remarks', i.return_remarks)
            ORDER BY CASE WHEN @Returns AND d.status = 'ISSUED' THEN 0 ELSE 1 END, d.issue_id DESC), '[]')::text
        FROM public.book_issue_details d JOIN public.book_issues i USING (issue_id)
        """, new { Returns = returns });

    public Task<JsonElement> GetIssueOptionsAsync() => ReadJsonAsync("""
        SELECT jsonb_build_object(
            'books', (SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'id', book_id, 'label', concat(book_title, ' (', available_quantity, ' available)'))
                ORDER BY book_title), '[]') FROM public.book_availability
                WHERE is_active AND available_quantity > 0),
            'members', (SELECT COALESCE(jsonb_agg(jsonb_build_object(
                'id', member_id, 'label', concat(full_name, ' · ', member_code)) ORDER BY full_name), '[]')
                FROM public.members WHERE is_active)
        )::text
        """);

    public async Task<int> CreateIssueAsync(CreateIssueRequest request, int actorId)
    {
        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        // Serialize checkout and stock edits for the same book.
        var bookActive = await connection.QuerySingleOrDefaultAsync<bool?>("""
            SELECT is_active FROM public.books WHERE book_id = @BookId FOR UPDATE
            """, new { request.BookId }, transaction);
        if (bookActive != true)
            throw new BusinessValidationException("Choose an active book.");

        var available = await connection.QuerySingleAsync<int>("""
            SELECT available_quantity FROM public.book_availability WHERE book_id = @BookId
            """, new { request.BookId }, transaction);
        if (available < 1)
            throw new BusinessValidationException("No copy is available.");

        var memberActive = await connection.QuerySingleOrDefaultAsync<bool?>("""
            SELECT is_active FROM public.members WHERE member_id = @MemberId FOR SHARE
            """, new { request.MemberId }, transaction);
        if (memberActive != true)
            throw new BusinessValidationException("Choose an active member.");

        var id = await connection.QuerySingleAsync<int>("""
            INSERT INTO public.book_issues
                (issue_code, book_id, member_id, due_date, issue_remarks, issued_by)
            VALUES (@Code, @BookId, @MemberId, CAST(@DueDate AS date), @Remarks, @ActorId)
            RETURNING issue_id
            """, new
        {
            Code = $"ISS-{Guid.NewGuid():N}"[..28].ToUpperInvariant(),
            request.BookId,
            request.MemberId,
            DueDate = FormatDate(request.DueDate),
            Remarks = request.IssueRemarks?.Trim(),
            ActorId = actorId
        }, transaction);

        await WriteIssueAuditAsync(transaction, actorId, id, "BOOK_ISSUE", "ISSUE", null);
        await transaction.CommitAsync();
        return id;
    }

    public Task UpdateIssueAsync(int id, UpdateIssueRequest request, int actorId) =>
        ChangeOpenIssueAsync(id, actorId, "BOOK_ISSUE", "MODIFY", """
            UPDATE public.book_issues SET due_date = CAST(@DueDate AS date),
                issue_remarks = @Remarks, updated_by = @ActorId, updated_at = CURRENT_TIMESTAMP
            WHERE issue_id = @Id AND status = 'ISSUED'
            """, new { Id = id, ActorId = actorId, DueDate = FormatDate(request.DueDate),
                Remarks = request.IssueRemarks?.Trim() });

    public Task ReturnIssueAsync(int id, ReturnIssueRequest request, int actorId) =>
        ChangeOpenIssueAsync(id, actorId, "BOOK_RETURN", "RETURN", """
            UPDATE public.book_issues SET status = 'RETURNED', return_date = CURRENT_DATE,
                returned_by = @ActorId, return_remarks = @Remarks,
                updated_by = @ActorId, updated_at = CURRENT_TIMESTAMP
            WHERE issue_id = @Id AND status = 'ISSUED'
            """, new { Id = id, ActorId = actorId, Remarks = request.ReturnRemarks?.Trim() });

    private async Task ChangeOpenIssueAsync(int id, int actorId, string menuCode, string action,
        string sql, object parameters)
    {
        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var before = await ReadSnapshotAsync(transaction, Issues, id);
        if (await connection.ExecuteAsync(sql, parameters, transaction) != 1)
            throw new BusinessValidationException("This loan has already been returned.");
        await WriteIssueAuditAsync(transaction, actorId, id, menuCode, action, before);
        await transaction.CommitAsync();
    }

    private static async Task WriteIssueAuditAsync(DbTransaction transaction, int actorId, int id,
        string menuCode, string action, string? before)
    {
        var after = await ReadSnapshotAsync(transaction, Issues, id);
        await AuditWriter.WriteAsync(transaction, actorId, menuCode, action, Issues.Table,
            id.ToString(), before, after);
    }

    private static string? FormatDate(DateOnly? date) =>
        date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
