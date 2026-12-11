using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/permissions")]
public class PermissionManagementController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet("roles")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetRoles() => Ok(await repository.GetRoleOptionsAsync());

    [HttpGet("roles/{roleId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetMatrix(int roleId) => Ok(await repository.GetPermissionsAsync(roleId));

    [HttpPost("roles/{roleId:int}/menus/{menuId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(int roleId, int menuId, UpdatePermissionRequest request)
    {
        await repository.SavePermissionAsync(roleId, menuId, request, ActorId, create: true);
        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("roles/{roleId:int}/menus/{menuId:int}")]
    [HasPermission("PERMISSION_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int roleId, int menuId, UpdatePermissionRequest request)
    {
        await repository.SavePermissionAsync(roleId, menuId, request, ActorId, create: false);
        return NoContent();
    }
}
