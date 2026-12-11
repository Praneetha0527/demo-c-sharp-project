using System.IdentityModel.Tokens.Jwt;
using LibraryHub.Application.DTOs.Permissions;
using LibraryHub.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/permissions")]
[Authorize]
public class PermissionController : ControllerBase
{
    private readonly IPermissionService
        _permissionService;

    public PermissionController(
        IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpGet("me")]
    public async Task<ActionResult<UserPermissionsDto>>
        GetMyPermissions()
    {
        var userIdClaim = User
            .FindFirst(JwtRegisteredClaimNames.Sub)?
            .Value;

        if (!int.TryParse(
            userIdClaim,
            out var userId) ||
            userId <= 0)
        {
            return Unauthorized();
        }

        var response = await _permissionService
            .GetUserPermissionsAsync(userId);

        return Ok(response);
    }
}