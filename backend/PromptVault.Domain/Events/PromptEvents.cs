using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Events;

/// <summary>
/// Base record for all prompt-related domain events.
/// </summary>
public abstract record PromptDomainEvent : DomainEvent
{
    /// <summary>
    /// Gets the ID of the prompt that raised the event.
    /// </summary>
    public PromptId PromptId { get; }

    protected PromptDomainEvent(PromptId promptId)
    {
        PromptId = promptId ?? throw new ArgumentNullException(nameof(promptId));
    }
}

/// <summary>
/// Raised when a new prompt is created.
/// </summary>
public sealed record PromptCreatedEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the title of the created prompt.
    /// </summary>
    public Title Title { get; }

    /// <summary>
    /// Gets the user ID of the creator (authenticated users only).
    /// </summary>
    public string OwnerUserId { get; }

    public PromptCreatedEvent(
        PromptId promptId,
        Title title,
        string ownerUserId)
        : base(promptId)
    {
        if (string.IsNullOrWhiteSpace(ownerUserId))
            throw new ArgumentException("Owner user ID is required", nameof(ownerUserId));

        Title = title ?? throw new ArgumentNullException(nameof(title));
        OwnerUserId = ownerUserId;
    }
}

/// <summary>
/// Raised when a prompt's content is updated.
/// </summary>
public sealed record PromptUpdatedEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the new title (if changed).
    /// </summary>
    public Title? NewTitle { get; }

    /// <summary>
    /// Gets the new prompt text (if changed).
    /// </summary>
    public PromptText? NewPromptText { get; }

    /// <summary>
    /// Gets whether this is a major version change.
    /// </summary>
    public bool IsMajorChange { get; }

    public PromptUpdatedEvent(
        PromptId promptId,
        Title? newTitle,
        PromptText? newPromptText,
        bool isMajorChange)
        : base(promptId)
    {
        NewTitle = newTitle;
        NewPromptText = newPromptText;
        IsMajorChange = isMajorChange;
    }
}

/// <summary>
/// Raised when a prompt receives a star rating.
/// </summary>
public sealed record PromptRatedEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the rating value (1-5).
    /// </summary>
    public Rating RatingValue { get; }

    /// <summary>
    /// Gets the new average rating after this rating.
    /// </summary>
    public decimal NewAverageRating { get; }

    /// <summary>
    /// Gets the new total count of ratings.
    /// </summary>
    public int NewRatingCount { get; }

    public PromptRatedEvent(
        PromptId promptId,
        Rating ratingValue,
        decimal newAverageRating,
        int newRatingCount)
        : base(promptId)
    {
        RatingValue = ratingValue ?? throw new ArgumentNullException(nameof(ratingValue));
        NewAverageRating = newAverageRating;
        NewRatingCount = newRatingCount;
    }
}

/// <summary>
/// Raised when a prompt is viewed by a user.
/// </summary>
public sealed record PromptViewedEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the session ID of the viewer.
    /// </summary>
    public Guid ViewerSessionId { get; }

    /// <summary>
    /// Gets the new view count after this view.
    /// </summary>
    public int NewViewCount { get; }

    public PromptViewedEvent(
        PromptId promptId,
        Guid viewerSessionId,
        int newViewCount)
        : base(promptId)
    {
        ViewerSessionId = viewerSessionId;
        NewViewCount = newViewCount;
    }
}

/// <summary>
/// Raised when a prompt is copied to clipboard.
/// </summary>
public sealed record PromptCopiedEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the new copy count after this copy.
    /// </summary>
    public int NewCopyCount { get; }

    public PromptCopiedEvent(
        PromptId promptId,
        int newCopyCount)
        : base(promptId)
    {
        NewCopyCount = newCopyCount;
    }
}

/// <summary>
/// Raised when a prompt is hidden by a moderator.
/// </summary>
public sealed record PromptHiddenEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the reason for hiding the prompt.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Gets the user ID of the moderator who hid the prompt.
    /// </summary>
    public string ModeratedByUserId { get; }

    /// <summary>
    /// Gets the timestamp when the prompt was hidden.
    /// </summary>
    public DateTime ModeratedAt { get; }

    /// <summary>
    /// Gets the user ID of the prompt owner (for email notifications).
    /// </summary>
    public string? OwnerUserId { get; }

    /// <summary>
    /// Gets the prompt title (for email content).
    /// </summary>
    public string PromptTitle { get; }

    public PromptHiddenEvent(
        PromptId promptId,
        string reason,
        string moderatedByUserId,
        DateTime moderatedAt,
        string? ownerUserId = null,
        string? promptTitle = null)
        : base(promptId)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.", nameof(reason));

        if (string.IsNullOrWhiteSpace(moderatedByUserId))
            throw new ArgumentException("Moderator user ID is required.", nameof(moderatedByUserId));

        Reason = reason;
        ModeratedByUserId = moderatedByUserId;
        ModeratedAt = moderatedAt;
        OwnerUserId = ownerUserId;
        PromptTitle = promptTitle ?? string.Empty;
    }
}

/// <summary>
/// Raised when a hidden prompt is unhidden by a moderator.
/// </summary>
public sealed record PromptUnhiddenEvent : PromptDomainEvent
{
    /// <summary>
    /// Gets the user ID of the moderator who unhid the prompt.
    /// </summary>
    public string ModeratedByUserId { get; }

    public PromptUnhiddenEvent(
        PromptId promptId,
        string moderatedByUserId)
        : base(promptId)
    {
        if (string.IsNullOrWhiteSpace(moderatedByUserId))
            throw new ArgumentException("Moderator user ID is required.", nameof(moderatedByUserId));

        ModeratedByUserId = moderatedByUserId;
    }
}
