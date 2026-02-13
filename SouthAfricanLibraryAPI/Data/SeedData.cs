using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SouthAfricanLibraryAPI.Models;
using SouthAfricanLibraryAPI.Services;

namespace SouthAfricanLibraryAPI.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new LibraryDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<LibraryDbContext>>());

            // Check if database has been seeded
            if (context.Members.Any() || context.Staff.Any())
            {
                return; // Database has been seeded
            }

            var apiKeyService = serviceProvider.GetRequiredService<IApiKeyService>();
            var logger = serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");



            // Seed Staff Members with South African context (Entity 2: Staff/Admin)
            var staff = new[]
            {
                new Staff
                {
                    Name = "Thabo Mthembu",
                    Role = "Admin",
                    EmployeeNumber = "LIB001",
                    Email = "thabo.mthembu@nclibrary.co.za",
                    PhoneNumber = "0117891234",
                    Department = "Administration",
                    HireDate = DateTime.Parse("2015-03-15"),
                    JobRole = "Head Librarian - Overall library management and administration",
                    PerformanceReview = "Excellent",
                    Availability = "Full-time",
                    ApiKey = "admin-key-0223",
                    IsActive = true
                },
                new Staff
                {
                    Name = "Sarah van der Merwe",
                    Role = "Librarian",
                    EmployeeNumber = "LIB002",
                    Email = "sarah.vandermerwe@nclibrary.co.za",
                    PhoneNumber = "0216542188",
                    Department = "Reference Services",
                    HireDate = DateTime.Parse("2018-07-10"),
                    JobRole = "Senior Librarian - Reference services and community outreach",
                    PerformanceReview = "Excellent",
                    Availability = "Full-time",
                    ApiKey = await apiKeyService.GenerateApiKeyAsync(),
                    IsActive = true
                },
                new Staff
                {
                    Name = "Nombuso Dlamini",
                    Role = "Librarian",
                    EmployeeNumber = "LIB003",
                    Email = "nombuso.dlamini@nclibrary.co.za",
                    PhoneNumber = "0319876543",
                    Department = "Circulation",
                    HireDate = DateTime.Parse("2020-02-01"),
                    JobRole = "Assistant Librarian - Circulation and student services",
                    PerformanceReview = "Good",
                    Availability = "Full-time",
                    ApiKey = await apiKeyService.GenerateApiKeyAsync(),
                    IsActive = true
                }
            };

            context.Staff.AddRange(staff);
            await context.SaveChangesAsync();



            // Also log to console for easy copying
            Console.WriteLine("=== STAFF API KEYS FOR TESTING ===");
            Console.WriteLine("Thabo Mthembu (Admin): admin-key-0223");
            foreach (var staffMember in staff.Where(s => s.Name != "Thabo Mthembu"))
            {
                Console.WriteLine($"{staffMember.Name} ({staffMember.Role}): {staffMember.ApiKey}");
            }
            Console.WriteLine("===================================");

            // Seed Members with South African context (Entity 1: Members)
            var members = new[]
            {
                new Member
                {
                    Name = "Lerato Molefe",
                    BorrowedBooks = "Cry the Beloved Country, Long Walk to Freedom",
                    Email = "lerato.molefe@gmail.com",
                    PhoneNumber = "0823456789",
                    Address = "25 Vilakazi Street, Orlando West",
                    City = "Soweto",
                    Province = "Gauteng",
                    RegistrationDate = DateTime.Parse("2023-01-15"),
                    IsActive = true,
                    OutstandingFees = 0,
                    CurrentBookCount = 2
                },
                new Member
                {
                    Name = "Pieter Botha",
                    BorrowedBooks = "Born a Crime",
                    Email = "pieter.botha@outlook.com",
                    PhoneNumber = "0214567890",
                    Address = "142 Kloof Street",
                    City = "Cape Town",
                    Province = "Western Cape",
                    RegistrationDate = DateTime.Parse("2022-08-10"),
                    IsActive = true,
                    OutstandingFees = 0,
                    CurrentBookCount = 1
                },
                new Member
                {
                    Name = "Nomfundo Ngubane",
                    BorrowedBooks = "",
                    Email = "nomfundo.ngubane@yahoo.com",
                    PhoneNumber = "0319876543",
                    Address = "56 Berea Road",
                    City = "Durban",
                    Province = "KwaZulu-Natal",
                    RegistrationDate = DateTime.Parse("2021-11-20"),
                    IsActive = true,
                    OutstandingFees = 0,
                    CurrentBookCount = 0
                },
                new Member
                {
                    Name = "Ahmed Abrahams",
                    BorrowedBooks = "Disgrace",
                    Email = "ahmed.abrahams@gmail.com",
                    PhoneNumber = "0216547893",
                    Address = "78 Hanover Street, District Six",
                    City = "Cape Town",
                    Province = "Western Cape",
                    RegistrationDate = DateTime.Parse("2023-03-05"),
                    IsActive = true,
                    OutstandingFees = 0,
                    CurrentBookCount = 1
                },
                new Member
                {
                    Name = "Thandiwe Khumalo",
                    BorrowedBooks = "Coconut, The Conservationist",
                    Email = "thandiwe.khumalo@hotmail.com",
                    PhoneNumber = "0117891234",
                    Address = "34 Pritchard Street",
                    City = "Johannesburg",
                    Province = "Gauteng",
                    RegistrationDate = DateTime.Parse("2022-05-18"),
                    IsActive = true,
                    OutstandingFees = 25.50m, // Has some outstanding fees
                    CurrentBookCount = 2
                }
            };

            context.Members.AddRange(members);
            await context.SaveChangesAsync();

            // Seed some sample books for Library theme requirements and AI chatbot recommendations
            var books = new[]
            {
                new Book
                {
                    Title = "Cry, the Beloved Country",
                    Author = "Alan Paton",
                    ISBN = "9780743262170",
                    PublicationYear = 1948,
                    Genre = "Fiction",
                    TotalCopies = 3,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "Long Walk to Freedom",
                    Author = "Nelson Mandela",
                    ISBN = "9780316548182",
                    PublicationYear = 1994,
                    Genre = "Biography",
                    TotalCopies = 5,
                    AvailableCopies = 5
                },
                new Book
                {
                    Title = "Born a Crime",
                    Author = "Trevor Noah",
                    ISBN = "9780399588198",
                    PublicationYear = 2016,
                    Genre = "Memoir",
                    TotalCopies = 4,
                    AvailableCopies = 3
                },
                new Book
                {
                    Title = "Disgrace",
                    Author = "J.M. Coetzee",
                    ISBN = "9780099284826",
                    PublicationYear = 1999,
                    Genre = "Fiction",
                    TotalCopies = 2,
                    AvailableCopies = 1
                },
                new Book
                {
                    Title = "The Conservationist",
                    Author = "Nadine Gordimer",
                    ISBN = "9780140188299",
                    PublicationYear = 1974,
                    Genre = "Fiction",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "Coconut",
                    Author = "Kopano Matlwa",
                    ISBN = "9781770091436",
                    PublicationYear = 2007,
                    Genre = "Fiction",
                    TotalCopies = 3,
                    AvailableCopies = 1
                },
                new Book
                {
                    Title = "Waiting for the Barbarians",
                    Author = "J.M. Coetzee",
                    ISBN = "9780143039549",
                    PublicationYear = 1980,
                    Genre = "Fiction",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "Burger's Daughter",
                    Author = "Nadine Gordimer",
                    ISBN = "9780140061512",
                    PublicationYear = 1979,
                    Genre = "Fiction",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "Biko",
                    Author = "Donald Woods",
                    ISBN = "9780805208344",
                    PublicationYear = 1978,
                    Genre = "Biography",
                    TotalCopies = 2,
                    AvailableCopies = 2
                },
                new Book
                {
                    Title = "The Power of One",
                    Author = "Bryce Courtenay",
                    ISBN = "9780345373281",
                    PublicationYear = 1989,
                    Genre = "Historical Fiction",
                    TotalCopies = 3,
                    AvailableCopies = 3
                }
            };

            context.Books.AddRange(books);
            await context.SaveChangesAsync();
        }
    }
}

