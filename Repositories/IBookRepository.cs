using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

/// <summary>
/// Abstraction for managing book records in the library catalog.
/// </summary>
public interface IBookRepository
{
    IReadOnlyList<Book> GetAll(string? category = null, string? search = null);
    Book? GetById(int id);
    Book Add(BookInputDto input);
    Book? Update(int id, BookInputDto input);
    bool Remove(int id);
}
