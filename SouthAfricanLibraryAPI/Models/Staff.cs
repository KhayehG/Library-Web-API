using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SouthAfricanLibraryAPI.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role/Position is required")]
        [StringLength(50, ErrorMessage = "Role cannot exceed 50 characters")]
        public string Role { get; set; } = "Librarian"; // Admin, Librarian

        // Other relevant attributes for Library Staff
        [Required(ErrorMessage = "Employee number is required")]
        [StringLength(20, ErrorMessage = "Employee number cannot exceed 20 characters")]
        public string EmployeeNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters")]
        public string Department { get; set; } = string.Empty; // Circulation, Reference, Administration

        [Required(ErrorMessage = "Hire date is required")]
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; } = DateTime.UtcNow;

        [StringLength(200, ErrorMessage = "Job role cannot exceed 200 characters")]
        public string JobRole { get; set; } = string.Empty; // Detailed job responsibilities

        [StringLength(100, ErrorMessage = "Performance review cannot exceed 100 characters")]
        public string PerformanceReview { get; set; } = "Good"; // Excellent, Good, Satisfactory, Needs Improvement

        [StringLength(50, ErrorMessage = "Availability cannot exceed 50 characters")]
        public string Availability { get; set; } = "Full-time"; // Full-time, Part-time, Weekend

        [Required(ErrorMessage = "API Key is required")]
        [StringLength(100, ErrorMessage = "API Key cannot exceed 100 characters")]
        public string ApiKey { get; set; } = string.Empty; // For API authentication

        public bool IsActive { get; set; } = true;

        public DateTime LastLoginDate { get; set; }

        // Calculated properties
        [NotMapped]
        public double YearsEmployed
        {
            get
            {
                return (DateTime.Now - HireDate).TotalDays / 365.25;
            }
        }
    }
}