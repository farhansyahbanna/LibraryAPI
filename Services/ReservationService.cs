using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Services;

public interface IReservationService
{
    Task<ReservationDto?> GetReservationByIdAsync(int id);
    Task<IEnumerable<ReservationDto>> GetAllReservationsAsync();
    Task<ReservationDto> CreateReservationAsync(CreateReservationDto createReservationDto);
    Task<ReservationDto?> CancelReservationAsync(int id, int userId, CancelReservationDto cancelDto);
    Task<ReservationDto?> FulfillReservationAsync(int id, FulfillReservationDto fulfillDto);
    Task<IEnumerable<ReservationDto>> GetReservationsByMemberAsync(int memberId);
    Task<IEnumerable<ReservationDto>> GetReservationsByBookAsync(int bookId);
    Task<IEnumerable<ReservationDto>> GetActiveReservationsAsync();
    Task<ReservationQueueDto> GetReservationQueueAsync(int bookId);
    Task<MemberReservationSummaryDto> GetMemberReservationSummaryAsync(int memberId);
    Task<ReservationStatisticsDto> GetReservationStatisticsAsync();
    Task<int> ProcessExpiredReservationsAsync();
}

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IMemberRepository _memberRepository;

    public ReservationService(
        IReservationRepository reservationRepository,
        IBookRepository bookRepository,
        IMemberRepository memberRepository)
    {
        _reservationRepository = reservationRepository;
        _bookRepository = bookRepository;
        _memberRepository = memberRepository;
    }

    public async Task<ReservationDto?> GetReservationByIdAsync(int id)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);
        if (reservation == null)
            return null;

        return await MapToDtoAsync(reservation);
    }

    public async Task<IEnumerable<ReservationDto>> GetAllReservationsAsync()
    {
        var reservations = await _reservationRepository.GetAllAsync();
        var dtos = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            dtos.Add(await MapToDtoAsync(reservation));
        }

        return dtos;
    }

    public async Task<ReservationDto> CreateReservationAsync(CreateReservationDto createReservationDto)
    {
        // Validasi book exists
        var book = await _bookRepository.GetByIdAsync(createReservationDto.BookId);
        if (book == null)
            throw new ArgumentException("Book not found");

        // Validasi member exists
        var member = await _memberRepository.GetByIdAsync(createReservationDto.MemberId);
        if (member == null)
            throw new ArgumentException("Member not found");

        // Cek member aktif
        if (!member.IsActive)
            throw new InvalidOperationException("Member is not active");

        // Cek apakah member sudah punya reservasi aktif untuk buku ini
        var hasActiveReservation = await _reservationRepository.HasActiveReservationAsync(
            createReservationDto.BookId,
            createReservationDto.MemberId);

        if (hasActiveReservation)
            throw new InvalidOperationException("Member already has an active reservation for this book");

        // Cek limit reservasi per member
        var activeReservationCount = await _reservationRepository.GetActiveReservationCountByMemberAsync(
            createReservationDto.MemberId);

        if (activeReservationCount >= ReservationSettings.MaxActiveReservationsPerMember)
            throw new InvalidOperationException(
                $"Member has reached the maximum limit of {ReservationSettings.MaxActiveReservationsPerMember} active reservations");

        // Cek apakah buku tersedia (jika tersedia, seharusnya langsung dipinjam, bukan direservasi)
        if (book.AvailableQuantity > 0)
            throw new InvalidOperationException("Book is currently available. Please borrow directly instead of reserving.");

        // Buat reservasi
        var reservation = new Reservation
        {
            BookId = createReservationDto.BookId,
            MemberId = createReservationDto.MemberId,
            ExpiryDate = DateTime.UtcNow.AddDays(createReservationDto.ExpiryDays),
            Priority = createReservationDto.Priority,
            Notes = createReservationDto.Notes,
            Status = ReservationStatus.Active
        };

        var createdReservation = await _reservationRepository.AddAsync(reservation);
        var reservationWithDetails = await _reservationRepository.GetByIdAsync(createdReservation.Id);

        return await MapToDtoAsync(reservationWithDetails!);
    }

    public async Task<ReservationDto?> CancelReservationAsync(int id, int userId, CancelReservationDto cancelDto)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);
        if (reservation == null)
            return null;

        if (reservation.Status != ReservationStatus.Active)
            throw new InvalidOperationException("Only active reservations can be cancelled");

        reservation.Status = ReservationStatus.Cancelled;
        reservation.CancelledDate = DateTime.UtcNow;
        reservation.CancelledBy = userId;
        reservation.CancellationReason = cancelDto.Reason;

        var updated = await _reservationRepository.UpdateAsync(reservation);
        return updated == null ? null : await MapToDtoAsync(updated);
    }

    public async Task<ReservationDto?> FulfillReservationAsync(int id, FulfillReservationDto fulfillDto)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);
        if (reservation == null)
            return null;

        if (reservation.Status != ReservationStatus.Active)
            throw new InvalidOperationException("Only active reservations can be fulfilled");

        // Cek apakah buku tersedia
        var book = await _bookRepository.GetByIdAsync(reservation.BookId);
        if (book == null || book.AvailableQuantity <= 0)
            throw new InvalidOperationException("Book is not available");

        reservation.Status = ReservationStatus.Fulfilled;
        reservation.FulfilledDate = DateTime.UtcNow;
        if (!string.IsNullOrEmpty(fulfillDto.Notes))
            reservation.Notes = fulfillDto.Notes;

        var updated = await _reservationRepository.UpdateAsync(reservation);
        return updated == null ? null : await MapToDtoAsync(updated);
    }

    public async Task<IEnumerable<ReservationDto>> GetReservationsByMemberAsync(int memberId)
    {
        var reservations = await _reservationRepository.GetByMemberAsync(memberId);
        var dtos = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            dtos.Add(await MapToDtoAsync(reservation));
        }

        return dtos;
    }

    public async Task<IEnumerable<ReservationDto>> GetReservationsByBookAsync(int bookId)
    {
        var reservations = await _reservationRepository.GetByBookAsync(bookId);
        var dtos = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            dtos.Add(await MapToDtoAsync(reservation));
        }

        return dtos;
    }

    public async Task<IEnumerable<ReservationDto>> GetActiveReservationsAsync()
    {
        var reservations = await _reservationRepository.GetActiveReservationsAsync();
        var dtos = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            dtos.Add(await MapToDtoAsync(reservation));
        }

        return dtos;
    }

    public async Task<ReservationQueueDto> GetReservationQueueAsync(int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book == null)
            throw new ArgumentException("Book not found");

        var reservations = await _reservationRepository.GetActiveReservationsByBookAsync(bookId);

        var queue = new ReservationQueueDto
        {
            BookId = bookId,
            BookTitle = book.Title,
            AvailableQuantity = book.AvailableQuantity,
            TotalReservations = reservations.Count(),
            Queue = new List<ReservationQueueItemDto>()
        };

        int position = 1;
        foreach (var reservation in reservations)
        {
            queue.Queue.Add(new ReservationQueueItemDto
            {
                ReservationId = reservation.Id,
                Position = position++,
                MemberName = reservation.Member?.FullName ?? "Unknown",
                ReservationDate = reservation.ReservationDate,
                ExpiryDate = reservation.ExpiryDate,
                Priority = reservation.Priority,
                Status = reservation.Status
            });
        }

        return queue;
    }

    public async Task<MemberReservationSummaryDto> GetMemberReservationSummaryAsync(int memberId)
    {
        var member = await _memberRepository.GetByIdAsync(memberId);
        if (member == null)
            throw new ArgumentException("Member not found");

        var allReservations = await _reservationRepository.GetByMemberAsync(memberId);
        var activeReservations = await _reservationRepository.GetActiveReservationsByMemberAsync(memberId);

        var summary = new MemberReservationSummaryDto
        {
            MemberId = memberId,
            MemberName = member.FullName,
            ActiveReservations = activeReservations.Count(),
            FulfilledReservations = allReservations.Count(r => r.Status == ReservationStatus.Fulfilled),
            CancelledReservations = allReservations.Count(r => r.Status == ReservationStatus.Cancelled),
            MaxAllowedReservations = ReservationSettings.MaxActiveReservationsPerMember,
            CanReserveMore = activeReservations.Count() < ReservationSettings.MaxActiveReservationsPerMember,
            CurrentReservations = new List<ReservationDto>()
        };

        foreach (var reservation in activeReservations)
        {
            summary.CurrentReservations.Add(await MapToDtoAsync(reservation));
        }

        return summary;
    }

    public async Task<ReservationStatisticsDto> GetReservationStatisticsAsync()
    {
        var allReservations = await _reservationRepository.GetAllAsync();

        var stats = new ReservationStatisticsDto
        {
            TotalActiveReservations = allReservations.Count(r => r.Status == ReservationStatus.Active),
            TotalFulfilledReservations = allReservations.Count(r => r.Status == ReservationStatus.Fulfilled),
            TotalCancelledReservations = allReservations.Count(r => r.Status == ReservationStatus.Cancelled),
            TotalExpiredReservations = allReservations.Count(r => r.Status == ReservationStatus.Expired)
        };

        var expiringSoon = await _reservationRepository.GetExpiringSoonAsync(24);
        stats.ReservationsExpiringSoon = expiringSoon.Count();

        // Top reserved books
        var bookReservations = allReservations
            .Where(r => r.Status == ReservationStatus.Active)
            .GroupBy(r => r.BookId)
            .OrderByDescending(g => g.Count())
            .Take(10);

        foreach (var group in bookReservations)
        {
            var book = await _bookRepository.GetByIdAsync(group.Key);
            if (book != null)
            {
                stats.TopReservedBooks.Add(new PopularBookReservationDto
                {
                    BookId = book.Id,
                    BookTitle = book.Title,
                    Author = book.Author,
                    ReservationCount = group.Count(),
                    ActiveReservations = group.Count(r => r.Status == ReservationStatus.Active)
                });
            }
        }

        return stats;
    }

    public async Task<int> ProcessExpiredReservationsAsync()
    {
        var expiredReservations = await _reservationRepository.GetExpiredReservationsAsync();
        int count = 0;

        foreach (var reservation in expiredReservations)
        {
            reservation.Status = ReservationStatus.Expired;
            await _reservationRepository.UpdateAsync(reservation);
            count++;
        }

        return count;
    }

    private async Task<ReservationDto> MapToDtoAsync(Reservation reservation)
    {
        var queuePosition = await _reservationRepository.GetQueuePositionAsync(reservation.Id);
        var book = await _bookRepository.GetByIdAsync(reservation.BookId);

        return new ReservationDto
        {
            Id = reservation.Id,
            BookId = reservation.BookId,
            BookTitle = reservation.Book?.Title ?? "Unknown",
            BookAuthor = reservation.Book?.Author ?? "Unknown",
            BookISBN = reservation.Book?.ISBN,
            MemberId = reservation.MemberId,
            MemberName = reservation.Member?.FullName ?? "Unknown",
            MemberEmail = reservation.Member?.Email ?? "Unknown",
            ReservationDate = reservation.ReservationDate,
            ExpiryDate = reservation.ExpiryDate,
            Status = reservation.Status,
            NotificationSent = reservation.NotificationSent,
            FulfilledDate = reservation.FulfilledDate,
            CancelledDate = reservation.CancelledDate,
            CancelledByUsername = reservation.CancelledByUser?.Username,
            CancellationReason = reservation.CancellationReason,
            Priority = reservation.Priority,
            Notes = reservation.Notes,
            CreatedAt = reservation.CreatedAt,
            QueuePosition = queuePosition,
            BookAvailable = book?.AvailableQuantity > 0
        };
    }
}