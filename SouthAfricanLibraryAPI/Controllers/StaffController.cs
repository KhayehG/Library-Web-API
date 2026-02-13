using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SouthAfricanLibraryAPI.Models;
using SouthAfricanLibraryAPI.Services;
using System.Security.Claims;

namespace SouthAfricanLibraryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        private readonly ILogger<StaffController> _logger;

        public StaffController(IStaffService staffService, ILogger<StaffController> logger)
        {
            _staffService = staffService;
            _logger = logger;
        }

        /// <summary>
        /// Get all staff members with pagination (Admin only)
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 100)</param>
        /// <returns>List of staff members</returns>
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Staff>>> GetStaff([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var staff = await _staffService.GetAllStaffAsync(page, pageSize);
                
                // Remove API keys from response for security
                var staffResponse = staff.Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Role,
                    s.EmployeeNumber,
                    s.Department,
                    s.Email,
                    s.PhoneNumber,
                    s.HireDate,
                    s.IsActive
                });
                
                _logger.LogInformation("Retrieved {Count} staff members for page {Page}", staff.Count(), page);
                return Ok(staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving staff members");
                return StatusCode(500, "An error occurred while retrieving staff members");
            }
        }

        /// <summary>
        /// Get a specific staff member by ID (Admin only)
        /// </summary>
        /// <param name="id">Staff ID</param>
        /// <returns>Staff member details</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetStaffMember(int id)
        {
            try
            {
                var staff = await _staffService.GetStaffByIdAsync(id);
                if (staff == null)
                {
                    _logger.LogWarning("Staff member with ID {StaffId} not found", id);
                    return NotFound($"Staff member with ID {id} not found");
                }

                // Remove API key from response for security
                var staffResponse = new
                {
                    staff.Id,
                    staff.Name,
                    staff.Role,
                    staff.EmployeeNumber,
                    staff.Department,
                    staff.Email,
                    staff.PhoneNumber,
                    staff.HireDate,
                    staff.IsActive
                };

                _logger.LogInformation("Retrieved staff member: {StaffName} ({StaffId})", staff.Name, id);
                return Ok(staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving staff member with ID {StaffId}", id);
                return StatusCode(500, "An error occurred while retrieving the staff member");
            }
        }

        /// <summary>
        /// Get staff member by employee number (Admin only)
        /// </summary>
        /// <param name="employeeNumber">Employee number</param>
        /// <returns>Staff member details</returns>
        [HttpGet("employee/{employeeNumber}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetStaffByEmployeeNumber(string employeeNumber)
        {
            try
            {
                var staff = await _staffService.GetStaffByEmployeeNumberAsync(employeeNumber);
                if (staff == null)
                {
                    _logger.LogWarning("Staff member with Employee Number {EmployeeNumber} not found", employeeNumber);
                    return NotFound($"Staff member with Employee Number {employeeNumber} not found");
                }

                // Remove API key from response for security
                var staffResponse = new
                {
                    staff.Id,
                    staff.Name,
                    staff.EmployeeNumber,
                    staff.Email,
                    staff.Role,
                    staff.Department,
                    staff.IsActive
                };

                _logger.LogInformation("Retrieved staff member by Employee Number: {StaffName}", staff.Name);
                return Ok(staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving staff member with Employee Number {EmployeeNumber}", employeeNumber);
                return StatusCode(500, "An error occurred while retrieving the staff member");
            }
        }

        /// <summary>
        /// Search staff members by name, email, employee number, department, or role (Admin only)
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching staff members</returns>
        [HttpGet("search")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<object>>> SearchStaff([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                var staff = await _staffService.SearchStaffAsync(searchTerm);
                
                // Remove API keys from response for security
                var staffResponse = staff.Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.EmployeeNumber,
                    s.Email,
                    s.Role,
                    s.Department,
                    s.IsActive
                });
                
                _logger.LogInformation("Found {Count} staff members matching search term: {SearchTerm}", staff.Count(), searchTerm);
                return Ok(staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching staff with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "An error occurred while searching staff members");
            }
        }

        /// <summary>
        /// Create a new staff member (Admin only)
        /// </summary>
        /// <param name="staff">Staff member details</param>
        /// <returns>Created staff member</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> CreateStaff([FromBody] Staff staff)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if staff with same employee number already exists
                var existingStaffByEmployeeNumber = await _staffService.GetStaffByEmployeeNumberAsync(staff.EmployeeNumber);
                if (existingStaffByEmployeeNumber != null)
                {
                    return Conflict($"A staff member with Employee Number {staff.EmployeeNumber} already exists");
                }

                var createdStaff = await _staffService.CreateStaffAsync(staff);
                
                // Return response without API key for security
                var staffResponse = new
                {
                    createdStaff.Id,
                    createdStaff.Name,
                    createdStaff.EmployeeNumber,
                    createdStaff.Email,
                    createdStaff.Role,
                    createdStaff.Department,
                    createdStaff.IsActive,
                    ApiKeyGenerated = !string.IsNullOrEmpty(createdStaff.ApiKey)
                };
                
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Staff member created: {StaffName} (ID: {StaffId}) by {UserEmail}", 
                    createdStaff.Name, createdStaff.Id, userEmail);

                return CreatedAtAction(nameof(GetStaffMember), new { id = createdStaff.Id }, staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating staff member: {StaffName}", staff?.Name);
                return StatusCode(500, "An error occurred while creating the staff member");
            }
        }

        /// <summary>
        /// Update an existing staff member (Admin only)
        /// </summary>
        /// <param name="id">Staff ID</param>
        /// <param name="staff">Updated staff details</param>
        /// <returns>Updated staff member</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> UpdateStaff(int id, [FromBody] Staff staff)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if another staff member with the same employee number exists (excluding current staff)
                var existingStaffByEmployeeNumber = await _staffService.GetStaffByEmployeeNumberAsync(staff.EmployeeNumber);
                if (existingStaffByEmployeeNumber != null && existingStaffByEmployeeNumber.Id != id)
                {
                    return Conflict($"Another staff member with Employee Number {staff.EmployeeNumber} already exists");
                }

                var updatedStaff = await _staffService.UpdateStaffAsync(id, staff);
                if (updatedStaff == null)
                {
                    _logger.LogWarning("Attempted to update non-existent staff member with ID {StaffId}", id);
                    return NotFound($"Staff member with ID {id} not found");
                }

                // Return response without API key for security
                var staffResponse = new
                {
                    updatedStaff.Id,
                    updatedStaff.Name,
                    updatedStaff.EmployeeNumber,
                    updatedStaff.Email,
                    updatedStaff.Role,
                    updatedStaff.Department,
                    updatedStaff.IsActive
                };

                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Staff member updated: {StaffName} (ID: {StaffId}) by {UserEmail}", 
                    updatedStaff.Name, id, userEmail);

                return Ok(staffResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating staff member with ID {StaffId}", id);
                return StatusCode(500, "An error occurred while updating the staff member");
            }
        }

        /// <summary>
        /// Deactivate or delete a staff member (Admin only)
        /// </summary>
        /// <param name="id">Staff ID</param>
        /// <returns>Success or error message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteStaff(int id)
        {
            try
            {
                var deleted = await _staffService.DeleteStaffAsync(id);
                if (!deleted)
                {
                    _logger.LogWarning("Attempted to delete non-existent staff member (ID: {StaffId})", id);
                    return NotFound($"Staff member with ID {id} not found");
                }

                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Staff member deleted/deactivated (ID: {StaffId}) by {UserEmail}", id, userEmail);

                return Ok("Staff member deleted/deactivated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting staff member with ID {StaffId}", id);
                return StatusCode(500, "An error occurred while deleting the staff member");
            }
        }

        /// <summary>
        /// Get current user's profile information
        /// </summary>
        /// <returns>Current user's staff profile</returns>
        [HttpGet("profile")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<object>> GetMyProfile()
        {
            try
            {
                var staffIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(staffIdClaim, out int staffId))
                {
                    return BadRequest("Invalid user identification");
                }

                var staff = await _staffService.GetStaffByIdAsync(staffId);
                if (staff == null)
                {
                    return NotFound("Staff profile not found");
                }

                // Return limited profile information (no API key or sensitive data)
                var profileResponse = new
                {
                    staff.Id,
                    staff.Name,
                    staff.EmployeeNumber,
                    staff.Email,
                    staff.PhoneNumber,
                    staff.Department,
                    staff.Role,
                    staff.HireDate,
                    staff.IsActive
                };

                return Ok(profileResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user profile");
                return StatusCode(500, "An error occurred while retrieving your profile");
            }
        }

        /// <summary>
        /// Get API key for a staff member (Admin only) - Used for initial setup
        /// </summary>
        /// <param name="id">Staff ID</param>
        /// <returns>API key information</returns>
        [HttpGet("{id}/api-key")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<object>> GetStaffApiKey(int id)
        {
            try
            {
                var staff = await _staffService.GetStaffByIdAsync(id);
                if (staff == null)
                {
                    return NotFound($"Staff member with ID {id} not found");
                }

                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("API key retrieved for staff member: {StaffName} (ID: {StaffId}) by {UserEmail}", 
                    staff.Name, id, userEmail);

                return Ok(new
                {
                    StaffId = staff.Id,
                    StaffName = staff.Name,
                    EmployeeNumber = staff.EmployeeNumber,
                    ApiKey = staff.ApiKey,
                    IsActive = staff.IsActive,
                    Message = "Store this API key securely. It will be needed for authentication."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving API key for staff member with ID {StaffId}", id);
                return StatusCode(500, "An error occurred while retrieving the API key");
            }
        }
    }
}