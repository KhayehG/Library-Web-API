using SouthAfricanLibraryAPI.Models;

namespace SouthAfricanLibraryAPI.Services
{
    public interface IBookService
    {
        Task<IEnumerable<Book>> GetAllBooksAsync(int page = 1, int pageSize = 10);
        Task<Book?> GetBookByIdAsync(int id);
        Task<Book?> GetBookByIsbnAsync(string isbn);
        Task<Book> CreateBookAsync(Book book);
        Task<Book?> UpdateBookAsync(int id, Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
        Task UpdateBookAvailabilityAsync(int bookId, int availableCopies);
    }
}