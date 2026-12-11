using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LibraryHub.Application.Interfaces;
using LibraryHub.Application.Settings;
using LibraryHub.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace LibraryHub.API.Security;

public class JwtAuthenticationEvents : JwtBearerEvents
{
    private readonly IAuthRepository _authRepository;

    private readonly JwtSettings _jwtSettings;

    public JwtAuthenticationEvents(
        IAuthRepository authRepository,
        JwtSettings jwtSettings)
    {
        _authRepository = authRepository;
        _jwtSettings = jwtSettings;
    }

    public override async Task TokenValidated(
        TokenValidatedContext context)
    {
        var principal = context.Principal;

        var userIdClaim = principal?
            .FindFirst(JwtRegisteredClaimNames.Sub)?
            .Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            context.Fail("Invalid user identity.");
            return;
        }

        var user = await _authRepository
            .GetUserByIdAsync(userId);

        // Check current account status
        if (user == null || !user.IsActive)
        {
            context.Fail("User account is unavailable.");
            return;
        }

        // Check current credential stamp
        var tokenStamp = principal?
            .FindFirst("credential_stamp")?
            .Value;

        var currentStamp =
            JwtTokenService.CreateCredentialStamp(
                user.PasswordHash,
                _jwtSettings.Key);

        if (string.IsNullOrWhiteSpace(tokenStamp) ||
            !string.Equals(
                tokenStamp,
                currentStamp,
                StringComparison.Ordinal))
        {
            context.Fail("Token is no longer valid.");
            return;
        }

        // Retrieve current active roles
        var roles = await _authRepository
            .GetUserRolesAsync(userId);

        if (roles.Count == 0)
        {
            context.Fail("No active roles assigned.");
            return;
        }

        if (principal?.Identity is not ClaimsIdentity identity)
        {
            context.Fail("Invalid user identity.");
            return;
        }

        // Remove outdated role claims
        foreach (var claim in identity
                     .FindAll("role").ToList())
        {
            identity.RemoveClaim(claim);
        }

        // Add current roles from database
        foreach (var role in roles)
        {
            identity.AddClaim(
                new Claim("role", role));
        }

        // Remove outdated password-change status
        foreach (var claim in identity
                     .FindAll("must_change_password")
                     .ToList())
        {
            identity.RemoveClaim(claim);
        }

        // Add current password-change status
        identity.AddClaim(new Claim(
            "must_change_password",
            user.MustChangePassword
                ? "true"
                : "false"));
    }
}