using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("AUTHOR_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetAll() =>
        Ok(await repository.GetRecordsAsync(LibraryModule.Author));

    [HttpPost]
    [HasPermission("AUTHOR_MASTER", PermissionAction.New)]
    public async Task<IActionResult> Create(AuthorRequest request)
    {
        var id = await repository.SaveRecordAsync(LibraryModule.Author, null, request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("AUTHOR_MASTER", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
    {
        await repository.SaveRecordAsync(LibraryModule.Author, id, request, ActorId);
        return NoContent();
    }

}
