using System.IdentityModel.Tokens.Jwt;
using LibraryHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace LibraryHub.API.Authorization;

public sealed class PermissionAuthorizationHandler
    : AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService
        _permissionService;

    public PermissionAuthorizationHandler(
        IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated
            != true)
        {
            context.Fail();
            return;
        }

        var userIdClaim = context.User
            .FindFirst(JwtRegisteredClaimNames.Sub)?
            .Value;

        if (!int.TryParse(
            userIdClaim,
            out var userId) ||
            userId <= 0)
        {
            context.Fail();
            return;
        }

        var hasPermission =
            await _permissionService.HasPermissionAsync(
                userId,
                requirement.MenuCode,
                requirement.Action);

        if (hasPermission)
        {
            context.Succeed(requirement);
        }
        else
        {
            context.Fail();
        }
    }
}