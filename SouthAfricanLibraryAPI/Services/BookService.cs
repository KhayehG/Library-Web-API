using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Models;

namespace SouthAfricanLibraryAPI.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Books
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book?> GetBookByIsbnAsync(string isbn)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.ISBN == isbn);
        }

        public async Task<Book> CreateBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book?> UpdateBookAsync(int id, Book book)
        {
            var existingBook = await _context.Books.FindAsync(id);
            if (existingBook == null)
                return null;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.ISBN = book.ISBN;
            existingBook.PublicationYear = book.PublicationYear;
            existingBook.Genre = book.Genre;
            existingBook.TotalCopies = book.TotalCopies;
            existingBook.AvailableCopies = book.AvailableCopies;

            await _context.SaveChangesAsync();
            return existingBook;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            var lowercaseSearchTerm = searchTerm.ToLower();
            return await _context.Books
                .Where(b => b.Title.ToLower().Contains(lowercaseSearchTerm) ||
                           b.Author.ToLower().Contains(lowercaseSearchTerm) ||
                           b.ISBN.Contains(searchTerm) ||
                           b.Genre.ToLower().Contains(lowercaseSearchTerm))
                .OrderBy(b => b.Title)
                .ToListAsync();
        }

        public async Task UpdateBookAvailabilityAsync(int bookId, int availableCopies)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book != null)
            {
                book.AvailableCopies = Math.Max(0, availableCopies);
                await _context.SaveChangesAsync();
            }
        }
    }
}