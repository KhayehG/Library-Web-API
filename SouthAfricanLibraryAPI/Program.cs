using Microsoft.EntityFrameworkCore;
using SouthAfricanLibraryAPI.Data;
using SouthAfricanLibraryAPI.Middleware;
using SouthAfricanLibraryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add controllers with XML support
builder.Services.AddControllers(options =>
{
    // Add XML formatters for serialization
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
})
.AddXmlSerializerFormatters() // Add XML serialization support
.AddXmlDataContractSerializerFormatters(); // Add DataContract XML support

// Add custom services
builder.Services.AddScoped<IApiKeyService, ApiKeyService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IStaffService, StaffService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();

// Add authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("LibrarianOrAdmin", policy => policy.RequireRole("Admin", "Librarian"));
    options.AddPolicy("MemberOrStaff", policy => policy.RequireRole("Admin", "Librarian", "Member"));
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "South African Library API", 
        Version = "v1",
        Description = "A comprehensive library management system API for South African libraries",
        Contact = new OpenApiContact
        {
            Name = "Library System Support",
            Email = "support@salibrary.co.za"
        }
    });
    
    // Add API Key authentication to Swagger
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. X-API-Key: My_API_Key",
        In = ParameterLocation.Header,
        Name = "X-API-Key",
        Type = SecuritySchemeType.ApiKey
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Name = "X-API-Key",
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            new string[] {}
        }
    });
});

// Add CORS if needed
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "South African Library API v1");
        c.RoutePrefix = string.Empty; // Makes Swagger UI the default page
    });
}

// Enforce HTTPS
app.UseHttpsRedirection();

// Add CORS
app.UseCors("AllowAll");

// Add custom API Key authentication middleware
app.UseMiddleware<ApiKeyAuthMiddleware>();

// Add authorization
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Initialize database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    try
    {
        // Apply migrations to ensure clean SQL Server database with only required tables
        await context.Database.MigrateAsync();
        
        // Seed data only for Members and Staff
        await SeedData.Initialize(scope.ServiceProvider);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating the database.");
    }
}

app.Run();
