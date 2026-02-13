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
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;
        private readonly ILogger<MembersController> _logger;

        public MembersController(IMemberService memberService, ILogger<MembersController> logger)
        {
            _memberService = memberService;
            _logger = logger;
        }

        /// <summary>
        /// Get all members with pagination (Admin and Librarian only)
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 100)</param>
        /// <returns>List of members</returns>
        [HttpGet]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<IEnumerable<Member>>> GetMembers([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 10;

                var members = await _memberService.GetAllMembersAsync(page, pageSize);
                
                _logger.LogInformation("Retrieved {Count} members for page {Page}", members.Count(), page);
                return Ok(members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving members");
                return StatusCode(500, "An error occurred while retrieving members");
            }
        }

        /// <summary>
        /// Get a specific member by ID
        /// </summary>
        /// <param name="id">Member ID</param>
        /// <returns>Member details</returns>
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<Member>> GetMember(int id)
        {
            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                if (member == null)
                {
                    _logger.LogWarning("Member with ID {MemberId} not found", id);
                    return NotFound($"Member with ID {id} not found");
                }

                _logger.LogInformation("Retrieved member: {MemberName} ({MemberId})", member.Name, id);
                return Ok(member);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving member with ID {MemberId}", id);
                return StatusCode(500, "An error occurred while retrieving the member");
            }
        }

        /// <summary>
        /// Search members by name, email, city, or province
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching members</returns>
        [HttpGet("search")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<IEnumerable<Member>>> SearchMembers([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                var members = await _memberService.SearchMembersAsync(searchTerm);
                
                _logger.LogInformation("Found {Count} members matching search term: {SearchTerm}", members.Count(), searchTerm);
                return Ok(members);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching members with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "An error occurred while searching members");
            }
        }

        /// <summary>
        /// Create a new member
        /// </summary>
        /// <param name="member">Member details</param>
        /// <returns>Created member</returns>
        [HttpPost]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<Member>> CreateMember([FromBody] Member member)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if member with same email already exists
                var existingMemberByEmail = await _memberService.GetMemberByEmailAsync(member.Email);
                if (existingMemberByEmail != null)
                {
                    return Conflict($"A member with email {member.Email} already exists");
                }

                var createdMember = await _memberService.CreateMemberAsync(member);
                
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Member created: {MemberName} (ID: {MemberId}) by {UserEmail}", 
                    createdMember.Name, createdMember.Id, userEmail);

                return CreatedAtAction(nameof(GetMember), new { id = createdMember.Id }, createdMember);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating member: {MemberName}", member?.Name);
                return StatusCode(500, "An error occurred while creating the member");
            }
        }

        /// <summary>
        /// Update an existing member
        /// </summary>
        /// <param name="id">Member ID</param>
        /// <param name="member">Updated member details</param>
        /// <returns>Updated member</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult<Member>> UpdateMember(int id, [FromBody] Member member)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if another member with the same email exists (excluding current member)
                var existingMemberByEmail = await _memberService.GetMemberByEmailAsync(member.Email);
                if (existingMemberByEmail != null && existingMemberByEmail.Id != id)
                {
                    return Conflict($"Another member with email {member.Email} already exists");
                }

                var updatedMember = await _memberService.UpdateMemberAsync(id, member);
                if (updatedMember == null)
                {
                    _logger.LogWarning("Attempted to update non-existent member with ID {MemberId}", id);
                    return NotFound($"Member with ID {id} not found");
                }

                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Member updated: {MemberName} (ID: {MemberId}) by {UserEmail}", 
                    updatedMember.Name, id, userEmail);

                return Ok(updatedMember);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating member with ID {MemberId}", id);
                return StatusCode(500, "An error occurred while updating the member");
            }
        }

        /// <summary>
        /// Delete a member (Admin only)
        /// </summary>
        /// <param name="id">Member ID</param>
        /// <returns>Success or error message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteMember(int id)
        {
            try
            {
                var deleted = await _memberService.DeleteMemberAsync(id);
                if (!deleted)
                {
                    _logger.LogWarning("Attempted to delete non-existent member (ID: {MemberId})", id);
                    return NotFound($"Member with ID {id} not found");
                }

                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Member deleted (ID: {MemberId}) by {UserEmail}", id, userEmail);

                return Ok("Member deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting member with ID {MemberId}", id);
                return StatusCode(500, "An error occurred while deleting the member");
            }
        }

        /// <summary>
        /// Update member fees (Admin and Librarian only)
        /// </summary>
        /// <param name="id">Member ID</param>
        /// <param name="amount">Amount to add/subtract from outstanding fees</param>
        /// <returns>Success message</returns>
        [HttpPost("{id}/fees")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult> UpdateMemberFees(int id, [FromBody] decimal amount)
        {
            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                if (member == null)
                {
                    return NotFound($"Member with ID {id} not found");
                }

                await _memberService.UpdateMemberFeesAsync(id, amount);
                
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Member fees updated: {MemberName} (ID: {MemberId}) - Amount: R{Amount} by {UserEmail}", 
                    member.Name, id, amount, userEmail);

                return Ok($"Member fees updated successfully. Amount: R{amount:F2}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating fees for member with ID {MemberId}", id);
                return StatusCode(500, "An error occurred while updating member fees");
            }
        }

        /// <summary>
        /// Update member's borrowed books list
        /// </summary>
        /// <param name="id">Member ID</param>
        /// <param name="borrowedBooks">Comma-separated list of borrowed book titles</param>
        /// <returns>Success message</returns>
        [HttpPost("{id}/borrowed-books")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult> UpdateBorrowedBooks(int id, [FromBody] string borrowedBooks)
        {
            try
            {
                var member = await _memberService.GetMemberByIdAsync(id);
                if (member == null)
                {
                    return NotFound($"Member with ID {id} not found");
                }

                await _memberService.UpdateBorrowedBooksAsync(id, borrowedBooks ?? string.Empty);
                
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                _logger.LogInformation("Member borrowed books updated: {MemberName} (ID: {MemberId}) by {UserEmail}", 
                    member.Name, id, userEmail);

                return Ok($"Member borrowed books updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating borrowed books for member with ID {MemberId}", id);
                return StatusCode(500, "An error occurred while updating member borrowed books");
            }
        }

        /// <summary>
        /// Simulate borrowing a book (Library theme requirement)
        /// </summary>
        /// <param name="memberId">Member ID</param>
        /// <param name="bookTitle">Book title to borrow</param>
        /// <returns>Success or error message</returns>
        [HttpPost("{memberId}/borrow/{bookTitle}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult> BorrowBook(int memberId, string bookTitle)
        {
            try
            {
                var member = await _memberService.GetMemberByIdAsync(memberId);
                if (member == null)
                {
                    return NotFound($"Member with ID {memberId} not found");
                }

                // Simple implementation: add book to borrowed books list
                var currentBooks = string.IsNullOrEmpty(member.BorrowedBooks) 
                    ? new List<string>() 
                    : member.BorrowedBooks.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                
                if (!currentBooks.Contains(bookTitle))
                {
                    currentBooks.Add(bookTitle);
                    var updatedBorrowedBooks = string.Join(", ", currentBooks);
                    await _memberService.UpdateBorrowedBooksAsync(memberId, updatedBorrowedBooks);
                }

                _logger.LogInformation("Book '{BookTitle}' borrowed by member ID {MemberId}", bookTitle, memberId);
                return Ok($"Book '{bookTitle}' successfully borrowed by {member.Name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error borrowing book for member ID {MemberId}", memberId);
                return StatusCode(500, "An error occurred while borrowing the book");
            }
        }

        /// <summary>
        /// Simulate returning a book (Library theme requirement)
        /// </summary>
        /// <param name="memberId">Member ID</param>
        /// <param name="bookTitle">Book title to return</param>
        /// <returns>Success or error message</returns>
        [HttpPost("{memberId}/return/{bookTitle}")]
        [Authorize(Roles = "Admin,Librarian")]
        public async Task<ActionResult> ReturnBook(int memberId, string bookTitle)
        {
            try
            {
                var member = await _memberService.GetMemberByIdAsync(memberId);
                if (member == null)
                {
                    return NotFound($"Member with ID {memberId} not found");
                }

                // Simple implementation: remove book from borrowed books list
                var currentBooks = string.IsNullOrEmpty(member.BorrowedBooks) 
                    ? new List<string>() 
                    : member.BorrowedBooks.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                
                if (currentBooks.Contains(bookTitle))
                {
                    currentBooks.Remove(bookTitle);
                    var updatedBorrowedBooks = string.Join(", ", currentBooks);
                    await _memberService.UpdateBorrowedBooksAsync(memberId, updatedBorrowedBooks);
                    
                    _logger.LogInformation("Book '{BookTitle}' returned by member ID {MemberId}", bookTitle, memberId);
                    return Ok($"Book '{bookTitle}' successfully returned by {member.Name}");
                }
                else
                {
                    return BadRequest($"Member {member.Name} has not borrowed '{bookTitle}'");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning book for member ID {MemberId}", memberId);
                return StatusCode(500, "An error occurred while returning the book");
            }
        }
    }
}