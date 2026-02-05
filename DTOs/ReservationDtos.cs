using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.DTOs;

// Reservation DTO
public class ReservationDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string BookAuthor { get; set; } = string.Empty;
    public string? BookISBN { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public string MemberEmail { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool NotificationSent { get; set; }
    public DateTime? FulfilledDate { get; set; }
    public DateTime? CancelledDate { get; set; }
    public string? CancelledByUsername { get; set; }
    public string? CancellationReason { get; set; }
    public int Priority { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public int QueuePosition { get; set; } // Posisi dalam antrian
    public bool BookAvailable { get; set; } // Apakah buku tersedia
}

// Create Reservation Request
public class CreateReservationDto
{
    [Required(ErrorMessage = "Book ID is required")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Member ID is required")]
    public int MemberId { get; set; }

    [Range(1, 30, ErrorMessage = "Expiry days must be between 1 and 30")]
    public int ExpiryDays { get; set; } = 7; // Default 7 hari

    [Range(0, 10, ErrorMessage = "Priority must be between 0 and 10")]
    public int Priority { get; set; } = 0;

    [MaxLength(500)]
    public string? Notes { get; set; }
}

// Cancel Reservation Request
public class CancelReservationDto
{
    [Required(ErrorMessage = "Cancellation reason is required")]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}

// Reservation Queue DTO
public class ReservationQueueDto
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int AvailableQuantity { get; set; }
    public int TotalReservations { get; set; }
    public List<ReservationQueueItemDto> Queue { get; set; } = new();
}

public class ReservationQueueItemDto
{
    public int ReservationId { get; set; }
    public int Position { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int Priority { get; set; }
    public string Status { get; set; } = string.Empty;
}

// Reservation Statistics
public class ReservationStatisticsDto
{
    public int TotalActiveReservations { get; set; }
    public int TotalFulfilledReservations { get; set; }
    public int TotalCancelledReservations { get; set; }
    public int TotalExpiredReservations { get; set; }
    public int ReservationsExpiringSoon { get; set; } // Kadaluarsa dalam 24 jam
    public int MostReservedBooks { get; set; }
    public List<PopularBookReservationDto> TopReservedBooks { get; set; } = new();
}

public class PopularBookReservationDto
{
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int ReservationCount { get; set; }
    public int ActiveReservations { get; set; }
}

// Member Reservation Summary
public class MemberReservationSummaryDto
{
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int ActiveReservations { get; set; }
    public int FulfilledReservations { get; set; }
    public int CancelledReservations { get; set; }
    public int MaxAllowedReservations { get; set; }
    public bool CanReserveMore { get; set; }
    public List<ReservationDto> CurrentReservations { get; set; } = new();
}

// Fulfill Reservation Request (when book becomes available)
public class FulfillReservationDto
{
    [MaxLength(500)]
    public string? Notes { get; set; }
}