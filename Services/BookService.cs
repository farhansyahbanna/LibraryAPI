using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<BookDto> CreateBookAsync(CreateBookDto createBookDto);
    Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto);
    Task<bool> DeleteBookAsync(int id);
    Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm);
    Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(int categoryId);
}

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BookService(IBookRepository bookRepository, ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book == null ? null : MapToDto(book);
    }

    public async Task<BookDto> CreateBookAsync(CreateBookDto createBookDto)
    {
        if (createBookDto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.ExistsAsync(createBookDto.CategoryId.Value);
            if (!categoryExists)
                throw new ArgumentException("Category not found");
        }

        var book = new Book
        {
            Title = createBookDto.Title,
            Author = createBookDto.Author,
            ISBN = createBookDto.ISBN,
            PublicationYear = createBookDto.PublicationYear,
            CategoryId = createBookDto.CategoryId,
            Quantity = createBookDto.Quantity,
            AvailableQuantity = createBookDto.Quantity,
            Description = createBookDto.Description
        };

        var createdBook = await _bookRepository.AddAsync(book);
        var bookWithCategory = await _bookRepository.GetByIdAsync(createdBook.Id);
        
        return MapToDto(bookWithCategory!);
    }

    public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto updateBookDto)
    {
        var existingBook = await _bookRepository.GetByIdAsync(id);
        if (existingBook == null)
            return null;

        if (updateBookDto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.ExistsAsync(updateBookDto.CategoryId.Value);
            if (!categoryExists)
                throw new ArgumentException("Category not found");
        }

        if (updateBookDto.Title != null)
            existingBook.Title = updateBookDto.Title;
        if (updateBookDto.Author != null)
            existingBook.Author = updateBookDto.Author;
        if (updateBookDto.ISBN != null)
            existingBook.ISBN = updateBookDto.ISBN;
        if (updateBookDto.PublicationYear.HasValue)
            existingBook.PublicationYear = updateBookDto.PublicationYear;
        if (updateBookDto.CategoryId.HasValue)
            existingBook.CategoryId = updateBookDto.CategoryId;
        if (updateBookDto.Quantity.HasValue)
        {
            var difference = updateBookDto.Quantity.Value - existingBook.Quantity;
            existingBook.Quantity = updateBookDto.Quantity.Value;
            existingBook.AvailableQuantity += difference;
        }
        if (updateBookDto.Description != null)
            existingBook.Description = updateBookDto.Description;

        var updatedBook = await _bookRepository.UpdateAsync(existingBook);
        return updatedBook == null ? null : MapToDto(updatedBook);
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        return await _bookRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
    {
        var books = await _bookRepository.SearchAsync(searchTerm);
        return books.Select(MapToDto);
    }

    public async Task<IEnumerable<BookDto>> GetBooksByCategoryAsync(int categoryId)
    {
        var books = await _bookRepository.GetByCategoryAsync(categoryId);
        return books.Select(MapToDto);
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            PublicationYear = book.PublicationYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category?.Name,
            Quantity = book.Quantity,
            AvailableQuantity = book.AvailableQuantity,
            Description = book.Description,
            CreatedAt = book.CreatedAt
        };
    }
}
