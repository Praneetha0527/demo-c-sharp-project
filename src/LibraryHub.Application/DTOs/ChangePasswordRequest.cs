using System.ComponentModel.DataAnnotations;

namespace LibraryHub.Application.DTOs.Auth;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current password is required.")]
    [StringLength(72)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required.")]
    [StringLength(72, MinimumLength = 8,
        ErrorMessage = "Password must contain 8 to 72 characters.")]
    public string NewPassword { get; set; } = string.Empty;
    [Required(ErrorMessage = "Confirm password is required.")]
    [Compare(nameof(NewPassword),
        ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}