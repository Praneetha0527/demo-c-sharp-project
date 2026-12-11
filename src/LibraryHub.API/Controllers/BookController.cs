using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/books")]
public class BookController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("BOOK_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetAll() =>
        Ok(await repository.GetRecordsAsync(LibraryModule.Book));

    [HttpPost]
    [HasPermission("BOOK_MASTER", PermissionAction.New)]
    public async Task<IActionResult> Create(BookRequest request)
    {
        var id = await repository.SaveRecordAsync(LibraryModule.Book, null, request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("BOOK_MASTER", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, BookRequest request)
    {
        await repository.SaveRecordAsync(LibraryModule.Book, id, request, ActorId);
        return NoContent();
    }

    [HttpGet("options")]
    [HasPermission("BOOK_MASTER", PermissionAction.View)]
    public async Task<IActionResult> GetOptions() =>
        Ok(await repository.GetBookOptionsAsync());
}
