using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary>
    /// Get all reservations
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Librarian}")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetAllReservations()
    {
        var reservations = await _reservationService.GetAllReservationsAsync();
        return Ok(reservations);
    }

    /// <summary>
    /// Get reservation by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationDto>> GetReservationById(int id)
    {
        var reservation = await _reservationService.GetReservationByIdAsync(id);
        if (reservation == null)
            return NotFound(new { message = "Reservation not found" });

        return Ok(reservation);
    }

    /// <summary>
    /// Create new reservation
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ReservationDto>> CreateReservation([FromBody] CreateReservationDto createReservationDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var reservation = await _reservationService.CreateReservationAsync(createReservationDto);
            return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cancel reservation
    /// </summary>
    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ReservationDto>> CancelReservation(int id, [FromBody] CancelReservationDto cancelDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized();

        var userId = int.Parse(userIdClaim.Value);

        try
        {
            var reservation = await _reservationService.CancelReservationAsync(id, userId, cancelDto);
            if (reservation == null)
                return NotFound(new { message = "Reservation not found" });

            return Ok(reservation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Fulfill reservation (mark as ready for pickup)
    /// </summary>
    [HttpPost("{id}/fulfill")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Librarian}")]
    public async Task<ActionResult<ReservationDto>> FulfillReservation(int id, [FromBody] FulfillReservationDto fulfillDto)
    {
        try
        {
            var reservation = await _reservationService.FulfillReservationAsync(id, fulfillDto);
            if (reservation == null)
                return NotFound(new { message = "Reservation not found" });

            return Ok(reservation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get reservations by member
    /// </summary>
    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetReservationsByMember(int memberId)
    {
        var reservations = await _reservationService.GetReservationsByMemberAsync(memberId);
        return Ok(reservations);
    }

    /// <summary>
    /// Get reservations by book (queue)
    /// </summary>
    [HttpGet("book/{bookId}")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetReservationsByBook(int bookId)
    {
        var reservations = await _reservationService.GetReservationsByBookAsync(bookId);
        return Ok(reservations);
    }

    /// <summary>
    /// Get active reservations only
    /// </summary>
    [HttpGet("active")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Librarian}")]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetActiveReservations()
    {
        var reservations = await _reservationService.GetActiveReservationsAsync();
        return Ok(reservations);
    }

    /// <summary>
    /// Get reservation queue for a book
    /// </summary>
    [HttpGet("queue/{bookId}")]
    public async Task<ActionResult<ReservationQueueDto>> GetReservationQueue(int bookId)
    {
        try
        {
            var queue = await _reservationService.GetReservationQueueAsync(bookId);
            return Ok(queue);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get member reservation summary
    /// </summary>
    [HttpGet("member/{memberId}/summary")]
    public async Task<ActionResult<MemberReservationSummaryDto>> GetMemberReservationSummary(int memberId)
    {
        try
        {
            var summary = await _reservationService.GetMemberReservationSummaryAsync(memberId);
            return Ok(summary);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get reservation statistics
    /// </summary>
    [HttpGet("statistics")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Librarian}")]
    public async Task<ActionResult<ReservationStatisticsDto>> GetReservationStatistics()
    {
        var stats = await _reservationService.GetReservationStatisticsAsync();
        return Ok(stats);
    }

    /// <summary>
    /// Process expired reservations (background job endpoint)
    /// </summary>
    [HttpPost("process-expired")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> ProcessExpiredReservations()
    {
        var count = await _reservationService.ProcessExpiredReservationsAsync();
        return Ok(new { message = $"Processed {count} expired reservations" });
    }
}