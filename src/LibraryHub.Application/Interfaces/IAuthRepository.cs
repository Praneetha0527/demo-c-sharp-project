using LibraryHub.Domain.Entities;
namespace LibraryHub.Application.Interfaces;
public interface IAuthRepository
{
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User?> GetUserByIdAsync(int userId);
    Task<IReadOnlyList<string>> GetUserRolesAsync(int userId);
    Task UpdateLastLoginAsync(int userId);
    Task<bool> UpdatePasswordAsync(
        int userId,
        string currentPasswordHash,
        string newPasswordHash);
}