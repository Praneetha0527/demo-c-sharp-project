using Dapper;
using LibraryHub.Application.DTOs.Permissions;
using LibraryHub.Application.Interfaces;

namespace LibraryHub.Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly IDbConnectionFactory
        _dbConnectionFactory;

    public PermissionRepository(
        IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<IReadOnlyList<UserMenuDto>>
        GetUserMenuPermissionsAsync(int userId)
    {
        const string sql = """
            WITH RECURSIVE effective_permissions AS
            (
                SELECT
                    m.menu_id,
                    m.menu_code,
                    m.menu_name,
                    m.parent_menu_id,
                    m.route_path,
                    m.icon_name,
                    m.display_order,

                    BOOL_OR(
                        rp.can_new AND rp.can_view
                    ) AS can_new,

                    BOOL_OR(
                        rp.can_modify AND rp.can_view
                    ) AS can_modify,

                    BOOL_OR(
                        rp.can_view
                    ) AS can_view,

                    BOOL_OR(
                        rp.can_view_audit AND rp.can_view
                    ) AS can_view_audit

                FROM public.users u

                INNER JOIN public.user_roles ur
                    ON u.user_id = ur.user_id

                INNER JOIN public.roles r
                    ON ur.role_id = r.role_id

                INNER JOIN public.role_permissions rp
                    ON r.role_id = rp.role_id

                INNER JOIN public.menus m
                    ON rp.menu_id = m.menu_id

                WHERE u.user_id = @UserId
                    AND u.is_active = TRUE
                    AND r.is_active = TRUE
                    AND m.is_active = TRUE

                GROUP BY
                    m.menu_id,
                    m.menu_code,
                    m.menu_name,
                    m.parent_menu_id,
                    m.route_path,
                    m.icon_name,
                    m.display_order

                HAVING BOOL_OR(rp.can_view) = TRUE
            ),

            accessible_menus AS
            (
                SELECT ep.*
                FROM effective_permissions ep
                WHERE ep.parent_menu_id IS NULL

                UNION ALL

                SELECT child.*
                FROM effective_permissions child

                INNER JOIN accessible_menus parent
                    ON child.parent_menu_id = parent.menu_id
            )

            SELECT
                menu_id AS MenuId,
                menu_code AS MenuCode,
                menu_name AS MenuName,
                parent_menu_id AS ParentMenuId,
                route_path AS RoutePath,
                icon_name AS IconName,
                display_order AS DisplayOrder,
                can_new AS CanNew,
                can_modify AS CanModify,
                can_view AS CanView,
                can_view_audit AS CanViewAudit

            FROM accessible_menus

            ORDER BY display_order, menu_id;
            """;

        await using var connection =
            _dbConnectionFactory.CreateConnection();

        await connection.OpenAsync();

        var permissions =
            await connection.QueryAsync<UserMenuDto>(
                sql,
                new
                {
                    UserId = userId
                });

        return permissions.ToList();
    }
}