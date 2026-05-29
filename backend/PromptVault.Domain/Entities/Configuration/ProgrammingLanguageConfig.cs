using PromptVault.Domain.Common;

namespace PromptVault.Domain.Entities.Configuration;

/// <summary>
/// Entity representing a configurable programming language.
/// Used for dynamic metadata configuration of programming language options.
/// </summary>
public class ProgrammingLanguageConfig : Entity<Guid>
{
    /// <summary>
    /// Gets or sets the unique name of the programming language (e.g., "Python", "JavaScript").
    /// Must be unique (case-insensitive).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether this programming language is active.
    /// Inactive languages are hidden from forms but still displayed on existing prompts.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the sort order for displaying programming languages.
    /// Lower values appear first (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets when this programming language was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets when this programming language was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private ProgrammingLanguageConfig()
    {
    }

    /// <summary>
    /// Creates a new programming language configuration.
    /// </summary>
    /// <param name="name">Unique name (case-insensitive)</param>
    /// <param name="displayName">Display name shown to users</param>
    /// <param name="sortOrder">Sort order (0-based)</param>
    /// <returns>A new ProgrammingLanguageConfig instance</returns>
    public static ProgrammingLanguageConfig Create(
        string name,
        string displayName,
        int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (name.Length > 50)
            throw new ArgumentException("Name cannot exceed 50 characters.", nameof(name));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (displayName.Length > 100)
            throw new ArgumentException("Display name cannot exceed 100 characters.", nameof(displayName));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        return new ProgrammingLanguageConfig
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            DisplayName = displayName.Trim(),
            SortOrder = sortOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates the programming language configuration.
    /// </summary>
    /// <param name="displayName">New display name</param>
    /// <param name="sortOrder">New sort order</param>
    public void Update(string displayName, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (displayName.Length > 100)
            throw new ArgumentException("Display name cannot exceed 100 characters.", nameof(displayName));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        DisplayName = displayName.Trim();
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this programming language (soft delete).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivates this programming language.
    /// </summary>
    public void Reactivate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates the sort order.
    /// </summary>
    /// <param name="newSortOrder">New sort order</param>
    public void UpdateSortOrder(int newSortOrder)
    {
        if (newSortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(newSortOrder));

        SortOrder = newSortOrder;
        UpdatedAt = DateTime.UtcNow;
    }
}
