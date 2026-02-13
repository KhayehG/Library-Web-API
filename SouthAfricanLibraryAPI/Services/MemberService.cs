using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Models;

namespace SouthAfricanLibraryAPI.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryDbContext _context;

        public MemberService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Members
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member?> GetMemberByEmailAsync(string email)
        {
            return await _context.Members
                .FirstOrDefaultAsync(m => m.Email.ToLower() == email.ToLower());
        }

        public async Task<Member> CreateMemberAsync(Member member)
        {
            _context.Members.Add(member);
            await _context.SaveChangesAsync();
            return member;
        }

        public async Task<Member?> UpdateMemberAsync(int id, Member member)
        {
            var existingMember = await _context.Members.FindAsync(id);
            if (existingMember == null)
                return null;

            existingMember.Name = member.Name;
            existingMember.BorrowedBooks = member.BorrowedBooks;
            existingMember.Email = member.Email;
            existingMember.PhoneNumber = member.PhoneNumber;
            existingMember.Address = member.Address;
            existingMember.City = member.City;
            existingMember.Province = member.Province;
            existingMember.IsActive = member.IsActive;
            existingMember.OutstandingFees = member.OutstandingFees;
            existingMember.CurrentBookCount = member.CurrentBookCount;

            await _context.SaveChangesAsync();
            return existingMember;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
                return false;

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Member>> SearchMembersAsync(string searchTerm)
        {
            var lowercaseSearchTerm = searchTerm.ToLower();
            return await _context.Members
                .Where(m => m.Name.ToLower().Contains(lowercaseSearchTerm) ||
                           m.Email.ToLower().Contains(lowercaseSearchTerm) ||
                           m.City.ToLower().Contains(lowercaseSearchTerm) ||
                           m.Province.ToLower().Contains(lowercaseSearchTerm))
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task UpdateMemberFeesAsync(int memberId, decimal amount)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member != null)
            {
                member.OutstandingFees = Math.Max(0, member.OutstandingFees + amount);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateBorrowedBooksAsync(int memberId, string borrowedBooks)
        {
            var member = await _context.Members.FindAsync(memberId);
            if (member != null)
            {
                member.BorrowedBooks = borrowedBooks;
                // Count the number of books (split by comma and count non-empty entries)
                member.CurrentBookCount = string.IsNullOrWhiteSpace(borrowedBooks) ? 0 :
                    borrowedBooks.Split(',', StringSplitOptions.RemoveEmptyEntries).Length;
                await _context.SaveChangesAsync();
            }
        }
    }
}