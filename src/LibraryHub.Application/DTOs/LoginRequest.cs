using System.ComponentModel.DataAnnotations;
namespace LibraryHub.Application.DTOs.Auth;
public class LoginRequest
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required(ErrorMessage = "Password is required.")]
    [StringLength(72)]
    public string Password { get; set; } = string.Empty;
}