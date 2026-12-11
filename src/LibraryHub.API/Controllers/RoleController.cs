using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/roles")]
public class RoleController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll() =>
        Ok(await repository.GetRecordsAsync(LibraryModule.Role));

    [HttpPost]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(RoleRequest request)
    {
        var id = await repository.SaveRecordAsync(LibraryModule.Role, null, request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("ROLE_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, RoleRequest request)
    {
        await repository.SaveRecordAsync(LibraryModule.Role, id, request, ActorId);
        return NoContent();
    }

}
