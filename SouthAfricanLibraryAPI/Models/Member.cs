using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SouthAfricanLibraryAPI.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        // Other relevant attributes for Library Members
        [StringLength(500, ErrorMessage = "Borrowed books list cannot exceed 500 characters")]
        public string BorrowedBooks { get; set; } = string.Empty; // Comma-separated list of borrowed book titles

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, ErrorMessage = "City cannot exceed 50 characters")]
        public string City { get; set; } = string.Empty; // Cape Town, Johannesburg, Durban, etc.

        [Required(ErrorMessage = "Province is required")]
        [StringLength(50, ErrorMessage = "Province cannot exceed 50 characters")]
        public string Province { get; set; } = string.Empty; // Western Cape, Gauteng, KwaZulu-Natal, etc.

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        [Range(0, double.MaxValue, ErrorMessage = "Outstanding fees must be non-negative")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal OutstandingFees { get; set; } = 0; // In South African Rand (ZAR)

        [Range(0, 10, ErrorMessage = "Current book count must be between 0 and 10")]
        public int CurrentBookCount { get; set; } = 0; // Number of currently borrowed books
    }
}