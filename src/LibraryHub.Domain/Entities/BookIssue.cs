namespace LibraryHub.Domain.Entities;
public class BookIssue
{
    public int IssueId { get; set; }
    public string IssueCode { get; set; } = string.Empty;
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }
    public string Status { get; set; } = "ISSUED";
    public string? IssueRemarks { get; set; }
    public string? ReturnRemarks { get; set; }
    public int IssuedBy { get; set; }
    public int? ReturnedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
}