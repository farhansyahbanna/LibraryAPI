using LibraryAPI.DTOs;
using LibraryAPI.Models;
using LibraryAPI.Repositories;

namespace LibraryAPI.Services;

public interface IMemberService
{
    Task<IEnumerable<MemberDto>> GetAllMembersAsync();
    Task<MemberDto?> GetMemberByIdAsync(int id);
    Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto);
    Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto);
    Task<bool> DeleteMemberAsync(int id);
    Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm);
}

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        return members.Select(MapToDto);
    }

    public async Task<MemberDto?> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        return member == null ? null : MapToDto(member);
    }

    public async Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto)
    {
        var member = new Member
        {
            FullName = createMemberDto.FullName,
            Email = createMemberDto.Email,
            Phone = createMemberDto.Phone,
            Address = createMemberDto.Address
        };

        var createdMember = await _memberRepository.AddAsync(member);
        return MapToDto(createdMember);
    }

    public async Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto)
    {
        var existingMember = await _memberRepository.GetByIdAsync(id);
        if (existingMember == null)
            return null;

        if (updateMemberDto.FullName != null)
            existingMember.FullName = updateMemberDto.FullName;
        if (updateMemberDto.Email != null)
            existingMember.Email = updateMemberDto.Email;
        if (updateMemberDto.Phone != null)
            existingMember.Phone = updateMemberDto.Phone;
        if (updateMemberDto.Address != null)
            existingMember.Address = updateMemberDto.Address;
        if (updateMemberDto.IsActive.HasValue)
            existingMember.IsActive = updateMemberDto.IsActive.Value;

        var updatedMember = await _memberRepository.UpdateAsync(existingMember);
        return updatedMember == null ? null : MapToDto(updatedMember);
    }

    public async Task<bool> DeleteMemberAsync(int id)
    {
        return await _memberRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm)
    {
        var members = await _memberRepository.SearchAsync(searchTerm);
        return members.Select(MapToDto);
    }

    private static MemberDto MapToDto(Member member)
    {
        return new MemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            Phone = member.Phone,
            Address = member.Address,
            MembershipDate = member.MembershipDate,
            IsActive = member.IsActive,
            CreatedAt = member.CreatedAt
        };
    }
}
