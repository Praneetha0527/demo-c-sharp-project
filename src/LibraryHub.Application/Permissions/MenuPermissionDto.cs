namespace LibraryHub.Application.DTOs.Permissions;

public class MenuPermissionDto
{
    public int MenuId { get; set; }

    public string MenuCode { get; set; } = string.Empty;

    public string MenuName { get; set; } = string.Empty;

    public bool CanNew { get; set; }

    public bool CanModify { get; set; }

    public bool CanView { get; set; }

    public bool CanViewAudit { get; set; }
}