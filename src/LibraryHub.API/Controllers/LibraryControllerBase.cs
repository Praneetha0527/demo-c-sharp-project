using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;

namespace LibraryHub.API.Controllers;

public abstract class LibraryControllerBase : ControllerBase
{
    protected int ActorId => int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);
}
