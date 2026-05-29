using PromptVault.Domain.Common;

namespace PromptVault.Domain.Entities.Configuration;

/// <summary>
/// Entity representing a configurable prompt type.
/// Used for dynamic metadata configuration of prompt classification.
/// </summary>
public class PromptTypeConfig : Entity<Guid>
{
    /// <summary>
    /// Gets or sets the unique name of the prompt type (e.g., "Coding", "Writing").
    /// Must be unique (case-insensitive).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the icon emoji for this prompt type (e.g., "💻", "✍️").
    /// Nullable to support types without icons.
    /// </summary>
    public string? IconEmoji { get; set; }

    /// <summary>
    /// Gets or sets whether this prompt type is active.
    /// Inactive types are hidden from forms but still displayed on existing prompts.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the sort order for displaying prompt types.
    /// Lower values appear first (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets when this prompt type was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets when this prompt type was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private PromptTypeConfig()
    {
    }

    /// <summary>
    /// Creates a new prompt type configuration.
    /// </summary>
    /// <param name="name">Unique name (case-insensitive)</param>
    /// <param name="displayName">Display name shown to users</param>
    /// <param name="iconEmoji">Optional icon emoji</param>
    /// <param name="sortOrder">Sort order (0-based)</param>
    /// <returns>A new PromptTypeConfig instance</returns>
    public static PromptTypeConfig Create(
        string name,
        string displayName,
        string? iconEmoji = null,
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

        if (iconEmoji != null && iconEmoji.Length > 10)
            throw new ArgumentException("Icon emoji cannot exceed 10 characters.", nameof(iconEmoji));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        return new PromptTypeConfig
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            DisplayName = displayName.Trim(),
            IconEmoji = iconEmoji?.Trim(),
            SortOrder = sortOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Updates the prompt type configuration.
    /// </summary>
    /// <param name="displayName">New display name</param>
    /// <param name="iconEmoji">New icon emoji</param>
    /// <param name="sortOrder">New sort order</param>
    public void Update(string displayName, string? iconEmoji, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (displayName.Length > 100)
            throw new ArgumentException("Display name cannot exceed 100 characters.", nameof(displayName));

        if (iconEmoji != null && iconEmoji.Length > 10)
            throw new ArgumentException("Icon emoji cannot exceed 10 characters.", nameof(iconEmoji));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        DisplayName = displayName.Trim();
        IconEmoji = iconEmoji?.Trim();
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this prompt type (soft delete).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivates this prompt type.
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
