namespace LibraryHub.Domain.Entities;
public class Book
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int AuthorId { get; set; }
    public string? Publisher { get; set; }
    public int? PublicationYear { get; set; }
    public int TotalQuantity { get; set; } = 1;
    public string? ShelfLocation { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
}