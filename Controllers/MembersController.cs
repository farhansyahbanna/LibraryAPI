using LibraryAPI.DTOs;
using LibraryAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    /// <summary>
    /// Mendapatkan semua anggota
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetAllMembers()
    {
        var members = await _memberService.GetAllMembersAsync();
        return Ok(members);
    }

    /// <summary>
    /// Mendapatkan anggota berdasarkan ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDto>> GetMemberById(int id)
    {
        var member = await _memberService.GetMemberByIdAsync(id);
        if (member == null)
            return NotFound(new { message = "Member not found" });

        return Ok(member);
    }

    /// <summary>
    /// Mencari anggota berdasarkan kata kunci
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> SearchMembers([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { message = "Search query is required" });

        var members = await _memberService.SearchMembersAsync(query);
        return Ok(members);
    }

    /// <summary>
    /// Menambahkan anggota baru
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MemberDto>> CreateMember([FromBody] CreateMemberDto createMemberDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var member = await _memberService.CreateMemberAsync(createMemberDto);
        return CreatedAtAction(nameof(GetMemberById), new { id = member.Id }, member);
    }

    /// <summary>
    /// Mengupdate anggota
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<MemberDto>> UpdateMember(int id, [FromBody] UpdateMemberDto updateMemberDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var member = await _memberService.UpdateMemberAsync(id, updateMemberDto);
        if (member == null)
            return NotFound(new { message = "Member not found" });

        return Ok(member);
    }

    /// <summary>
    /// Menghapus anggota
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteMember(int id)
    {
        var result = await _memberService.DeleteMemberAsync(id);
        if (!result)
            return NotFound(new { message = "Member not found" });

        return NoContent();
    }
}
