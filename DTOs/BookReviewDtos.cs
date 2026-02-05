using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs
{
    public class BookReviewDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public int Rating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime? ReviewDate { get; set; }
        public string MemberName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;

    }

    public class CreateBookReviewDto
    {
        public int BookId { get; set; }
        public int MemberId { get; set; }
        public int Rating { get; set; }
        [MaxLength(1000)]
        public string? ReviewText { get; set; }
    }

    public class UpdateBookReviewDto
    {
        public int? Rating { get; set; }
        [MaxLength(1000)]
        public string? ReviewText { get; set; }
    }
}
