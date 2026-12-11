using LibraryHub.API.Authorization;
using LibraryHub.Application.DTOs;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/book-issues")]
public class BookIssueController(ILibraryRepository repository) : LibraryControllerBase
{
    [HttpGet]
    [HasPermission("BOOK_ISSUE", PermissionAction.View)]
    public async Task<IActionResult> GetAll() => Ok(await repository.GetIssuesAsync(returns: false));

    [HttpGet("options")]
    [HasPermission("BOOK_ISSUE", PermissionAction.New)]
    public async Task<IActionResult> GetOptions() => Ok(await repository.GetIssueOptionsAsync());

    [HttpPost]
    [HasPermission("BOOK_ISSUE", PermissionAction.New)]
    public async Task<IActionResult> Create(CreateIssueRequest request)
    {
        var id = await repository.CreateIssueAsync(request, ActorId);
        return StatusCode(StatusCodes.Status201Created, new { id });
    }

    [HttpPut("{id:int}")]
    [HasPermission("BOOK_ISSUE", PermissionAction.Modify)]
    public async Task<IActionResult> Update(int id, UpdateIssueRequest request)
    {
        await repository.UpdateIssueAsync(id, request, ActorId);
        return NoContent();
    }
}
