using LibraryHub.API.Authorization;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(ILibraryRepository repository) : ControllerBase
{
    [HttpGet]
    [HasPermission("DASHBOARD", PermissionAction.View)]
    public async Task<IActionResult> Get() => Ok(await repository.GetDashboardAsync());
}
