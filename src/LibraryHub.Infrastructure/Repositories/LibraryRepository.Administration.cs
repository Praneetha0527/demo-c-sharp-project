using System.Data.Common;
using System.Text.Json;
using System.Text.RegularExpressions;
using Dapper;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Exceptions;
using LibraryHub.Application.Interfaces;

namespace LibraryHub.Infrastructure.Repositories;

public partial class LibraryRepository
{
    public Task<JsonElement> GetRoleOptionsAsync() => ReadJsonAsync("""
        SELECT COALESCE(jsonb_agg(jsonb_build_object('id', role_id, 'label', role_name,
            'active', is_active) ORDER BY role_name), '[]')::text FROM public.roles
        """);

    public Task<JsonElement> GetMenuOptionsAsync() => ReadJsonAsync("""
        SELECT COALESCE(jsonb_agg(jsonb_build_object('id', menu_id, 'label', menu_name,
            'active', is_active) ORDER BY menu_name), '[]')::text FROM public.menus
        """);

    public async Task AssignRolesAsync(int userId, int[] roleIds, int actorId)
    {
        var distinctIds = roleIds.Distinct().Order().ToArray();
        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await LockAdministrationAsync(transaction);
        await ReadSnapshotAsync(transaction, Define(LibraryModule.User), userId);

        var args = new { UserId = userId, RoleIds = distinctIds };
        var found = await connection.QuerySingleAsync<int>(
            "SELECT count(*)::integer FROM public.roles WHERE role_id = ANY(@RoleIds)", args, transaction);
        if (found != distinctIds.Length)
            throw new BusinessValidationException("One or more roles do not exist.");

        var previousIds = (await connection.QueryAsync<int>("""
            SELECT role_id FROM public.user_roles WHERE user_id = @UserId ORDER BY role_id
            """, args, transaction)).ToArray();

        await connection.ExecuteAsync("""
            DELETE FROM public.user_roles WHERE user_id = @UserId AND NOT (role_id = ANY(@RoleIds));
            INSERT INTO public.user_roles (user_id, role_id)
            SELECT @UserId, role_id FROM unnest(@RoleIds) AS role_id ON CONFLICT DO NOTHING;
            """, args, transaction);
        await AuditWriter.WriteAsync(transaction, actorId, "USER_MANAGEMENT", "ASSIGN_ROLE", "users",
            userId.ToString(), JsonSerializer.Serialize(new { role_ids = previousIds }),
            JsonSerializer.Serialize(new { role_ids = distinctIds }));
        await EnsureAdministratorAsync(transaction);
        await transaction.CommitAsync();
    }

    public async Task ResetPasswordAsync(int userId, ResetPasswordRequest request, int actorId)
    {
        var hash = HashTemporaryPassword(request.Password);
        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        var definition = Define(LibraryModule.User);
        var before = await ReadSnapshotAsync(transaction, definition, userId);
        await connection.ExecuteAsync("""
            UPDATE public.users SET password_hash = @Hash, must_change_password = TRUE,
                updated_at = CURRENT_TIMESTAMP WHERE user_id = @UserId
            """, new { Hash = hash, UserId = userId }, transaction);
        var after = await ReadSnapshotAsync(transaction, definition, userId);
        await AuditWriter.WriteAsync(transaction, actorId, definition.MenuCode, "RESET_PASSWORD",
            definition.Table, userId.ToString(), before, after);
        await transaction.CommitAsync();
    }

    public Task<JsonElement> GetPermissionsAsync(int roleId) => ReadJsonAsync("""
        SELECT COALESCE(jsonb_agg(jsonb_build_object(
            'menu_id', m.menu_id, 'menu_code', m.menu_code, 'menu_name', m.menu_name,
            'parent_menu_id', m.parent_menu_id, 'is_active', m.is_active,
            'is_assigned', rp.role_id IS NOT NULL,
            'can_view', COALESCE(rp.can_view, FALSE), 'can_new', COALESCE(rp.can_new, FALSE),
            'can_modify', COALESCE(rp.can_modify, FALSE), 'can_view_audit', COALESCE(rp.can_view_audit, FALSE)
        ) ORDER BY m.display_order, m.menu_id), '[]')::text
        FROM public.menus m
        LEFT JOIN public.role_permissions rp ON rp.menu_id = m.menu_id AND rp.role_id = @RoleId
        """, new { RoleId = roleId });

