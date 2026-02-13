using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Services;
using System.Security.Claims;

namespace SouthAfricanLibraryAPI.Middleware
{
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyAuthMiddleware> _logger;
        private const string ApiKeyHeaderName = "X-API-Key";

        public ApiKeyAuthMiddleware(RequestDelegate next, ILogger<ApiKeyAuthMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IApiKeyService apiKeyService)
        {
            // Skip authentication for Swagger endpoints and development
            var path = context.Request.Path.Value?.ToLower();
            if (path != null && (path.Contains("swagger") || path.Contains("weatherforecast") || context.Request.Method == "OPTIONS"))
            {
                await _next(context);
                return;
            }

            // Extract API key from header
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("API Key missing from request to {Path}", context.Request.Path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key is missing");
                return;
            }

            var apiKey = extractedApiKey.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogWarning("Empty API Key provided for request to {Path}", context.Request.Path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key is required");
                return;
            }

            // Validate API key and get user information
            var staffMember = await apiKeyService.ValidateApiKeyAsync(apiKey);
            if (staffMember == null)
            {
                _logger.LogWarning("Invalid API Key provided: {ApiKey}", apiKey);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            // Check if staff member is active
            if (!staffMember.IsActive)
            {
                _logger.LogWarning("Inactive staff member attempted access: {StaffId}", staffMember.Id);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Account is inactive");
                return;
            }

            // Create claims for the authenticated user
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, staffMember.Id.ToString()),
                new Claim(ClaimTypes.Name, staffMember.Name),
                new Claim(ClaimTypes.Email, staffMember.Email),
                new Claim(ClaimTypes.Role, staffMember.Role),
                new Claim("EmployeeNumber", staffMember.EmployeeNumber),
                new Claim("Department", staffMember.Department)
            };

            var identity = new ClaimsIdentity(claims, "ApiKey");
            var principal = new ClaimsPrincipal(identity);
            context.User = principal;

            _logger.LogInformation("User authenticated: {UserName} ({Role})", staffMember.Name, staffMember.Role);

            // Update last login date
            await apiKeyService.UpdateLastLoginAsync(staffMember.Id);

            await _next(context);
        }
    }
}