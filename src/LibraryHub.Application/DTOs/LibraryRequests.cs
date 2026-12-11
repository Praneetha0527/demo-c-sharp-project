using System.ComponentModel.DataAnnotations;

namespace LibraryHub.Application.DTOs;

public abstract class LibraryRecordRequest { }

public class CategoryRequest : LibraryRecordRequest
{
    [Required, StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class AuthorRequest : LibraryRecordRequest
{
    [Required, StringLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Nationality { get; set; }

    [StringLength(1000)]
    public string? Biography { get; set; }

    public bool IsActive { get; set; } = true;
}

public class BookRequest : LibraryRecordRequest
{
    [Required, StringLength(250)]
    public string BookTitle { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int AuthorId { get; set; }

    [StringLength(150)]
    public string? Publisher { get; set; }

    [Range(1, int.MaxValue)]
    public int? PublicationYear { get; set; }

    [Range(0, int.MaxValue)]
    public int TotalQuantity { get; set; }

    [StringLength(50)]
    public string? ShelfLocation { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class MemberRequest : LibraryRecordRequest
{
    [Required, StringLength(20)]
    public string MemberCode { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [Required]
    public DateOnly? JoinedDate { get; set; }

    public bool IsActive { get; set; } = true;
}

public class RoleRequest : LibraryRecordRequest
{
    [Required, StringLength(50)]
    public string RoleName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public class MenuRequest : LibraryRecordRequest
{
    [Required, StringLength(50)]
    public string MenuCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string MenuName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? ParentMenuId { get; set; }

    [StringLength(200)]
    public string? RoutePath { get; set; }

    [StringLength(50)]
    public string? IconName { get; set; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UserRequest : LibraryRecordRequest
{
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public class CreateUserRequest : UserRequest
{
    [Required, StringLength(72, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    [Required, StringLength(72, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

public class CreateIssueRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; set; }

    [Range(1, int.MaxValue)]
    public int MemberId { get; set; }

    [Required]
    public DateOnly? DueDate { get; set; }

    [StringLength(500)]
    public string? IssueRemarks { get; set; }
}

public class UpdateIssueRequest
{
    [Required]
    public DateOnly? DueDate { get; set; }

    [StringLength(500)]
    public string? IssueRemarks { get; set; }
}

public class ReturnIssueRequest
{
    [StringLength(500)]
    public string? ReturnRemarks { get; set; }
}

public class AssignRolesRequest
{
    [Required, MaxLength(200)]
    public int[] RoleIds { get; set; } = [];
}

public class UpdatePermissionRequest
{
    public bool CanNew { get; set; }
    public bool CanModify { get; set; }
    public bool CanView { get; set; }
    public bool CanViewAudit { get; set; }
}
