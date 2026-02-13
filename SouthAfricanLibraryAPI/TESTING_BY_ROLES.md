# South African Library API — Testing Guide by Roles

This guide explains how to test the API using the seeded roles and API keys, which endpoints are available for each role, and example requests using the `X-API-Key` header.

## Quick Start
- Base URLs: `https://localhost:7168` and `http://localhost:5284`
- Swagger UI: open `https://localhost:7168/` (or `http://localhost:5284/`) in your browser
- In Swagger, click `Authorize` and enter your API key in the `X-API-Key` field

## Authentication & Roles
- Authentication is via the `X-API-Key` header. Keys belong to staff accounts.
- Roles are applied to requests based on the staff member’s role.
- Seeded keys:
  - Admin: Thabo Mthembu — `admin-key-0223`
  - Librarians: keys are generated at startup and logged to the console. Admin can also fetch any staff member’s API key via `GET /api/staff/{id}/api-key`.
- Member accounts do not have API keys; they can access public endpoints only (see Chatbot section).

## Role Access Overview
- Admin:
  - Full access to Members, Staff, and Books
  - Can view and manage staff, including retrieving staff API keys
  - Can create/update/delete books and delete members
- Librarian:
  - Full access to Members except delete
  - Read-only access to Books (list/search/view)
  - Can view their own staff profile only; cannot manage staff
- Member/Public:
  - No API key; can use public Chatbot endpoints

---

## Testing as Admin
Use header: `X-API-Key: admin-key-0223`

### Staff (Admin-only)
- List staff: `GET /api/staff?page=1&pageSize=10`
- Get staff by ID: `GET /api/staff/{id}`
- Get by employee number: `GET /api/staff/employee/{employeeNumber}`
- Search staff: `GET /api/staff/search?searchTerm=Thabo`
- Create staff: `POST /api/staff`
  - Body example:
    ```json
    {
      "name": "New Librarian",
      "role": "Librarian",
      "employeeNumber": "LIB010",
      "email": "new.librarian@nclibrary.co.za",
      "department": "Circulation",
      "isActive": true
    }
    ```
- Update staff: `PUT /api/staff/{id}` (same shape as create)
- Delete staff: `DELETE /api/staff/{id}`
- Retrieve staff API key: `GET /api/staff/{id}/api-key`

Example (PowerShell curl):
```
curl -X GET "https://localhost:7168/api/staff" -H "X-API-Key: admin-key-0223"
```

### Members (Admin or Librarian)
- List members: `GET /api/members?page=1&pageSize=10`
- Get member: `GET /api/members/{id}`
- Search: `GET /api/members/search?searchTerm=Lerato`
- Create: `POST /api/members`
  - Body example:
    ```json
    {
      "name": "Test Member",
      "email": "test.member@example.com",
      "phoneNumber": "0820000000",
      "address": "1 Test Street",
      "city": "Johannesburg",
      "province": "Gauteng",
      "isActive": true
    }
    ```
- Update: `PUT /api/members/{id}`
- Update fees: `POST /api/members/{id}/fees`
  - Body example: `25.50`
- Update borrowed books: `POST /api/members/{id}/borrowed-books`
  - Body example: `"Disgrace, Born a Crime"`
- Borrow a book: `POST /api/members/{memberId}/borrow/{bookTitle}`
- Return a book: `POST /api/members/{memberId}/return/{bookTitle}`
- Delete: `DELETE /api/members/{id}` (Admin only)

Example:
```
curl -X POST "https://localhost:7168/api/members/1/fees" -H "X-API-Key: admin-key-0223" -H "Content-Type: application/json" -d "25.5"
```

### Books
- List: `GET /api/books?page=1&pageSize=10`
- Get by ID: `GET /api/books/{id}`
- Search: `GET /api/books/search?searchTerm=Coetzee`
- Create: `POST /api/books` (Admin only)
  - Body example:
    ```json
    {
      "title": "New Book",
      "author": "Author Name",
      "isbn": "9780000000001",
      "publicationYear": 2024,
      "genre": "Fiction",
      "totalCopies": 2,
      "availableCopies": 2
    }
    ```
- Update: `PUT /api/books/{id}` (Admin only)
- Delete: `DELETE /api/books/{id}` (Admin only)

Example:
```
curl -X POST "https://localhost:7168/api/books" -H "X-API-Key: admin-key-0223" -H "Content-Type: application/json" -d @new-book.json
```

---

## Testing as Librarian
Obtain a Librarian API key (from startup console logs or ask Admin to fetch via `GET /api/staff/{id}/api-key`). Use header: `X-API-Key: {librarian-api-key}`

### Members (allowed)
- List, get, search, create, update
- Update fees: `POST /api/members/{id}/fees`
- Update borrowed books: `POST /api/members/{id}/borrowed-books`
- Borrow/Return: `POST /api/members/{memberId}/borrow/{bookTitle}` and `POST /api/members/{memberId}/return/{bookTitle}`
- Not allowed: `DELETE /api/members/{id}` (403 expected)

Example:
```
curl -X GET "https://localhost:7168/api/members" -H "X-API-Key: <LIBRARIAN_KEY>"
```

### Books (read-only)
- List, get by ID, search
- Not allowed: create/update/delete (403 expected)

Example:
```
curl -X GET "https://localhost:7168/api/books/search?searchTerm=Mandela" -H "X-API-Key: <LIBRARIAN_KEY>"
```

### Staff
- View own profile: `GET /api/staff/profile`
- Not allowed: listing/searching/creating/updating/deleting staff; retrieving API keys

Example:
```
curl -X GET "https://localhost:7168/api/staff/profile" -H "X-API-Key: <LIBRARIAN_KEY>"
```

---

## Testing as Member/Public
No API key required.

### Chatbot (public)
- Send message: `POST /api/chatbot/chat`
  - Body example:
    ```json
    {
      "message": "Recommend South African fiction",
      "userContext": "reader",
      "memberId": 1
    }
    ```
- Recommendations: `GET /api/chatbot/recommendations?query=fiction&memberId=1`
- Info: `GET /api/chatbot/info`
- Help: `GET /api/chatbot/help`
- South African books: `GET /api/chatbot/south-african-books`

Examples:
```
curl -X GET "https://localhost:7168/api/chatbot/help"
curl -X POST "https://localhost:7168/api/chatbot/chat" -H "Content-Type: application/json" -d "{ \"message\": \"Suggest books by Coetzee\" }"
```

---

## Testing via Swagger UI
- Open `https://localhost:7168/`
- Click `Authorize` and enter your API key in `X-API-Key`
- Try endpoints relevant to your role; Swagger shows required roles via `[Authorize(Roles=...)]` annotations
- Public endpoints (Chatbot) work without authorization

## Common Errors & Tips
- `401 Unauthorized`: Missing or invalid `X-API-Key`
- `403 Forbidden`: Authenticated but role lacks permission for the endpoint
- `404 Not Found`: Resource doesn’t exist (e.g., wrong ID)
- `409 Conflict`: Duplicate constraints (e.g., existing `ISBN`, `Email`, `EmployeeNumber`)
- Pagination limits: Members/Staff `pageSize` max 100; Books `pageSize` max 50
- Re-seeding: The database seeds once. If you need fresh seed data, drop the SQL Server LocalDB database and restart the app.

## Environment Notes
- Swagger is enabled in Development and pre-configured to use API Key auth.
- CORS policy `AllowAll` is enabled, so browser-based testing from other origins is permitted.