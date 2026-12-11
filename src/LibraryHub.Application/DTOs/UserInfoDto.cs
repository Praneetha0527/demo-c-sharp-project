namespace LibraryHub.Application.DTOs.Auth;

public class UserInfoDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; }
    public List<string> Roles { get; set; } = new();
}