using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SouthAfricanLibraryAPI.Models;
using SouthAfricanLibraryAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace SouthAfricanLibraryAPI.Controllers
{
    /// <summary>
    /// Books Controller - Supporting controller for Library theme requirements
    /// (Main focus remains on Members and Staff controllers as per project requirements)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBookService bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        /// <summary>
        /// Get all books with pagination
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <param name="pageSize">Page size (default: 10, max: 50)</param>
        /// <returns>List of books</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetBooks([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                if (page < 1) page = 1;
                if (pageSize < 1 || pageSize > 50) pageSize = 10;

                var books = await _bookService.GetAllBooksAsync(page, pageSize);

                _logger.LogInformation("Retrieved {Count} books for page {Page}", books.Count(), page);
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving books");
                return StatusCode(500, "An error occurred while retrieving books");
            }
        }

        /// <summary>
        /// Get a specific book by ID
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Book details</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                if (book == null)
                {
                    return NotFound($"Book with ID {id} not found");
                }

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID {BookId}", id);
                return StatusCode(500, "An error occurred while retrieving the book");
            }
        }

        /// <summary>
        /// Add a new book (Admin only)
        /// </summary>
        /// <param name="book">Book details</param>
        /// <returns>Created book</returns>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Book>> CreateBook([FromBody] Book book)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if book with same ISBN already exists
                var existingBook = await _bookService.GetBookByIsbnAsync(book.ISBN);
                if (existingBook != null)
                {
                    return Conflict($"A book with ISBN {book.ISBN} already exists");
                }

                var createdBook = await _bookService.CreateBookAsync(book);

                _logger.LogInformation("Book created: {BookTitle} (ID: {BookId})", createdBook.Title, createdBook.Id);
                return CreatedAtAction(nameof(GetBook), new { id = createdBook.Id }, createdBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book: {BookTitle}", book?.Title);
                return StatusCode(500, "An error occurred while creating the book");
            }
        }

        /// <summary>
        /// Update an existing book (Admin only)
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <param name="book">Updated book details</param>
        /// <returns>Updated book</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Book>> UpdateBook(int id, [FromBody] Book book)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingBook = await _bookService.GetBookByIdAsync(id);
                if (existingBook == null)
                {
                    return NotFound($"Book with ID {id} not found");
                }

                // Check if another book with the same ISBN exists
                var duplicateISBN = await _bookService.GetBookByIsbnAsync(book.ISBN);
                if (duplicateISBN != null && duplicateISBN.Id != id)
                {
                    return Conflict($"Another book with ISBN {book.ISBN} already exists");
                }

                var updatedBook = await _bookService.UpdateBookAsync(id, book);
                if (updatedBook == null)
                {
                    return NotFound($"Book with ID {id} not found");
                }

                _logger.LogInformation("Book updated: {BookTitle} (ID: {BookId})", updatedBook.Title, id);
                return Ok(updatedBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with ID {BookId}", id);
                return StatusCode(500, "An error occurred while updating the book");
            }
        }

        /// <summary>
        /// Remove a book (Admin only)
        /// </summary>
        /// <param name="id">Book ID</param>
        /// <returns>Success or error message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteBook(int id)
        {
            try
            {
                var deleted = await _bookService.DeleteBookAsync(id);
                if (!deleted)
                {
                    return NotFound($"Book with ID {id} not found");
                }

                _logger.LogInformation("Book deleted with ID: {BookId}", id);
                return Ok("Book deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with ID {BookId}", id);
                return StatusCode(500, "An error occurred while deleting the book");
            }
        }

        /// <summary>
        /// Search books by title, author, ISBN, or genre
        /// </summary>
        /// <param name="searchTerm">Search term</param>
        /// <returns>List of matching books</returns>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Book>>> SearchBooks([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest("Search term is required");
                }

                var books = await _bookService.SearchBooksAsync(searchTerm);

                _logger.LogInformation("Found {Count} books matching search term: {SearchTerm}", books.Count(), searchTerm);
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching books with term: {SearchTerm}", searchTerm);
                return StatusCode(500, "An error occurred while searching books");
            }
        }
    }
}