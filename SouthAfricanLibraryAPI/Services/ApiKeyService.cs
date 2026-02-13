using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Models;
using System.Security.Cryptography;
using System.Text;

namespace SouthAfricanLibraryAPI.Services
{
    public class ApiKeyService : IApiKeyService
    {
        private readonly LibraryDbContext _context;

        public ApiKeyService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Staff?> ValidateApiKeyAsync(string apiKey)
        {
            return await _context.Staff
                .FirstOrDefaultAsync(s => s.ApiKey == apiKey && s.IsActive);
        }

        public async Task UpdateLastLoginAsync(int staffId)
        {
            var staff = await _context.Staff.FindAsync(staffId);
            if (staff != null)
            {
                staff.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<string> GenerateApiKeyAsync()
        {
            string apiKey;
            bool keyExists;
            
            do
            {
                apiKey = GenerateSecureApiKey();
                keyExists = await _context.Staff.AnyAsync(s => s.ApiKey == apiKey);
            } 
            while (keyExists);
            
            return apiKey;
        }

        private static string GenerateSecureApiKey()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[32]; // 256 bits
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).Replace("/", "_").Replace("+", "-").TrimEnd('=');
        }
    }
}