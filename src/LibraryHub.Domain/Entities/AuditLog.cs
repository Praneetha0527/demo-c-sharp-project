namespace LibraryHub.Domain.Entities;
public class AuditLog
{
    public long AuditId { get; set; }
    public int UserId { get; set; }
    public int MenuId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAt { get; set; }
}