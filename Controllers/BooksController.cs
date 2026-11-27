using LibraryCatalog.Models;
using LibraryCatalog.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

/// <summary>
/// RESTful API controller for managing books in the library catalog.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookRepository _repository;

    public BooksController(IBookRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Book>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Book>> GetBooks([FromQuery] string? category, [FromQuery] string? search)
    {
        var books = _repository.GetAll(category, search);
        return Ok(books);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Book>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<Book> GetBookById(int id)
    {
        var book = _repository.GetById(id);
        if (book is null)
        {
            return BookNotFound(id);
        }

        return Ok(book);
    }

    [HttpPost]
    [ProducesResponseType<Book>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<Book> CreateBook([FromBody] BookInputDto input)
    {
        var created = _repository.Add(input);
        return CreatedAtAction(nameof(GetBookById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<Book>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<Book> UpdateBook(int id, [FromBody] BookInputDto input)
    {
        var updated = _repository.Update(id, input);
        if (updated is null)
        {
            return BookNotFound(id);
        }

        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult DeleteBook(int id)
    {
        if (!_repository.Remove(id))
        {
            return BookNotFound(id);
        }

        return NoContent();
    }

    private NotFoundObjectResult BookNotFound(int id)
    {
        return NotFound(new ProblemDetails
        {
            Title = "Book not found",
            Status = StatusCodes.Status404NotFound,
            Detail = $"No book with ID {id} was found in the catalog."
        });
    }
}
