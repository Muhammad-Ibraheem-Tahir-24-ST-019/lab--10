using System.Collections.Concurrent;
using LibraryCatalog.Models;

namespace LibraryCatalog.Repositories;

/// <summary>
/// Thread-safe in-memory implementation of <see cref="IBookRepository"/> seeded with sample academic books.
/// </summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<int, Book> _books = new();
    private int _sequence;

    public InMemoryBookRepository()
    {
        SeedInitialBooks();
    }

    public IReadOnlyList<Book> GetAll(string? category = null, string? search = null)
    {
        IEnumerable<Book> query = _books.Values;

        if (!string.IsNullOrWhiteSpace(category))
        {
            var trimmedCategory = category.Trim();
            query = query.Where(b => b.Category.Equals(trimmedCategory, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(b =>
                b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                b.Isbn.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.OrderBy(b => b.Id).ToArray();
    }

    public Book? GetById(int id)
    {
        _books.TryGetValue(id, out var book);
        return book;
    }

    public Book Add(BookInputDto input)
    {
        var id = Interlocked.Increment(ref _sequence);
        var book = new Book
        {
            Id = id,
            Title = input.Title.Trim(),
            Author = input.Author.Trim(),
            Isbn = input.Isbn.Trim(),
            Category = input.Category.Trim(),
            PublishedYear = input.PublishedYear,
            CopiesAvailable = input.CopiesAvailable,
            AddedAtUtc = DateTime.UtcNow
        };

        _books[id] = book;
        return book;
    }

    public Book? Update(int id, BookInputDto input)
    {
        if (!_books.TryGetValue(id, out var existing))
        {
            return null;
        }

        var updated = new Book
        {
            Id = id,
            Title = input.Title.Trim(),
            Author = input.Author.Trim(),
            Isbn = input.Isbn.Trim(),
            Category = input.Category.Trim(),
            PublishedYear = input.PublishedYear,
            CopiesAvailable = input.CopiesAvailable,
            AddedAtUtc = existing.AddedAtUtc
        };

        _books[id] = updated;
        return updated;
    }

    public bool Remove(int id)
    {
        return _books.TryRemove(id, out _);
    }

    private void SeedInitialBooks()
    {
        Add(new BookInputDto
        {
            Title = "Clean Code",
            Author = "Robert C. Martin",
            Isbn = "9780132350884",
            Category = "Software Engineering",
            PublishedYear = 2008,
            CopiesAvailable = 6
        });

        Add(new BookInputDto
        {
            Title = "Introduction to Algorithms",
            Author = "Thomas H. Cormen",
            Isbn = "9780262046305",
            Category = "Computer Science",
            PublishedYear = 2022,
            CopiesAvailable = 4
        });

        Add(new BookInputDto
        {
            Title = "Designing Data-Intensive Applications",
            Author = "Martin Kleppmann",
            Isbn = "9781449373320",
            Category = "Databases",
            PublishedYear = 2017,
            CopiesAvailable = 3
        });
    }
}
