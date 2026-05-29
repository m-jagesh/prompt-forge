using PromptVault.Domain.Common;

namespace PromptVault.Domain.Entities.Configuration;

/// <summary>
/// Entity representing a configurable AI model.
/// Used for dynamic metadata configuration of AI model options.
/// </summary>
public class AiModelConfig : Entity<Guid>
{
    /// <summary>
    /// Gets or sets the unique name of the AI model (e.g., "GPT-4", "Claude 3").
    /// Must be unique (case-insensitive).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the display name shown to users.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets whether this AI model is active.
    /// Inactive models are hidden from forms but still displayed on existing prompts.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets the sort order for displaying AI models.
    /// Lower values appear first (0-based).
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets when this AI model was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets when this AI model was last updated (UTC).
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private AiModelConfig()
    {
    }

    /// <summary>
    /// Creates a new AI model configuration.
    /// </summary>
    /// <param name="name">Unique name (case-insensitive)</param>
    /// <param name="displayName">Display name shown to users</param>
    /// <param name="sortOrder">Sort order (0-based)</param>
    /// <returns>A new AiModelConfig instance</returns>
    public static AiModelConfig Create(
        string name,
        string displayName,
        int sortOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Name cannot exceed 100 characters.", nameof(name));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (displayName.Length > 150)
            throw new ArgumentException("Display name cannot exceed 150 characters.", nameof(displayName));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        return new AiModelConfig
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
    /// Updates the AI model configuration.
    /// </summary>
    /// <param name="displayName">New display name</param>
    /// <param name="sortOrder">New sort order</param>
    public void Update(string displayName, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        if (displayName.Length > 150)
            throw new ArgumentException("Display name cannot exceed 150 characters.", nameof(displayName));

        if (sortOrder < 0)
            throw new ArgumentException("Sort order cannot be negative.", nameof(sortOrder));

        DisplayName = displayName.Trim();
        SortOrder = sortOrder;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates this AI model (soft delete).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Reactivates this AI model.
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
