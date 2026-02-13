using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SouthAfricanLibraryAPI.Models;
using SouthAfricanLibraryAPI.Services;

namespace SouthAfricanLibraryAPI.Controllers
{
    /// <summary>
    /// AI Chatbot Controller for Library Book Recommendations and Assistance
    /// Provides intelligent responses to user queries about books, library services, and recommendations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ChatbotController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(IChatbotService chatbotService, ILogger<ChatbotController> logger)
        {
            _chatbotService = chatbotService;
            _logger = logger;
        }

        /// <summary>
        /// Send a message to the AI chatbot for book recommendations and library assistance
        /// </summary>
        /// <param name="request">Chat request containing user message and context</param>
        /// <returns>AI-generated response with book recommendations</returns>
        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var response = await _chatbotService.ProcessMessageAsync(request);
                
                _logger.LogInformation("Chatbot conversation - User: {Message}, Response generated", request.Message);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chatbot message: {Message}", request?.Message);
                return StatusCode(500, new ChatResponse 
                { 
                    Response = "I'm sorry, I'm experiencing technical difficulties. Please contact our library staff for assistance." 
                });
            }
        }

        /// <summary>
        /// Get book recommendations based on query (without authentication for public access)
        /// </summary>
        /// <param name="query">Search query for book recommendations</param>
        /// <param name="memberId">Optional member ID for personalized recommendations</param>
        /// <returns>List of book recommendations</returns>
        [HttpGet("recommendations")]
        public async Task<ActionResult<List<BookRecommendation>>> GetRecommendations(
            [FromQuery] string query, 
            [FromQuery] int? memberId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest("Query parameter is required for book recommendations");
                }

                var recommendations = await _chatbotService.GetBookRecommendationsAsync(query, memberId);
                
                _logger.LogInformation("Book recommendations requested for query: {Query}, Member: {MemberId}", 
                    query, memberId);
                
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book recommendations for query: {Query}", query);
                return StatusCode(500, "An error occurred while getting book recommendations");
            }
        }

        /// <summary>
        /// Get chatbot information and capabilities
        /// </summary>
        /// <returns>Chatbot information</returns>
        [HttpGet("info")]
        public ActionResult<object> GetChatbotInfo()
        {
            return Ok(new
            {
                Name = "SA Library Assistant",
                Version = "1.0.0",
                Description = "AI-powered chatbot for South African Library system providing book recommendations and library assistance",
                Capabilities = new[]
                {
                    "Book recommendations based on genre, author, or topic",
                    "Library hours and location information",
                    "Borrowing policies and membership details",
                    "South African authors and literature suggestions",
                    "General library assistance and FAQ"
                },
                SupportedLanguages = new[] { "English" },
                SouthAfricanFeatures = new[]
                {
                    "Local author recommendations",
                    "South African literature focus",
                    "Provincial library information",
                    "Cultural context awareness"
                }
            });
        }

        /// <summary>
        /// Get quick help and usage examples for the chatbot
        /// </summary>
        /// <returns>Help information and example queries</returns>
        [HttpGet("help")]
        public ActionResult<object> GetHelp()
        {
            return Ok(new
            {
                Usage = "Send POST requests to /api/chatbot/chat with a ChatRequest object containing your message",
                ExampleQueries = new[]
                {
                    "Recommend some fiction books",
                    "What are your library hours?",
                    "How do I borrow books?",
                    "Suggest books by South African authors",
                    "I need help with my membership",
                    "What's available in biography section?",
                    "Tell me about Nelson Mandela books"
                },
                MessageFormat = new
                {
                    Message = "Your question or request (required)",
                    UserContext = "Optional context like 'student', 'researcher' (optional)",
                    MemberId = "Your member ID for personalized recommendations (optional)"
                },
                Tips = new[]
                {
                    "Be specific about genres or topics you're interested in",
                    "Mention if you're looking for South African content",
                    "Include your member ID for personalized recommendations",
                    "Ask about library services, hours, and policies"
                }
            });
        }

        /// <summary>
        /// Get South African literature recommendations (public endpoint)
        /// </summary>
        /// <returns>Curated list of South African books</returns>
        [HttpGet("south-african-books")]
        public async Task<ActionResult<List<BookRecommendation>>> GetSouthAfricanBooks()
        {
            try
            {
                var recommendations = await _chatbotService.GetBookRecommendationsAsync("south african authors");
                
                _logger.LogInformation("South African book recommendations requested");
                
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting South African book recommendations");
                return StatusCode(500, "An error occurred while getting South African book recommendations");
            }
        }
    }
}