using LibraryHub.Application.DTOs.Permissions;
using LibraryHub.Domain.Enums;

namespace LibraryHub.Application.Interfaces;

public interface IPermissionService
{
    Task<UserPermissionsDto> GetUserPermissionsAsync(
        int userId);

    Task<bool> HasPermissionAsync(
        int userId,
        string menuCode,
        PermissionAction action);
}