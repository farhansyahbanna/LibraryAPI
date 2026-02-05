
using LibraryAPI.Models;
using LibraryAPI.Data;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories
{
    public interface IBookReviewRepository
    {
        Task<IEnumerable<BookReview>> GetAllAsync();
        Task<BookReview?> GetByIdAsync(int id);
        Task<BookReview> AddAsync(BookReview bookReview);
        Task<BookReview?> UpdateAsync(BookReview bookReview);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<BookReview>> GetByBookAsync(int bookId);
        Task<IEnumerable<BookReview>> GetByMemberAsync(int memberId);
        Task<double> GetAverageRatingForBookAsync(int bookId);
        Task<bool> ExistsAsync(int id);


    }
    public class BookReviewRepository : IBookReviewRepository
    {
        private readonly LibraryDbContext _context;
        public BookReviewRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BookReview>> GetAllAsync()
        {
            return await _context.BookReviews
                .Include(br => br.Book)
                .Include(br => br.Member)
                .OrderByDescending(br => br.ReviewDate)
                .ToListAsync();
        }

        public async Task<BookReview?> GetByIdAsync(int id)
        {
            return await _context.BookReviews
                .Include(br => br.Book)
                .Include(br => br.Member)
                .FirstOrDefaultAsync(br => br.Id == id);
        }

        public async Task<BookReview> AddAsync(BookReview bookReview)
        {
            bookReview.ReviewDate = DateTime.UtcNow;
            _context.BookReviews.Add(bookReview);
            await _context.SaveChangesAsync();
            return bookReview;

        }

        public async Task<BookReview?> UpdateAsync(BookReview bookReview)
        {
            var existingReview = await _context.BookReviews.FindAsync(bookReview.Id);
            if (existingReview == null)
                return null;
            existingReview.Rating = bookReview.Rating;
            existingReview.ReviewText = bookReview.ReviewText;
            existingReview.ReviewDate = DateTime.UtcNow;
            _context.BookReviews.Update(existingReview);
            await _context.SaveChangesAsync();
            return existingReview;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existingReview = await _context.BookReviews.FindAsync(id);
            if (existingReview == null)
                return false;
            _context.BookReviews.Remove(existingReview);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<BookReview>> GetByBookAsync(int bookId)
        {
            return await _context.BookReviews
                .Include(br => br.Member)
                .Where(br => br.BookId == bookId)
                .OrderByDescending(br => br.ReviewDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<BookReview>> GetByMemberAsync(int memberId)
        {
            return await _context.BookReviews
                .Include(br => br.Book)
                .Where(br => br.MemberId == memberId)
                .OrderByDescending(br => br.ReviewDate)
                .ToListAsync();
        }

        public async Task<double> GetAverageRatingForBookAsync(int bookId)
        {
            return await _context.BookReviews
                .Where(br => br.BookId == bookId)
                .AverageAsync(br => (double?)br.Rating) ?? 0.0;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.BookReviews.AnyAsync(br => br.Id == id);
        }
    }
}
