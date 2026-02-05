using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories;

public interface IBorrowingRepository
{
    Task<IEnumerable<Borrowing>> GetAllAsync();
    Task<Borrowing?> GetByIdAsync(int id);
    Task<Borrowing> AddAsync(Borrowing borrowing);
    Task<Borrowing?> UpdateAsync(Borrowing borrowing);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Borrowing>> GetByMemberAsync(int memberId);
    Task<IEnumerable<Borrowing>> GetByBookAsync(int bookId);
    Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync();
    Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync();
}

public class BorrowingRepository : IBorrowingRepository
{
    private readonly LibraryDbContext _context;

    public BorrowingRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Borrowing>> GetAllAsync()
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task<Borrowing?> GetByIdAsync(int id)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Borrowing> AddAsync(Borrowing borrowing)
    {
        borrowing.CreatedAt = DateTime.UtcNow;
        borrowing.BorrowDate = DateTime.UtcNow;
        
        _context.Borrowings.Add(borrowing);
        await _context.SaveChangesAsync();
        
        return borrowing;
    }

    public async Task<Borrowing?> UpdateAsync(Borrowing borrowing)
    {
        var existingBorrowing = await _context.Borrowings.FindAsync(borrowing.Id);
        if (existingBorrowing == null)
            return null;

        existingBorrowing.ReturnDate = borrowing.ReturnDate;
        existingBorrowing.Status = borrowing.Status;
        existingBorrowing.FineAmount = borrowing.FineAmount;
        existingBorrowing.Notes = borrowing.Notes;

        await _context.SaveChangesAsync();
        return existingBorrowing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var borrowing = await _context.Borrowings.FindAsync(id);
        if (borrowing == null)
            return false;

        _context.Borrowings.Remove(borrowing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Borrowing>> GetByMemberAsync(int memberId)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.MemberId == memberId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetByBookAsync(int bookId)
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.BookId == bookId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetActiveBorrowingsAsync()
    {
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.Status == "Borrowed")
            .OrderBy(b => b.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Borrowing>> GetOverdueBorrowingsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.Member)
            .Where(b => b.Status == "Borrowed" && b.DueDate < now)
            .OrderBy(b => b.DueDate)
            .ToListAsync();
    }
}
