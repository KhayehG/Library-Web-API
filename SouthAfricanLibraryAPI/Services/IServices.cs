using SouthAfricanLibraryAPI.Models;

namespace SouthAfricanLibraryAPI.Services
{
    public interface IApiKeyService
    {
        Task<Staff?> ValidateApiKeyAsync(string apiKey);
        Task UpdateLastLoginAsync(int staffId);
        Task<string> GenerateApiKeyAsync();
    }

    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(int page = 1, int pageSize = 10);
        Task<Member?> GetMemberByIdAsync(int id);
        Task<Member?> GetMemberByEmailAsync(string email);
        Task<Member> CreateMemberAsync(Member member);
        Task<Member?> UpdateMemberAsync(int id, Member member);
        Task<bool> DeleteMemberAsync(int id);
        Task<IEnumerable<Member>> SearchMembersAsync(string searchTerm);
        Task UpdateMemberFeesAsync(int memberId, decimal amount);
        Task UpdateBorrowedBooksAsync(int memberId, string borrowedBooks);
    }

    public interface IStaffService
    {
        Task<IEnumerable<Staff>> GetAllStaffAsync(int page = 1, int pageSize = 10);
        Task<Staff?> GetStaffByIdAsync(int id);
        Task<Staff?> GetStaffByEmployeeNumberAsync(string employeeNumber);
        Task<Staff> CreateStaffAsync(Staff staff);
        Task<Staff?> UpdateStaffAsync(int id, Staff staff);
        Task<bool> DeleteStaffAsync(int id);
        Task<IEnumerable<Staff>> SearchStaffAsync(string searchTerm);
    }
}