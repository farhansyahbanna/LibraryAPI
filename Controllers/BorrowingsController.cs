using LibraryAPI.DTOs;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BorrowingsController : ControllerBase
{
    private readonly IBorrowingService _borrowingService;

    public BorrowingsController(IBorrowingService borrowingService)
    {
        _borrowingService = borrowingService;
    }

    /// <summary>
    /// Mendapatkan semua peminjaman
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetAllBorrowings()
    {
        var borrowings = await _borrowingService.GetAllBorrowingsAsync();
        return Ok(borrowings);
    }

    /// <summary>
    /// Mendapatkan peminjaman berdasarkan ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BorrowingDto>> GetBorrowingById(int id)
    {
        var borrowing = await _borrowingService.GetBorrowingByIdAsync(id);
        if (borrowing == null)
            return NotFound(new { message = "Borrowing not found" });

        return Ok(borrowing);
    }

    /// <summary>
    /// Mendapatkan peminjaman berdasarkan anggota
    /// </summary>
    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetBorrowingsByMember(int memberId)
    {
        var borrowings = await _borrowingService.GetBorrowingsByMemberAsync(memberId);
        return Ok(borrowings);
    }

    /// <summary>
    /// Mendapatkan peminjaman berdasarkan buku
    /// </summary>
    [HttpGet("book/{bookId}")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetBorrowingsByBook(int bookId)
    {
        var borrowings = await _borrowingService.GetBorrowingsByBookAsync(bookId);
        return Ok(borrowings);
    }

    /// <summary>
    /// Mendapatkan peminjaman aktif
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetActiveBorrowings()
    {
        var borrowings = await _borrowingService.GetActiveBorrowingsAsync();
        return Ok(borrowings);
    }

    /// <summary>
    /// Mendapatkan peminjaman yang terlambat
    /// </summary>
    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetOverdueBorrowings()
    {
        var borrowings = await _borrowingService.GetOverdueBorrowingsAsync();
        return Ok(borrowings);
    }

    /// <summary>
    /// Membuat peminjaman baru
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BorrowingDto>> CreateBorrowing([FromBody] CreateBorrowingDto createBorrowingDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var borrowing = await _borrowingService.CreateBorrowingAsync(createBorrowingDto);
            return CreatedAtAction(nameof(GetBorrowingById), new { id = borrowing.Id }, borrowing);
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
    /// Mengembalikan buku
    /// </summary>
    [HttpPost("{id}/return")]
    public async Task<ActionResult<BorrowingDto>> ReturnBook(int id, [FromBody] ReturnBookDto returnBookDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var borrowing = await _borrowingService.ReturnBookAsync(id, returnBookDto);
            if (borrowing == null)
                return NotFound(new { message = "Borrowing not found" });

            return Ok(borrowing);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Menghapus peminjaman
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBorrowing(int id)
    {
        var result = await _borrowingService.DeleteBorrowingAsync(id);
        if (!result)
            return NotFound(new { message = "Borrowing not found" });

        return NoContent();
    }
}
