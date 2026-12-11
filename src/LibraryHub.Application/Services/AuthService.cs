using System.Text;
using LibraryHub.Application.DTOs.Auth;
using LibraryHub.Application.Exceptions;
using LibraryHub.Application.Interfaces;
using LibraryHub.Domain.Entities;

namespace LibraryHub.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IPasswordService _passwordService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IAuthRepository authRepository,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService)
    {
        _authRepository = authRepository;
        _passwordService = passwordService;
        _jwtTokenService = jwtTokenService;
    }

    // Login
    public async Task<LoginResponse> LoginAsync(
        LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new AuthenticationException(
                "Invalid username or password.");
        }

        var username = request.Username.Trim();

        // Retrieve user from database
        var user = await _authRepository
            .GetUserByUsernameAsync(username);

        // Validate user and account status
        if (user == null || !user.IsActive)
        {
            throw new AuthenticationException(
                "Invalid username or password.");
        }

        // Verify password
        var isPasswordValid = _passwordService
            .VerifyPassword(
                request.Password,
                user.PasswordHash);

        if (!isPasswordValid)
        {
            throw new AuthenticationException(
                "Invalid username or password.");
        }

        // Retrieve active roles
        var roles = await _authRepository
            .GetUserRolesAsync(user.UserId);

        if (roles.Count == 0)
        {
            throw new AuthenticationException(
                "Invalid username or password.");
        }

        // Generate JWT token
        var (accessToken, expiresAt) =
            _jwtTokenService.GenerateToken(user, roles);

        // Update last login time
        await _authRepository
            .UpdateLastLoginAsync(user.UserId);

        // Return login response
        return new LoginResponse
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
            User = MapUserInfo(user, roles)
        };
    }

    // Change password
    public async Task ChangePasswordAsync(
        int userId,
        ChangePasswordRequest request)
    {
        // Validate required passwords
        if (string.IsNullOrWhiteSpace(
                request.CurrentPassword) ||
            string.IsNullOrWhiteSpace(
                request.NewPassword) ||
            string.IsNullOrWhiteSpace(
                request.ConfirmPassword))
        {
            throw new BusinessValidationException(
                "All password fields are required.");
        }

        // Validate password confirmation
        if (request.NewPassword !=
            request.ConfirmPassword)
        {
            throw new BusinessValidationException(
                "New password and confirm password " +
                "do not match.");
        }

        // Validate password length
        if (request.NewPassword.Length < 8 ||
            Encoding.UTF8.GetByteCount(
                request.NewPassword) > 72)
        {
            throw new BusinessValidationException(
                "New password must contain at least " +
                "8 characters and cannot exceed 72 bytes.");
        }

        // Retrieve current user
        var user = await _authRepository
            .GetUserByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            throw new AuthenticationException(
                "User account is unavailable.");
        }

        // Verify current password
        var isCurrentPasswordValid =
            _passwordService.VerifyPassword(
                request.CurrentPassword,
                user.PasswordHash);

        if (!isCurrentPasswordValid)
        {
            throw new BusinessValidationException(
                "Current password is incorrect.");
        }

        // Prevent reuse of current password
        if (_passwordService.VerifyPassword(
                request.NewPassword,
                user.PasswordHash))
        {
            throw new BusinessValidationException(
                "New password must be different " +
                "from the current password.");
        }

        // Generate new password hash
        var newPasswordHash =
            _passwordService.HashPassword(
                request.NewPassword);

        // Update password in database
        var isUpdated = await _authRepository
            .UpdatePasswordAsync(
                user.UserId,
                user.PasswordHash,
                newPasswordHash);

        if (!isUpdated)
        {
            throw new BusinessValidationException(
                "Password could not be updated. " +
                "Please try again.");
        }
    }

    // Get current authenticated user
    public async Task<UserInfoDto> GetCurrentUserAsync(
        int userId)
    {
        var user = await _authRepository
            .GetUserByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            throw new AuthenticationException(
                "User account is unavailable.");
        }

        var roles = await _authRepository
            .GetUserRolesAsync(user.UserId);

        if (roles.Count == 0)
        {
            throw new AuthenticationException(
                "User account is unavailable.");
        }

        return MapUserInfo(user, roles);
    }

    // Map entity to safe user information DTO
    private static UserInfoDto MapUserInfo(
        User user,
        IReadOnlyList<string> roles)
    {
        return new UserInfoDto
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Email = user.Email,
            MustChangePassword =
                user.MustChangePassword,
            Roles = roles.ToList()
        };
    }
}