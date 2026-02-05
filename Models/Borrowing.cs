using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAPI.Models;

[Table("borrowings")]
public class Borrowing
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("book_id")]
    public int BookId { get; set; }

    [Required]
    [Column("member_id")]
    public int MemberId { get; set; }

    [Column("borrow_date")]
    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

    [Column("due_date")]
    public DateTime DueDate { get; set; }

    [Column("return_date")]
    public DateTime? ReturnDate { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "Borrowed"; // Borrowed, Returned, Overdue

    [Column("fine_amount")]
    public decimal FineAmount { get; set; } = 0;

    [MaxLength(500)]
    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    [ForeignKey("BookId")]
    public Book Book { get; set; } = null!;

    [ForeignKey("MemberId")]
    public Member Member { get; set; } = null!;
}
