using LibraryHub.Application.DTOs.Permissions;
using LibraryHub.Application.Exceptions;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;

namespace LibraryHub.Application.Services;

public class PermissionService : IPermissionService
{
    private readonly IPermissionRepository
        _permissionRepository;

    private readonly IAuthRepository
        _authRepository;

    public PermissionService(
        IPermissionRepository permissionRepository,
        IAuthRepository authRepository)
    {
        _permissionRepository = permissionRepository;
        _authRepository = authRepository;
    }

    // Retrieve user permissions and dynamic menus
    public async Task<UserPermissionsDto>
        GetUserPermissionsAsync(int userId)
    {
        var user = await _authRepository
            .GetUserByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            throw new AuthenticationException(
                "User account is unavailable.");
        }

        var roles = await _authRepository
            .GetUserRolesAsync(userId);

        if (roles.Count == 0)
        {
            throw new AuthenticationException(
                "No active roles assigned.");
        }

        if (user.MustChangePassword)
        {
            throw new BusinessValidationException(
                "You must change your password first.");
        }

        var menuPermissions =
            await _permissionRepository
                .GetUserMenuPermissionsAsync(userId);

        var permissions = menuPermissions
            .Select(menu => new MenuPermissionDto
            {
                MenuId = menu.MenuId,
                MenuCode = menu.MenuCode,
                MenuName = menu.MenuName,
                CanNew = menu.CanNew,
                CanModify = menu.CanModify,
                CanView = menu.CanView,
                CanViewAudit = menu.CanViewAudit
            })
            .ToList();

        var menus = BuildMenuTree(menuPermissions);

        return new UserPermissionsDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Roles = roles.ToList(),
            Permissions = permissions,
            Menus = menus
        };
    }

    // Check permission for a specific module and action
    public async Task<bool> HasPermissionAsync(
        int userId,
        string menuCode,
        PermissionAction action)
    {
        if (userId <= 0 ||
            string.IsNullOrWhiteSpace(menuCode))
        {
            return false;
        }

        var user = await _authRepository
            .GetUserByIdAsync(userId);

        if (user == null ||
            !user.IsActive ||
            user.MustChangePassword)
        {
            return false;
        }

        var permissions =
            await _permissionRepository
                .GetUserMenuPermissionsAsync(userId);

        var permission = permissions.FirstOrDefault(
            menu => string.Equals(
                menu.MenuCode,
                menuCode.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (permission == null ||
            !permission.CanView)
        {
            return false;
        }

        return action switch
        {
            PermissionAction.New =>
                permission.CanNew,

            PermissionAction.Modify =>
                permission.CanModify,

            PermissionAction.View =>
                permission.CanView,

            PermissionAction.ViewAudit =>
                permission.CanViewAudit,

            _ => false
        };
    }

    // Convert flat menu records into hierarchical menus
    private static List<UserMenuDto> BuildMenuTree(
        IReadOnlyList<UserMenuDto> menuPermissions)
    {
        var menuLookup = menuPermissions
            .ToDictionary(
                menu => menu.MenuId,
                menu => new UserMenuDto
                {
                    MenuId = menu.MenuId,
                    MenuCode = menu.MenuCode,
                    MenuName = menu.MenuName,
                    ParentMenuId = menu.ParentMenuId,
                    RoutePath = menu.RoutePath,
                    IconName = menu.IconName,
                    DisplayOrder = menu.DisplayOrder,
                    CanNew = menu.CanNew,
                    CanModify = menu.CanModify,
                    CanView = menu.CanView,
                    CanViewAudit = menu.CanViewAudit,
                    Children = new List<UserMenuDto>()
                });

        var rootMenus = new List<UserMenuDto>();

        foreach (var menu in menuLookup.Values
            .OrderBy(menu => menu.DisplayOrder)
            .ThenBy(menu => menu.MenuId))
        {
            if (menu.ParentMenuId == null)
            {
                rootMenus.Add(menu);
            }
            else if (menuLookup.TryGetValue(
                menu.ParentMenuId.Value,
                out var parentMenu))
            {
                parentMenu.Children.Add(menu);
            }
        }

        return rootMenus;
    }
}