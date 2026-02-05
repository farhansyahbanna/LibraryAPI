using LibraryAPI.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("reservations")]
public class Reservation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("book_id")]
    public int BookId { get; set; }

    [Required]
    [Column("member_id")]
    public int MemberId { get; set; }

    [Column("reservation_date")]
    public DateTime ReservationDate { get; set; } = DateTime.UtcNow;

    [Column("expiry_date")]
    public DateTime ExpiryDate { get; set; }

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "Active"; // Active, Fulfilled, Cancelled, Expired

    [Column("notification_sent")]
    public bool NotificationSent { get; set; } = false;

    [Column("fulfilled_date")]
    public DateTime? FulfilledDate { get; set; }

    [Column("cancelled_date")]
    public DateTime? CancelledDate { get; set; }

    [Column("cancelled_by")]
    public int? CancelledBy { get; set; } // User ID who cancelled

    [MaxLength(500)]
    [Column("cancellation_reason")]
    public string? CancellationReason { get; set; }

    [Column("priority")]
    public int Priority { get; set; } = 0; // Higher number = higher priority

    [MaxLength(500)]
    [Column("notes")]
    public string? Notes { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation Properties
    [ForeignKey("BookId")]
    public Book Book { get; set; } = null!;

    [ForeignKey("MemberId")]
    public Member Member { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    public User? CancelledByUser { get; set; }
}

// Reservation Status Constants
public static class ReservationStatus
{
    public const string Active = "Active";
    public const string Fulfilled = "Fulfilled";
    public const string Cancelled = "Cancelled";
    public const string Expired = "Expired";
}

// Reservation Settings
public class ReservationSettings
{
    // Berapa hari reservasi berlaku
    public static int DefaultExpiryDays { get; set; } = 7;

    // Maksimal reservasi aktif per member
    public static int MaxActiveReservationsPerMember { get; set; } = 5;

    // Berapa hari sebelum notifikasi dikirim saat buku tersedia
    public static int NotificationReminderDays { get; set; } = 1;
}