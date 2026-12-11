using LibraryHub.Domain.Entities;
namespace LibraryHub.Application.Interfaces;
public interface IJwtTokenService
{
    (string AccessToken, DateTime ExpiresAt) GenerateToken(
        User user,
        IReadOnlyList<string> roles);
}