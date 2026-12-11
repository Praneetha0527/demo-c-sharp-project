using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/menus")]
public class MenuController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetAll() =>
        Ok(await repository.GetRecordsAsync(LibraryModule.Menu));

    [HttpPost]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.New)]
    public async Task<IActionResult> Create(MenuRequest request)
    {
        var id = await repository.SaveRecordAsync(LibraryModule.Menu, null, request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, MenuRequest request)
    {
        await repository.SaveRecordAsync(LibraryModule.Menu, id, request, ActorId);
        return NoContent();
    }

    [HttpGet("options")]
    [HasPermission("MENU_MANAGEMENT", PermissionAction.View)]
    public async Task<IActionResult> GetOptions() =>
        Ok(await repository.GetMenuOptionsAsync());
}
