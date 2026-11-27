using System.ComponentModel.DataAnnotations;

namespace LibraryCatalog.Models;

/// <summary>
/// Request payload used to add or update a book in the catalog.
/// </summary>
public sealed class BookInputDto : IValidatableObject
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Author { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(?:\d{9}[\dXx]|\d{13})$", ErrorMessage = "ISBN must be 10 or 13 digits (without hyphens).")]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Category { get; set; } = string.Empty;

    [Range(1450, 2100)]
    public int PublishedYear { get; set; }

    [Range(0, 5000)]
    public int CopiesAvailable { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var maxAllowedYear = DateTime.UtcNow.Year + 1;
        if (PublishedYear > maxAllowedYear)
        {
            yield return new ValidationResult(
                $"PublishedYear cannot exceed {maxAllowedYear}.",
                new[] { nameof(PublishedYear) });
        }
    }
}
