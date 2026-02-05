using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories;

public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(int id);
    Task<IEnumerable<Reservation>> GetAllAsync();
    Task<Reservation> AddAsync(Reservation reservation);
    Task<Reservation?> UpdateAsync(Reservation reservation);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Reservation>> GetByMemberAsync(int memberId);
    Task<IEnumerable<Reservation>> GetByBookAsync(int bookId);
    Task<IEnumerable<Reservation>> GetActiveReservationsAsync();
    Task<IEnumerable<Reservation>> GetActiveReservationsByBookAsync(int bookId);
    Task<IEnumerable<Reservation>> GetActiveReservationsByMemberAsync(int memberId);
    Task<IEnumerable<Reservation>> GetExpiredReservationsAsync();
    Task<IEnumerable<Reservation>> GetExpiringSoonAsync(int hours = 24);
    Task<int> GetActiveReservationCountByMemberAsync(int memberId);
    Task<int> GetQueuePositionAsync(int reservationId);
    Task<bool> HasActiveReservationAsync(int bookId, int memberId);
}

public class ReservationRepository : IReservationRepository
{
    private readonly LibraryDbContext _context;

    public ReservationRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<Reservation?> GetByIdAsync(int id)
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.CancelledByUser)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Reservation>> GetAllAsync()
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Include(r => r.CancelledByUser)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Reservation> AddAsync(Reservation reservation)
    {
        reservation.CreatedAt = DateTime.UtcNow;
        reservation.ReservationDate = DateTime.UtcNow;

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return reservation;
    }

    public async Task<Reservation?> UpdateAsync(Reservation reservation)
    {
        var existing = await _context.Reservations.FindAsync(reservation.Id);
        if (existing == null)
            return null;

        existing.Status = reservation.Status;
        existing.NotificationSent = reservation.NotificationSent;
        existing.FulfilledDate = reservation.FulfilledDate;
        existing.CancelledDate = reservation.CancelledDate;
        existing.CancelledBy = reservation.CancelledBy;
        existing.CancellationReason = reservation.CancellationReason;
        existing.Priority = reservation.Priority;
        existing.Notes = reservation.Notes;
        existing.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var reservation = await _context.Reservations.FindAsync(id);
        if (reservation == null)
            return false;

        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Reservation>> GetByMemberAsync(int memberId)
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.MemberId == memberId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetByBookAsync(int bookId)
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.ReservationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetActiveReservationsAsync()
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.Status == ReservationStatus.Active)
            .OrderBy(r => r.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetActiveReservationsByBookAsync(int bookId)
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.BookId == bookId && r.Status == ReservationStatus.Active)
            .OrderByDescending(r => r.Priority)
            .ThenBy(r => r.ReservationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetActiveReservationsByMemberAsync(int memberId)
    {
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.MemberId == memberId && r.Status == ReservationStatus.Active)
            .OrderBy(r => r.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetExpiredReservationsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.Status == ReservationStatus.Active && r.ExpiryDate < now)
            .ToListAsync();
    }

    public async Task<IEnumerable<Reservation>> GetExpiringSoonAsync(int hours = 24)
    {
        var now = DateTime.UtcNow;
        var threshold = now.AddHours(hours);

        return await _context.Reservations
            .Include(r => r.Book)
            .Include(r => r.Member)
            .Where(r => r.Status == ReservationStatus.Active &&
                       r.ExpiryDate >= now &&
                       r.ExpiryDate <= threshold)
            .ToListAsync();
    }

    public async Task<int> GetActiveReservationCountByMemberAsync(int memberId)
    {
        return await _context.Reservations
            .CountAsync(r => r.MemberId == memberId && r.Status == ReservationStatus.Active);
    }

    public async Task<int> GetQueuePositionAsync(int reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
            return 0;

        // Hitung posisi berdasarkan priority (descending) dan reservation date (ascending)
        var position = await _context.Reservations
            .Where(r => r.BookId == reservation.BookId &&
                       r.Status == ReservationStatus.Active &&
                       (r.Priority > reservation.Priority ||
                        (r.Priority == reservation.Priority && r.ReservationDate < reservation.ReservationDate)))
            .CountAsync();

        return position + 1; // Position starts from 1
    }

    public async Task<bool> HasActiveReservationAsync(int bookId, int memberId)
    {
        return await _context.Reservations
            .AnyAsync(r => r.BookId == bookId &&
                          r.MemberId == memberId &&
                          r.Status == ReservationStatus.Active);
    }
}