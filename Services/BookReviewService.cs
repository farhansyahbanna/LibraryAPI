
using LibraryAPI.Repositories;
using LibraryAPI.Models;
using LibraryAPI.DTOs;

namespace LibraryAPI.Services;

public interface IBookReviewService
{
    Task<IEnumerable<BookReviewDto>> GetAllBookReviewsAsync();
    Task<BookReviewDto?> GetBookReviewByIdAsync(int id);
    Task<BookReviewDto> CreateBookReviewAsync(CreateBookReviewDto CreateBookReviewDto);
    Task<BookReviewDto?> UpdateBookReviewAsync(int id, UpdateBookReviewDto updateBookReviewDto);
    Task<bool> DeleteBookReviewAsync(int id);
    Task<IEnumerable<BookReviewDto>> GetBookReviewsByBookAsync(int bookId);
    Task<IEnumerable<BookReviewDto>> GetBookReviewsByMemberAsync(int memberId);
    Task<double> GetAverageRatingForBookAsync(int bookId);
    Task<bool> BookReviewExistsAsync(int id);
}
public class BookReviewService : IBookReviewService
{
    private readonly IBookReviewRepository _bookReviewRepository;

    public BookReviewService(IBookReviewRepository bookReviewRepository)
    {
        _bookReviewRepository = bookReviewRepository;
    }

    public async Task<IEnumerable<BookReviewDto>> GetAllBookReviewsAsync()
    {
        var reviews = await _bookReviewRepository.GetAllAsync();
        return reviews.Select(MapToDto);
    }
    public async Task<BookReviewDto?> GetBookReviewByIdAsync(int id)
    {
        var br = await _bookReviewRepository.GetByIdAsync(id);
        return br == null ? null : MapToDto(br);
    }
    public async Task<BookReviewDto> CreateBookReviewAsync(CreateBookReviewDto createBookReviewDto)
    {
        var bookReview = new BookReview
        {
            BookId = createBookReviewDto.BookId,
            MemberId = createBookReviewDto.MemberId,
            Rating = createBookReviewDto.Rating,
            ReviewText = createBookReviewDto.ReviewText,
        };
        var addedReview = await _bookReviewRepository.AddAsync(bookReview);
        return MapToDto(addedReview);
    }
    public async Task<BookReviewDto?> UpdateBookReviewAsync(int id, UpdateBookReviewDto updateBookReviewDto)
    {
        var existingReview = await _bookReviewRepository.GetByIdAsync(id);
        if (existingReview == null) return null;
        if (updateBookReviewDto.Rating.HasValue)
            existingReview.Rating = updateBookReviewDto.Rating.Value;
        if (updateBookReviewDto.ReviewText != null)
            existingReview.ReviewText = updateBookReviewDto.ReviewText;
        var updatedReview = await _bookReviewRepository.UpdateAsync(existingReview);
        if (updatedReview == null) return null;
        return MapToDto(updatedReview);
    }

    public async Task<bool> DeleteBookReviewAsync(int id)
    {
        return await _bookReviewRepository.DeleteAsync(id);
    }
    public async Task<IEnumerable<BookReviewDto>> GetBookReviewsByBookAsync(int bookId)
    {
        var reviews = await _bookReviewRepository.GetByBookAsync(bookId);
        return reviews.Select(MapToDto);
    }
    public async Task<IEnumerable<BookReviewDto>> GetBookReviewsByMemberAsync(int memberId)
    {
        var reviews = await _bookReviewRepository.GetByMemberAsync(memberId);
        return reviews.Select(MapToDto);
    }
    public async Task<double> GetAverageRatingForBookAsync(int bookId)
    {
        return await _bookReviewRepository.GetAverageRatingForBookAsync(bookId);
    }
    public async Task<bool> BookReviewExistsAsync(int id)
    {
        return await _bookReviewRepository.ExistsAsync(id);
    }

    private static BookReviewDto MapToDto(BookReview br)
    {
        return new BookReviewDto
        {
            Id = br.Id,
            BookId = br.BookId,
            MemberId = br.MemberId,
            Rating = br.Rating,
            ReviewText = br.ReviewText,
            ReviewDate = br.ReviewDate,
            BookTitle = br.Book.Title,
            MemberName = br.Member.FullName,
        };
    }
}
