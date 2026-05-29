using PromptVault.Domain.Common;

namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Badge entity representing an achievement that can be awarded to users.
/// FEATURE_026: Gamification - badges and achievements system.
/// </summary>
public sealed class Badge : AggregateRoot<BadgeId>
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string IconName { get; private set; } = string.Empty;
    public string Criteria { get; private set; } = string.Empty;
    public BadgeCategory Category { get; private set; }
    public int Points { get; private set; }
    public bool IsActive { get; private set; }
    public int DisplayOrder { get; private set; }
    public new DateTime CreatedAt { get; private set; }

    // Private constructor for EF Core
    private Badge() { }

    private Badge(
        BadgeId id,
        string name,
        string description,
        string iconName,
        string criteria,
        BadgeCategory category,
        int points,
        int displayOrder)
    {
        Id = id;
        Name = name;
        Description = description;
        IconName = iconName;
        Criteria = criteria;
        Category = category;
        Points = points;
        IsActive = true;
        DisplayOrder = displayOrder;
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    /// <summary>
    /// Creates a new badge definition.
    /// </summary>
    public static Badge Create(
        string name,
        string description,
        string iconName,
        string criteria,
        BadgeCategory category,
        int points,
        int displayOrder = 0)
    {
        var id = new BadgeId(Guid.NewGuid());
        return new Badge(id, name, description, iconName, criteria, category, points, displayOrder);
    }

    /// <summary>
    /// Updates badge information.
    /// </summary>
    public void Update(
        string name,
        string description,
        string iconName,
        string criteria,
        BadgeCategory category,
        int points,
        int displayOrder)
    {
        Name = name;
        Description = description;
        IconName = iconName;
        Criteria = criteria;
        Category = category;
        Points = points;
        DisplayOrder = displayOrder;

        Validate();
    }

    /// <summary>
    /// Activates the badge (makes it available for awarding).
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Deactivates the badge (prevents new awards, but existing awards remain).
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("Badge name cannot be empty", nameof(Name));

        if (Name.Length > 100)
            throw new ArgumentException("Badge name cannot exceed 100 characters", nameof(Name));

        if (string.IsNullOrWhiteSpace(Description))
            throw new ArgumentException("Badge description cannot be empty", nameof(Description));

        if (Description.Length > 500)
            throw new ArgumentException("Badge description cannot exceed 500 characters", nameof(Description));

        if (string.IsNullOrWhiteSpace(IconName))
            throw new ArgumentException("Badge icon name cannot be empty", nameof(IconName));

        if (string.IsNullOrWhiteSpace(Criteria))
            throw new ArgumentException("Badge criteria cannot be empty", nameof(Criteria));

        if (Points < 0)
            throw new ArgumentException("Badge points cannot be negative", nameof(Points));
    }
}

/// <summary>
/// Badge category for organizing badges.
/// </summary>
public enum BadgeCategory
{
    Engagement = 1,   // First prompt, 10 comments, etc.
    Quality = 2,      // 100 upvotes, 50 helpful reactions
    Milestone = 3,    // 1 year member, 100 prompts
    Social = 4        // 50 followers, mentor status
}

/// <summary>
/// Strongly-typed ID for Badge aggregate.
/// </summary>
public record BadgeId(Guid Value);
