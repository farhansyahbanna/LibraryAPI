using LibraryAPI.Data;
using LibraryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryAPI.Repositories;

public interface IMemberRepository
{
    Task<IEnumerable<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member> AddAsync(Member member);
    Task<Member?> UpdateAsync(Member member);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Member>> SearchAsync(string searchTerm);
    Task<bool> ExistsAsync(int id);
}

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _context;

    public MemberRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Member>> GetAllAsync()
    {
        return await _context.Members
            .OrderBy(m => m.FullName)
            .ToListAsync();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await _context.Members
            .Include(m => m.Borrowings)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Member> AddAsync(Member member)
    {
        member.CreatedAt = DateTime.UtcNow;
        member.MembershipDate = DateTime.UtcNow;
        
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        
        return member;
    }

    public async Task<Member?> UpdateAsync(Member member)
    {
        var existingMember = await _context.Members.FindAsync(member.Id);
        if (existingMember == null)
            return null;

        existingMember.FullName = member.FullName;
        existingMember.Email = member.Email;
        existingMember.Phone = member.Phone;
        existingMember.Address = member.Address;
        existingMember.IsActive = member.IsActive;
        existingMember.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existingMember;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member == null)
            return false;

        _context.Members.Remove(member);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Member>> SearchAsync(string searchTerm)
    {
        return await _context.Members
            .Where(m => m.FullName.Contains(searchTerm) || 
                       m.Email.Contains(searchTerm) ||
                       (m.Phone != null && m.Phone.Contains(searchTerm)))
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Members.AnyAsync(m => m.Id == id);
    }
}
