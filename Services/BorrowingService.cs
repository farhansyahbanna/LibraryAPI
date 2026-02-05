using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Services;

public interface IBorrowingService
{
    Task<IEnumerable<BorrowingDto>> GetAllBorrowingsAsync();
    Task<BorrowingDto?> GetBorrowingByIdAsync(int id);
    Task<BorrowingDto> CreateBorrowingAsync(CreateBorrowingDto createBorrowingDto);
    Task<BorrowingDto?> ReturnBookAsync(int id, ReturnBookDto returnBookDto);
    Task<bool> DeleteBorrowingAsync(int id);
    Task<IEnumerable<BorrowingDto>> GetBorrowingsByMemberAsync(int memberId);
    Task<IEnumerable<BorrowingDto>> GetBorrowingsByBookAsync(int bookId);
    Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync();
    Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync();
}

public class BorrowingService : IBorrowingService
{
    private readonly IBorrowingRepository _borrowingRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;
    private const decimal FinePerDay = 5000; // Rp 5000 per hari

    public BorrowingService(
        IBorrowingRepository borrowingRepository,
        IBookRepository bookRepository,
        IMemberRepository memberRepository)
    {
        _borrowingRepository = borrowingRepository;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<BorrowingDto>> GetAllBorrowingsAsync()
    {
        var borrowings = await _borrowingRepository.GetAllAsync();
        return borrowings.Select(MapToDto);
    }

    public async Task<BorrowingDto?> GetBorrowingByIdAsync(int id)
    {
        var borrowing = await _borrowingRepository.GetByIdAsync(id);
        return borrowing == null ? null : MapToDto(borrowing);
    }

    public async Task<BorrowingDto> CreateBorrowingAsync(CreateBorrowingDto createBorrowingDto)
    {
        // Validasi book exists
        var book = await _bookRepository.GetByIdAsync(createBorrowingDto.BookId);
        if (book == null)
            throw new ArgumentException("Book not found");

        // Validasi member exists
        var member = await _memberRepository.GetByIdAsync(createBorrowingDto.MemberId);
        if (member == null)
            throw new ArgumentException("Member not found");

        // Cek ketersediaan buku
        if (book.AvailableQuantity <= 0)
            throw new InvalidOperationException("Book is not available for borrowing");

        // Validasi member aktif
        if (!member.IsActive)
            throw new InvalidOperationException("Member is not active");

        var borrowing = new Borrowing
        {
            BookId = createBorrowingDto.BookId,
            MemberId = createBorrowingDto.MemberId,
            BorrowDate = DateTime.UtcNow,
            DueDate = createBorrowingDto.DueDate,
            Status = "Borrowed",
            Notes = createBorrowingDto.Notes
        };

        var createdBorrowing = await _borrowingRepository.AddAsync(borrowing);

        // Update available quantity
        book.AvailableQuantity--;
        await _bookRepository.UpdateAsync(book);

        var borrowingWithRelations = await _borrowingRepository.GetByIdAsync(createdBorrowing.Id);
        return MapToDto(borrowingWithRelations!);
    }

    public async Task<BorrowingDto?> ReturnBookAsync(int id, ReturnBookDto returnBookDto)
    {
        var borrowing = await _borrowingRepository.GetByIdAsync(id);
        if (borrowing == null)
            return null;

        if (borrowing.Status == "Returned")
            throw new InvalidOperationException("Book has already been returned");

        borrowing.ReturnDate = returnBookDto.ReturnDate;
        borrowing.Status = "Returned";
        
        // Hitung denda jika terlambat
        if (borrowing.ReturnDate > borrowing.DueDate)
        {
            var overdueDays = (borrowing.ReturnDate.Value - borrowing.DueDate).Days;
            borrowing.FineAmount = overdueDays * FinePerDay;
        }

        if (returnBookDto.Notes != null)
            borrowing.Notes = returnBookDto.Notes;

        var updatedBorrowing = await _borrowingRepository.UpdateAsync(borrowing);

        // Update available quantity
        var book = await _bookRepository.GetByIdAsync(borrowing.BookId);
        if (book != null)
        {
            book.AvailableQuantity++;
            await _bookRepository.UpdateAsync(book);
        }

        return updatedBorrowing == null ? null : MapToDto(updatedBorrowing);
    }

    public async Task<bool> DeleteBorrowingAsync(int id)
    {
        return await _borrowingRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<BorrowingDto>> GetBorrowingsByMemberAsync(int memberId)
    {
        var borrowings = await _borrowingRepository.GetByMemberAsync(memberId);
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetBorrowingsByBookAsync(int bookId)
    {
        var borrowings = await _borrowingRepository.GetByBookAsync(bookId);
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetActiveBorrowingsAsync()
    {
        var borrowings = await _borrowingRepository.GetActiveBorrowingsAsync();
        return borrowings.Select(MapToDto);
    }

    public async Task<IEnumerable<BorrowingDto>> GetOverdueBorrowingsAsync()
    {
        var borrowings = await _borrowingRepository.GetOverdueBorrowingsAsync();
        return borrowings.Select(MapToDto);
    }

    private static BorrowingDto MapToDto(Borrowing borrowing)
    {
        return new BorrowingDto
        {
            Id = borrowing.Id,
            BookId = borrowing.BookId,
            BookTitle = borrowing.Book?.Title ?? string.Empty,
            MemberId = borrowing.MemberId,
            MemberName = borrowing.Member?.FullName ?? string.Empty,
            BorrowDate = borrowing.BorrowDate,
            DueDate = borrowing.DueDate,
            ReturnDate = borrowing.ReturnDate,
            Status = borrowing.Status,
            FineAmount = borrowing.FineAmount,
            Notes = borrowing.Notes,
            CreatedAt = borrowing.CreatedAt
        };
    }
}
