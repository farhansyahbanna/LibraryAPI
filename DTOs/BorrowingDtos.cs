using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs;

public class BorrowingDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal FineAmount { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBorrowingDto
{
    [Required(ErrorMessage = "Book ID is required")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Member ID is required")]
    public int MemberId { get; set; }

    [Required(ErrorMessage = "Due date is required")]
    public DateTime DueDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class ReturnBookDto
{
    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;
    
    [MaxLength(500)]
    public string? Notes { get; set; }
}
