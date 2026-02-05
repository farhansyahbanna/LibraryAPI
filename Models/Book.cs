using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAPI.Models;

[Table("books")]
public class Book
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("author")]
    public string Author { get; set; } = string.Empty;

    [MaxLength(50)]
    [Column("isbn")]
    public string? ISBN { get; set; }

    [Column("publication_year")]
    public int? PublicationYear { get; set; }

    [Column("category_id")]
    public int? CategoryId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; } = 1;

    [Column("available_quantity")]
    public int AvailableQuantity { get; set; } = 1;

    [MaxLength(1000)]
    [Column("description")]
    public string? Description { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }
    
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    public ICollection<BookReview> BookReviews { get; set; } = new List<BookReview>();

}
