using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Models;

namespace SouthAfricanLibraryAPI.Services
{
    public class StaffService : IStaffService
    {
        private readonly LibraryDbContext _context;
        private readonly IApiKeyService _apiKeyService;

        public StaffService(LibraryDbContext context, IApiKeyService apiKeyService)
        {
            _context = context;
            _apiKeyService = apiKeyService;
        }

        public async Task<IEnumerable<Staff>> GetAllStaffAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Staff
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Staff?> GetStaffByIdAsync(int id)
        {
            return await _context.Staff
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Staff?> GetStaffByEmployeeNumberAsync(string employeeNumber)
        {
            return await _context.Staff
                .FirstOrDefaultAsync(s => s.EmployeeNumber == employeeNumber);
        }

        public async Task<Staff> CreateStaffAsync(Staff staff)
        {
            // Generate API key for new staff member
            staff.ApiKey = await _apiKeyService.GenerateApiKeyAsync();
            
            _context.Staff.Add(staff);
            await _context.SaveChangesAsync();
            return staff;
        }

        public async Task<Staff?> UpdateStaffAsync(int id, Staff staff)
        {
            var existingStaff = await _context.Staff.FindAsync(id);
            if (existingStaff == null)
                return null;

            existingStaff.Name = staff.Name;
            existingStaff.Role = staff.Role;
            existingStaff.EmployeeNumber = staff.EmployeeNumber;
            existingStaff.Email = staff.Email;
            existingStaff.PhoneNumber = staff.PhoneNumber;
            existingStaff.Department = staff.Department;
            existingStaff.JobRole = staff.JobRole;
            existingStaff.PerformanceReview = staff.PerformanceReview;
            existingStaff.Availability = staff.Availability;
            existingStaff.IsActive = staff.IsActive;

            await _context.SaveChangesAsync();
            return existingStaff;
        }

        public async Task<bool> DeleteStaffAsync(int id)
        {
            var staff = await _context.Staff.FindAsync(id);
            if (staff == null)
                return false;

            // Just deactivate instead of deleting
            staff.IsActive = false;
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Staff>> SearchStaffAsync(string searchTerm)
        {
            var lowercaseSearchTerm = searchTerm.ToLower();
            return await _context.Staff
                .Where(s => s.Name.ToLower().Contains(lowercaseSearchTerm) ||
                           s.Email.ToLower().Contains(lowercaseSearchTerm) ||
                           s.EmployeeNumber.Contains(searchTerm) ||
                           s.Department.ToLower().Contains(lowercaseSearchTerm) ||
                           s.Role.ToLower().Contains(lowercaseSearchTerm))
                .OrderBy(s => s.Name)
                .ToListAsync();
        }
    }
}