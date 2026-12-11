using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace LibraryHub.API.Authorization;

public sealed class PermissionRequirement
    : IAuthorizationRequirement
{
    public string MenuCode { get; }

    public PermissionAction Action { get; }

    public PermissionRequirement(
        string menuCode,
        PermissionAction action)
    {
        MenuCode = menuCode;
        Action = action;
    }
}