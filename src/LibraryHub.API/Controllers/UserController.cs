using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/users")]
public class UserController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("USER_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll() =>
        Ok(await repository.GetRecordsAsync(LibraryModule.User));

    [HttpPost]
    [HasPermission("USER_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var id = await repository.SaveRecordAsync(LibraryModule.User, null, request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, UserRequest request)
    {
        await repository.SaveRecordAsync(LibraryModule.User, id, request, ActorId);
        return NoContent();
    }

    [HttpGet("roles")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetRoles() =>
        Ok(await repository.GetRoleOptionsAsync());

    [HttpPut("{id:int}/roles")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> AssignRoles(int id, AssignRolesRequest request)
    {
        await repository.AssignRolesAsync(id, request.RoleIds, ActorId);
        return NoContent();
    }

    [HttpPut("{id:int}/password")]
    [HasPermission("USER_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        await repository.ResetPasswordAsync(id, request, ActorId);
        return NoContent();
    }
}
