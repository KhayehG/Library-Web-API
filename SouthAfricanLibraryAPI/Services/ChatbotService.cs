using SouthAfricanLibraryAPI.Models;
using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;

namespace SouthAfricanLibraryAPI.Services
{
    /// <summary>
    /// AI Chatbot service interface for book recommendations
    /// </summary>
    public interface IChatbotService
    {
        Task<ChatResponse> ProcessMessageAsync(ChatRequest request);
        Task<List<BookRecommendation>> GetBookRecommendationsAsync(string query, int? memberId = null);
    }

    /// <summary>
    /// AI Chatbot service implementation for South African Library
    /// Provides book recommendations and library assistance
    /// </summary>
    public class ChatbotService : IChatbotService
    {
        private readonly LibraryDbContext _context;
        private readonly ILogger<ChatbotService> _logger;

        public ChatbotService(LibraryDbContext context, ILogger<ChatbotService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ChatResponse> ProcessMessageAsync(ChatRequest request)
        {
            try
            {
                var response = new ChatResponse();
                var message = request.Message.ToLower().Trim();

                // Book recommendation queries
                if (message.Contains("recommend") || message.Contains("suggest") || message.Contains("book"))
                {
                    response.BookRecommendations = await GetBookRecommendationsAsync(message, request.MemberId);
                    response.Response = GenerateRecommendationResponse(response.BookRecommendations, message);
                }
                // Library hours and information
                else if (message.Contains("hours") || message.Contains("open") || message.Contains("close"))
                {
                    response.Response = "Our South African Library is open Monday-Friday: 8:00 AM - 6:00 PM, Saturday: 9:00 AM - 4:00 PM, Sunday: Closed. Public holidays follow Western Cape provincial schedule.";
                }
                // Borrowing information
                else if (message.Contains("borrow") || message.Contains("loan") || message.Contains("checkout"))
                {
                    response.Response = "Library members can borrow up to 5 books for 2 weeks. Books can be renewed once if not reserved by other members. No overdue fees for the first 3 days, then R2 per day per book.";
                }
                // Membership information
                else if (message.Contains("member") || message.Contains("join") || message.Contains("register"))
                {
                    response.Response = "To become a library member, bring a valid South African ID, proof of residence, and complete the registration form. Membership is free for residents of Western Cape, Gauteng, and KwaZulu-Natal provinces.";
                }
                // Location and contact
                else if (message.Contains("location") || message.Contains("address") || message.Contains("contact"))
                {
                    response.Response = "Main Branch: 123 Nelson Mandela Boulevard, Cape Town, 8001. Phone: (021) 555-0123. Email: info@salibrary.co.za. We also have branches in Johannesburg, Durban, and Port Elizabeth.";
                }
                // South African authors
                else if (message.Contains("south african") || message.Contains("local author") || message.Contains("sa author"))
                {
                    response.BookRecommendations = await GetSouthAfricanBooksAsync();
                    response.Response = "Here are some excellent books by South African authors that celebrate our rich literary heritage:";
                }
                // General greeting and help
                else if (message.Contains("hello") || message.Contains("hi") || message.Contains("help"))
                {
                    response.Response = "Sawubona! Welcome to the South African Library chatbot. I can help you with book recommendations, library hours, borrowing information, and general inquiries. How can I assist you today?";
                }
                // Default response
                else
                {
                    response.Response = "I'm here to help with library services and book recommendations. You can ask me about library hours, borrowing policies, book suggestions, or South African authors. What would you like to know?";
                }

                _logger.LogInformation("Chatbot processed message: {Message} for user context: {UserContext}", 
                    request.Message, request.UserContext);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chatbot message: {Message}", request.Message);
                return new ChatResponse 
                { 
                    Response = "I'm sorry, I'm experiencing technical difficulties. Please contact our library staff for assistance." 
                };
            }
        }

        public async Task<List<BookRecommendation>> GetBookRecommendationsAsync(string query, int? memberId = null)
        {
            try
            {
                var recommendations = new List<BookRecommendation>();
                query = query.ToLower();

                // Get member's borrowing history for personalized recommendations
                Member? member = null;
                if (memberId.HasValue)
                {
                    member = await _context.Members.FindAsync(memberId.Value);
                }

                // Search available books based on query
                var books = await _context.Books
                    .Where(b => b.AvailableCopies > 0)
                    .ToListAsync();

                // Genre-based recommendations
                if (query.Contains("fiction") || query.Contains("novel"))
                {
                    recommendations.AddRange(books.Where(b => b.Genre.ToLower().Contains("fiction"))
                        .Take(3)
                        .Select(b => new BookRecommendation
                        {
                            Title = b.Title,
                            Author = b.Author,
                            Genre = b.Genre,
                            Reason = "Great fiction that matches your interest",
                            IsAvailable = b.IsAvailable
                        }));
                }

                if (query.Contains("history") || query.Contains("historical"))
                {
                    recommendations.AddRange(books.Where(b => b.Genre.ToLower().Contains("history") || b.Title.ToLower().Contains("history"))
                        .Take(3)
                        .Select(b => new BookRecommendation
                        {
                            Title = b.Title,
                            Author = b.Author,
                            Genre = b.Genre,
                            Reason = "Excellent historical content",
                            IsAvailable = b.IsAvailable
                        }));
                }

                if (query.Contains("biography") || query.Contains("memoir"))
                {
                    recommendations.AddRange(books.Where(b => b.Genre.ToLower().Contains("biography") || b.Genre.ToLower().Contains("memoir"))
                        .Take(3)
                        .Select(b => new BookRecommendation
                        {
                            Title = b.Title,
                            Author = b.Author,
                            Genre = b.Genre,
                            Reason = "Inspiring life stories",
                            IsAvailable = b.IsAvailable
                        }));
                }

                // If no specific genre recommendations, provide popular South African books
                if (!recommendations.Any())
                {
                    recommendations = await GetSouthAfricanBooksAsync();
                }

                return recommendations.Take(5).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book recommendations for query: {Query}", query);
                return new List<BookRecommendation>();
            }
        }

        private async Task<List<BookRecommendation>> GetSouthAfricanBooksAsync()
        {
            var books = await _context.Books
                .Where(b => b.Author.Contains("Mandela") || 
                           b.Author.Contains("Paton") || 
                           b.Author.Contains("Noah") || 
                           b.Author.Contains("Coetzee") ||
                           b.Title.Contains("South Africa") ||
                           b.Title.Contains("Beloved Country"))
                .Take(5)
                .ToListAsync();

            return books.Select(b => new BookRecommendation
            {
                Title = b.Title,
                Author = b.Author,
                Genre = b.Genre,
                Reason = "Celebrated South African literature",
                IsAvailable = b.IsAvailable
            }).ToList();
        }

        private string GenerateRecommendationResponse(List<BookRecommendation>? recommendations, string query)
        {
            if (recommendations == null || !recommendations.Any())
            {
                return "I couldn't find specific book recommendations for your query, but our librarians would be happy to help you find something perfect! Visit our main desk or browse our South African authors section.";
            }

            var response = "Based on your interests, here are some book recommendations from our collection:\n\n";
            
            foreach (var book in recommendations)
            {
                response += $"📚 **{book.Title}** by {book.Author}\n";
                response += $"   Genre: {book.Genre}\n";
                response += $"   Why we recommend it: {book.Reason}\n";
                response += $"   Status: {(book.IsAvailable ? "✅ Available" : "❌ Currently borrowed")}\n\n";
            }

            response += "Would you like more information about any of these books or need help with something else?";
            return response;
        }
    }
}