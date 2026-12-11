using LibraryHub.Application.DTOs.Permissions;

namespace LibraryHub.Application.Interfaces;

public interface IPermissionRepository
{
    Task<IReadOnlyList<UserMenuDto>>
        GetUserMenuPermissionsAsync(int userId);
}