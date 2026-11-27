namespace LibraryCatalog.Models;

/// <summary>
/// Represents a book record stored in the campus library catalog.
/// </summary>
public sealed class Book
{
    public int Id { get; init; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int PublishedYear { get; set; }
    public int CopiesAvailable { get; set; }
    public DateTime AddedAtUtc { get; init; }
}
