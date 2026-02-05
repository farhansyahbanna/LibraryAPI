using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookReviewController : ControllerBase
{
    private readonly IBookReviewService _bookReviewService;
    public BookReviewController(IBookReviewService bookReviewService)
    {
        _bookReviewService = bookReviewService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookReviewDto>>> GetAllBookReviews()
    {
        var bookReviews = await _bookReviewService.GetAllBookReviewsAsync();
        return Ok(bookReviews);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<BookReviewDto>> GetBookReviewById(int id)
    {
        var bookReview = await _bookReviewService.GetBookReviewByIdAsync(id);
        if (bookReview == null)
            return NotFound(new { message = "Book review not found" });
        return Ok(bookReview);
    }

    [HttpPost]
    public async Task<ActionResult<BookReviewDto>> CreateBookReview([FromBody] CreateBookReviewDto createBookReviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var bookReview = await _bookReviewService.CreateBookReviewAsync(createBookReviewDto);
        return CreatedAtAction(nameof(GetBookReviewById), new { id = bookReview.Id }, bookReview);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<BookReviewDto>> UpdateBookReview(int id, [FromBody] UpdateBookReviewDto updateBookReviewDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        var bookReview = await _bookReviewService.UpdateBookReviewAsync(id, updateBookReviewDto);
        if (bookReview == null)
            return NotFound(new { message = "Book review not found" });
        return Ok(bookReview);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBookReview(int id)
    {
        var deleted = await _bookReviewService.DeleteBookReviewAsync(id);
        if (!deleted)
            return NotFound(new { message = "Book review not found" });
        return NoContent();
    }
    [HttpGet("book/{bookId}")]
    public async Task<ActionResult<IEnumerable<BookReviewDto>>> GetBookReviewsByBook(int bookId)
    {
        var bookReviews = await _bookReviewService.GetBookReviewsByBookAsync(bookId);
        return Ok(bookReviews);
    }
    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<IEnumerable<BookReviewDto>>> GetBookReviewsByMember(int memberId)
    {
        var bookReviews = await _bookReviewService.GetBookReviewsByMemberAsync(memberId);
        return Ok(bookReviews);
    }
    [HttpGet("book/{bookId}/average-rating")]
    public async Task<ActionResult<double>> GetAverageRatingForBook(int bookId)
    {
        var averageRating = await _bookReviewService.GetAverageRatingForBookAsync(bookId);
        return Ok(averageRating);
    }
    [HttpGet("exists/{id}")]
    public async Task<ActionResult<bool>> BookReviewExists(int id)
    {
        var exists = await _bookReviewService.BookReviewExistsAsync(id);
        return Ok(exists);
    }



}
