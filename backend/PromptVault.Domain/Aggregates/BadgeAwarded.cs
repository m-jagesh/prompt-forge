using PromptVault.Domain.Common;

namespace PromptVault.Domain.Aggregates;

/// <summary>
/// Represents a badge that has been awarded to a user.
/// FEATURE_026: Gamification - badge awards tracking.
/// Junction entity between User and Badge with award timestamp.
/// </summary>
public sealed class BadgeAwarded : AggregateRoot<BadgeAwardedId>
{
    public string UserId { get; private set; } = string.Empty;
    public BadgeId BadgeId { get; private set; } = new BadgeId(Guid.Empty);
    public DateTime AwardedAt { get; private set; }

    // Private constructor for EF Core
    private BadgeAwarded() { }

    private BadgeAwarded(
        BadgeAwardedId id,
        string userId,
        BadgeId badgeId)
    {
        Id = id;
        UserId = userId;
        BadgeId = badgeId;
        AwardedAt = DateTime.UtcNow;

        Validate();
    }

    /// <summary>
    /// Awards a badge to a user.
    /// </summary>
    /// <param name="userId">The user receiving the badge</param>
    /// <param name="badgeId">The badge being awarded</param>
    /// <returns>New BadgeAwarded instance</returns>
    public static BadgeAwarded Award(string userId, BadgeId badgeId)
    {
        var id = new BadgeAwardedId(Guid.NewGuid());
        return new BadgeAwarded(id, userId, badgeId);
    }

    private void Validate()
    {
        if (string.IsNullOrWhiteSpace(UserId))
            throw new ArgumentException("UserId cannot be empty", nameof(UserId));

        if (BadgeId == null || BadgeId.Value == Guid.Empty)
            throw new ArgumentException("BadgeId cannot be empty", nameof(BadgeId));
    }
}

/// <summary>
/// Strongly-typed ID for BadgeAwarded aggregate.
/// </summary>
public record BadgeAwardedId(Guid Value);