    public async Task SavePermissionAsync(int roleId, int menuId, UpdatePermissionRequest request,
        int actorId, bool create)
    {
        if (!request.CanView && (request.CanNew || request.CanModify || request.CanViewAudit))
            throw new BusinessValidationException("Enable View before granting other actions.");

        await using var connection = dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await LockAdministrationAsync(transaction);
        var args = new { RoleId = roleId, MenuId = menuId, request.CanNew, request.CanModify,
            request.CanView, request.CanViewAudit };
        const string snapshot = """
            SELECT to_jsonb(rp)::text FROM public.role_permissions rp
            WHERE role_id = @RoleId AND menu_id = @MenuId
            """;
        var before = await connection.QuerySingleOrDefaultAsync<string>(snapshot, args, transaction);
        if ((before == null) != create)
            throw new BusinessValidationException("The assignment changed. Reload the permission matrix.");

        const string insert = """
            INSERT INTO public.role_permissions
                (role_id, menu_id, can_new, can_modify, can_view, can_view_audit)
            VALUES (@RoleId, @MenuId, @CanNew, @CanModify, @CanView, @CanViewAudit)
            """;
        const string update = """
            UPDATE public.role_permissions
            SET can_new = @CanNew, can_modify = @CanModify, can_view = @CanView,
                can_view_audit = @CanViewAudit, updated_at = CURRENT_TIMESTAMP
            WHERE role_id = @RoleId AND menu_id = @MenuId
            """;
        await connection.ExecuteAsync(create ? insert : update, args, transaction);
        var after = await connection.QuerySingleAsync<string>(snapshot, args, transaction);
        await AuditWriter.WriteAsync(transaction, actorId, "PERMISSION_MANAGEMENT", "UPDATE_PERMISSION",
            "role_permissions", $"{roleId}/{menuId}", before, after);
        await EnsureAdministratorAsync(transaction);
        await transaction.CommitAsync();
    }

    private static Task LockAdministrationAsync(DbTransaction transaction) =>
        transaction.Connection!.ExecuteAsync("SELECT pg_advisory_xact_lock(61941201)", transaction: transaction);

    // Preserve a recovery account without hard-coding an administrator username or role.
    private static async Task EnsureAdministratorAsync(DbTransaction transaction)
    {
        const string sql = """
            WITH RECURSIVE granted AS (
                SELECT ur.user_id, m.menu_id, m.parent_menu_id, m.menu_code,
                    bool_or(rp.can_modify) AS can_modify
                FROM public.user_roles ur
                JOIN public.users u USING (user_id)
                JOIN public.roles r USING (role_id)
                JOIN public.role_permissions rp USING (role_id)
                JOIN public.menus m USING (menu_id)
                WHERE u.is_active AND r.is_active AND m.is_active AND rp.can_view
                GROUP BY ur.user_id, m.menu_id
            ), accessible AS (
                SELECT * FROM granted WHERE parent_menu_id IS NULL
                UNION ALL
                SELECT child.* FROM granted child
                JOIN accessible parent ON parent.menu_id = child.parent_menu_id AND parent.user_id = child.user_id
            )
            SELECT EXISTS (
                SELECT user_id FROM accessible
                WHERE can_modify AND menu_code IN ('USER_MANAGEMENT', 'ROLE_MANAGEMENT',
                    'MENU_MANAGEMENT', 'PERMISSION_MANAGEMENT')
                GROUP BY user_id HAVING count(*) = 4
            )
            """;
        if (!await transaction.Connection!.QuerySingleAsync<bool>(sql, transaction: transaction))
            throw new BusinessValidationException("Keep at least one active account with Modify access to all four administration modules.");
    }

    private static async Task ValidateMenuAsync(DbTransaction transaction, int? id, MenuRequest request)
    {
        var route = request.RoutePath?.Trim();
        if (!Regex.IsMatch(request.MenuCode.Trim(), "^[A-Z][A-Z0-9_]*$"))
            throw new BusinessValidationException("Menu codes must start with a capital letter and contain only capital letters, digits or underscores.");
        if (!string.IsNullOrEmpty(route) && !Regex.IsMatch(route, "^/[a-z0-9]+(?:[-/][a-z0-9]+)*$"))
            throw new BusinessValidationException("Use a local route such as /reports/monthly.");
        if (id.HasValue && !await transaction.Connection!.QuerySingleAsync<bool>("""
                SELECT menu_code = @Code AND (route_path IS NULL OR CAST(@Route AS text) IS NOT NULL OR menu_code NOT IN
                    ('USER_MANAGEMENT', 'ROLE_MANAGEMENT', 'MENU_MANAGEMENT', 'PERMISSION_MANAGEMENT'))
                FROM public.menus WHERE menu_id = @Id
                """, new { Id = id, Code = request.MenuCode.Trim(), Route = string.IsNullOrEmpty(route) ? null : route }, transaction))
            throw new BusinessValidationException("Menu codes are permanent, and administration screens require a route.");

        if (id.HasValue && request.ParentMenuId.HasValue &&
            await transaction.Connection!.QuerySingleAsync<bool>("""
                WITH RECURSIVE descendants(menu_id) AS (
                    SELECT menu_id FROM public.menus WHERE menu_id = @Id
                    UNION
                    SELECT m.menu_id FROM public.menus m JOIN descendants d ON m.parent_menu_id = d.menu_id
                )
                SELECT EXISTS (SELECT 1 FROM descendants WHERE menu_id = @ParentId)
                """, new { Id = id, ParentId = request.ParentMenuId }, transaction))
            throw new BusinessValidationException("A menu cannot be placed below itself or one of its descendants.");
    }
}
