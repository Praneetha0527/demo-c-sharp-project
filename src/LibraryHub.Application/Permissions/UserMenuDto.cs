namespace LibraryHub.Application.DTOs.Permissions;

public class UserMenuDto
{
    public int MenuId { get; set; }

    public string MenuCode { get; set; } = string.Empty;

    public string MenuName { get; set; } = string.Empty;

    public int? ParentMenuId { get; set; }

    public string? RoutePath { get; set; }

    public string? IconName { get; set; }

    public int DisplayOrder { get; set; }

    public bool CanNew { get; set; }

    public bool CanModify { get; set; }

    public bool CanView { get; set; }

    public bool CanViewAudit { get; set; }

    public List<UserMenuDto> Children { get; set; } = new();
}