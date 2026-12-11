using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LibraryHub.Application.Interfaces;
using LibraryHub.Application.Settings;
using LibraryHub.Domain.Entities;
using Microsoft.IdentityModel.Tokens;

namespace LibraryHub.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _jwtSettings;

    public JwtTokenService(JwtSettings jwtSettings)
    {
        _jwtSettings = jwtSettings;
    }

    // Generate JWT access token
    public (string AccessToken, DateTime ExpiresAt)
        GenerateToken(
            User user,
            IReadOnlyList<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                user.UserId.ToString()),

            new Claim(
                JwtRegisteredClaimNames.UniqueName,
                user.Username),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),

            new Claim(
                "must_change_password",
                user.MustChangePassword
                    ? "true"
                    : "false")
        };

        // Add assigned roles
        foreach (var role in roles)
        {
            claims.Add(
                new Claim("role", role));
        }

        // Add credential stamp for token invalidation
        claims.Add(new Claim(
            "credential_stamp",
            CreateCredentialStamp(
                user.PasswordHash,
                _jwtSettings.Key)));

        // Create signing key
        var securityKey = new SymmetricSecurityKey(
            Convert.FromBase64String(_jwtSettings.Key));

        // Configure signing algorithm
        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Set token validity period
        var issuedAt = DateTime.UtcNow;

        var expiresAt = issuedAt.AddMinutes(
            _jwtSettings.ExpiryMinutes);

        // Create JWT token
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: issuedAt,
            expires: expiresAt,
            signingCredentials: credentials);

        // Convert JWT into token string
        var accessToken =
            new JwtSecurityTokenHandler()
                .WriteToken(token);

        return (accessToken, expiresAt);
    }

    // Generate credential stamp
    public static string CreateCredentialStamp(
        string passwordHash,
        string secretKey)
    {
        var key = Convert.FromBase64String(secretKey);

        var data = Encoding.UTF8.GetBytes(
            "LibraryHub:CredentialStamp:" + passwordHash);

        var hash = HMACSHA256.HashData(key, data);

        return Convert.ToBase64String(hash);
    }
}