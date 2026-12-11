namespace LibraryHub.Application.DTOs.Permissions;

public class UserPermissionsDto
{
    public int UserId { get; set; }

    public string Username { get; set; } = string.Empty;

    public List<string> Roles { get; set; } = new();

    public List<MenuPermissionDto> Permissions
        { get; set; } = new();

    public List<UserMenuDto> Menus
        { get; set; } = new();
}