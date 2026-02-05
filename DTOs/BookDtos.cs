using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs;

public class BookDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public int? PublicationYear { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int Quantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateBookDto
{
    [Required(ErrorMessage = "Title is required")]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? ISBN { get; set; }

    public int? PublicationYear { get; set; }

    public int? CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
    public int Quantity { get; set; } = 1;

    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class UpdateBookDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(100)]
    public string? Author { get; set; }

    [MaxLength(50)]
    public string? ISBN { get; set; }

    public int? PublicationYear { get; set; }

    public int? CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int? Quantity { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }
}
