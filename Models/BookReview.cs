using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryAPI.Models;

[Table("book_reviews")]
public class BookReview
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
    [Column("rating")]
    public int Rating { get; set; } // 1 to 5
    [MaxLength(1000)]
    [Column("review_text")]
    public string? ReviewText { get; set; }
    [Column("review_date")]
    public DateTime ReviewDate { get; set; } = DateTime.UtcNow;


    // Navigation Properties
    [ForeignKey("BookId")]
    [Required]
    public Book Book { get; set; } = null!;

    [ForeignKey("MemberId")]
    [Required]
    public Member Member { get; set; } = null!;



}


