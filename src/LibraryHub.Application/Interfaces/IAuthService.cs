using LibraryHub.Application.DTOs.Auth;
namespace LibraryHub.Application.Interfaces;
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task ChangePasswordAsync(
        int userId,
        ChangePasswordRequest request);
    Task<UserInfoDto> GetCurrentUserAsync(int userId);
}