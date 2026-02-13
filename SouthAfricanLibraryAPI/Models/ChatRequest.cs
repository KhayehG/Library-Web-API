using System.ComponentModel.DataAnnotations;

namespace SouthAfricanLibraryAPI.Models
{
    /// <summary>
    /// Chat request model for AI chatbot integration
    /// </summary>
    public class ChatRequest
    {
        [Required(ErrorMessage = "Message is required")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters")]
        public string Message { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "User context cannot exceed 50 characters")]
        public string? UserContext { get; set; }

        public int? MemberId { get; set; }
    }

    /// <summary>
    /// Chat response model for AI chatbot
    /// </summary>
    public class ChatResponse
    {
        public string Response { get; set; } = string.Empty;
        public List<BookRecommendation>? BookRecommendations { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string ChatbotVersion { get; set; } = "SA-Library-Bot v1.0";
    }

    /// <summary>
    /// Book recommendation model
    /// </summary>
    public class BookRecommendation
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}