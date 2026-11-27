# Library Catalog REST API — Lab 10

**Student:** Muhammad Ibraheem Tahir (`24-ST-019`)  
**Instructor:** Sir Umer  
**Course Lab:** Lab 10 — ASP.NET Core Web API

An ASP.NET Core 8.0 Web API for managing a campus library book catalog. The API uses an interface-driven repository (`IBookRepository`) backed by a thread-safe `ConcurrentDictionary<int, Book>` in-memory store, seeded with sample academic titles on startup.

## Architecture & Design

- `Models/Book.cs` — Domain entity representing a book (`Id`, `Title`, `Author`, `Isbn`, `Category`, `PublishedYear`, `CopiesAvailable`, `AddedAtUtc`).
- `Models/BookInputDto.cs` — Input DTO with data annotations and `IValidatableObject` rules (10- or 13-digit ISBN validation and realistic publication year bounds).
- `Repositories/IBookRepository.cs` — Repository abstraction decoupling the controller from storage details.
- `Repositories/InMemoryBookRepository.cs` — Thread-safe in-memory implementation using `ConcurrentDictionary` and `Interlocked.Increment`.
- `Controllers/BooksController.cs` — RESTful controller exposing CRUD endpoints plus optional `category` and `search` query filtering.

## Running the API

From the project folder (`Lab 10`):

```powershell
dotnet run
```

The HTTP profile listens at `http://localhost:5145`. Use `LibraryCatalog.http` in VS Code (REST Client) or `curl` / Postman to test the endpoints.

## API Endpoints

| Method | Route | Description | Success Response |
| --- | --- | --- | --- |
| `GET` | `/api/books` | List all books (supports `?category=` and `?search=`) | `200 OK` |
| `GET` | `/api/books/{id}` | Get a single book by ID | `200 OK` |
| `POST` | `/api/books` | Add a new book | `201 Created` + `Location` |
| `PUT` | `/api/books/{id}` | Update an existing book | `200 OK` |
| `DELETE` | `/api/books/{id}` | Remove a book | `204 No Content` |

### Sample Request (`POST /api/books`)

```json
{
  "title": "The Pragmatic Programmer",
  "author": "Andrew Hunt and David Thomas",
  "isbn": "9780135957059",
  "category": "Software Engineering",
  "publishedYear": 2019,
  "copiesAvailable": 5
}
```

### Error Responses

- **400 Bad Request:** Returned automatically by `[ApiController]` when validation fails (e.g., invalid ISBN format or out-of-range year).
- **404 Not Found:** Returned as `ProblemDetails` when a requested book ID does not exist:

```json
{
  "title": "Book not found",
  "status": 404,
  "detail": "No book with ID 999 was found in the catalog."
}
```
