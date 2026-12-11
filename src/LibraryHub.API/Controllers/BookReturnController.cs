using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/book-returns")]
public class BookReturnController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("BOOK_RETURN", PermissionAction.View)]
    public async Task<IActionResult> GetAll() => Ok(await repository.GetIssuesAsync(returns: true));

    [HttpPost("{id:int}")]
    [HasPermission("BOOK_RETURN", PermissionAction.New)]
    public async Task<IActionResult> Return(int id, ReturnIssueRequest request)
    {
        await repository.ReturnIssueAsync(id, request, ActorId);
        return NoContent();
    }
}
