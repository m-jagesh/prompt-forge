using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// Enumeration of target types that can be flagged for moderation
/// </summary>
public enum FlagTargetType
{
    Prompt,
    Comment
}

/// <summary>
/// Enumeration of moderation flag reasons
/// </summary>
public enum FlagReason
{
    Spam,
    Offensive,
    Copyright,
    Inappropriate,
    Other
}

/// <summary>
/// Enumeration of flag status
/// </summary>
public enum FlagStatus
{
    Pending,
    UnderReview,
    Reviewed,
    Actioned,
    Dismissed
}

/// <summary>
/// ModerationFlag aggregate root - represents a user report/flag on content.
/// Business rules: One flag per user per content item, requires reason and details.
/// Phase 3: DDD Migration - Converting from anemic Data.Entities.ModerationFlag
/// </summary>
public sealed class ModerationFlag : AggregateRoot<ModerationFlagId>
{
    /// <summary>
    /// Type of content being flagged (Prompt or Comment)
    /// </summary>
    public FlagTargetType TargetType { get; private set; }

    /// <summary>
    /// ID of the content being flagged
    /// </summary>
    public Guid TargetId { get; private set; }

    /// <summary>
    /// ID of the user who reported the content
    /// </summary>
    public string ReportedByUserId { get; private set; }

    /// <summary>
    /// Reason for flagging
    /// </summary>
    public FlagReason Reason { get; private set; }

    /// <summary>
    /// Additional details provided by the reporter
    /// </summary>
    public string? Details { get; private set; }

    /// <summary>
    /// Current status of the flag
    /// </summary>
    public FlagStatus Status { get; private set; }

    /// <summary>
    /// ID of the moderator who reviewed the flag
    /// </summary>
    public string? ReviewedByUserId { get; private set; }

    /// <summary>
    /// When the flag was reviewed
    /// </summary>
    public DateTime? ReviewedAt { get; private set; }

    /// <summary>
    /// Resolution notes from the moderator
    /// </summary>
    public string? ResolutionNotes { get; private set; }

    /// <summary>
    /// Optimistic concurrency version
    /// </summary>
    public int Version { get; private set; }

    /// <summary>
    /// EF Core constructor
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    private ModerationFlag() { }
#pragma warning restore CS8618

    /// <summary>
    /// Private constructor for domain logic
    /// </summary>
    private ModerationFlag(
        ModerationFlagId id,
        FlagTargetType targetType,
        Guid targetId,
        string reportedByUserId,
        FlagReason reason,
        string? details)
    {
        if (string.IsNullOrWhiteSpace(reportedByUserId))
            throw new InvalidOperationException("Reporter user ID cannot be empty");

        if (targetId == Guid.Empty)
            throw new ArgumentException("Target ID cannot be empty", nameof(targetId));

        if (!string.IsNullOrWhiteSpace(details) && details.Length > 2000)
            throw new InvalidOperationException("Flag details cannot exceed 2000 characters");

        Id = id;
        TargetType = targetType;
        TargetId = targetId;
        ReportedByUserId = reportedByUserId;
        Reason = reason;
        Details = details;
        Status = FlagStatus.Pending;
        Version = 0;
        // CreatedAt is automatically set by AuditInterceptor
    }

    /// <summary>
    /// Factory method: Create a new moderation flag
    /// </summary>
    public static ModerationFlag Create(
        FlagTargetType targetType,
        Guid targetId,
        string reportedByUserId,
        FlagReason reason,
        string? details = null)
    {
        var flag = new ModerationFlag(
            ModerationFlagId.Create(Guid.NewGuid()),
            targetType,
            targetId,
            reportedByUserId,
            reason,
            details);

        flag.AddDomainEvent(new FlagCreatedEvent(
            flag.Id,
            flag.TargetType,
            flag.TargetId,
            flag.ReportedByUserId,
            flag.Reason));

        return flag;
    }

    /// <summary>
    /// Mark flag as under review by a moderator
    /// </summary>
    public void MarkUnderReview(string moderatorUserId)
    {
        if (Status != FlagStatus.Pending)
            throw new InvalidOperationException("Only pending flags can be marked as under review");

        Status = FlagStatus.UnderReview;
        ReviewedByUserId = moderatorUserId;
        ReviewedAt = DateTime.UtcNow;
        Version++;
    }

    /// <summary>
    /// Review and action the flag (content was moderated)
    /// </summary>
    public void MarkAsActioned(string moderatorUserId, string? resolutionNotes = null)
    {
        if (Status == FlagStatus.Actioned)
            return; // Already actioned

        if (string.IsNullOrWhiteSpace(moderatorUserId))
            throw new ArgumentException("Moderator user ID is required", nameof(moderatorUserId));

        Status = FlagStatus.Actioned;
        ReviewedByUserId = moderatorUserId;
        ReviewedAt = DateTime.UtcNow;
        ResolutionNotes = resolutionNotes;
        Version++;

        AddDomainEvent(new FlagReviewedEvent(
            Id,
            TargetType,
            TargetId,
            moderatorUserId,
            FlagStatus.Actioned,
            resolutionNotes));
    }

    /// <summary>
    /// Dismiss the flag (no action needed)
    /// </summary>
    public void Dismiss(string moderatorUserId, string? reason = null)
    {
        if (Status == FlagStatus.Dismissed)
            return; // Already dismissed

        if (string.IsNullOrWhiteSpace(moderatorUserId))
            throw new ArgumentException("Moderator user ID is required", nameof(moderatorUserId));

        Status = FlagStatus.Dismissed;
        ReviewedByUserId = moderatorUserId;
        ReviewedAt = DateTime.UtcNow;
        ResolutionNotes = reason;
        Version++;

        AddDomainEvent(new FlagDismissedEvent(
            Id,
            TargetType,
            TargetId,
            moderatorUserId,
            reason));
    }

    /// <summary>
    /// Check if flag is still pending
    /// </summary>
    public bool IsPending => Status == FlagStatus.Pending || Status == FlagStatus.UnderReview;

    /// <summary>
    /// Check if flag has been resolved
    /// </summary>
    public bool IsResolved => Status == FlagStatus.Actioned || Status == FlagStatus.Dismissed;
}
