using PromptVault.Domain.Common;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Events;

/// <summary>
/// Base record for all comment-related domain events.
/// </summary>
public abstract record CommentDomainEvent : DomainEvent
{
    /// <summary>
    /// Gets the ID of the comment that raised the event.
    /// </summary>
    public CommentId CommentId { get; }

    /// <summary>
    /// Gets the ID of the prompt this comment belongs to.
    /// </summary>
    public PromptId PromptId { get; }

    protected CommentDomainEvent(CommentId commentId, PromptId promptId)
    {
        CommentId = commentId ?? throw new ArgumentNullException(nameof(commentId));
        PromptId = promptId ?? throw new ArgumentNullException(nameof(promptId));
    }
}

/// <summary>
/// Raised when a new comment is created.
/// </summary>
public sealed record CommentCreatedEvent : CommentDomainEvent
{
    /// <summary>
    /// Gets the ID of the parent comment (null for top-level comments).
    /// </summary>
    public CommentId? ParentCommentId { get; }

    /// <summary>
    /// Gets the user ID of the commenter (authenticated users only).
    /// </summary>
    public string AuthorUserId { get; }

    /// <summary>
    /// Gets the user ID of the prompt owner (for email notifications).
    /// </summary>
    public string? PromptOwnerUserId { get; }

    /// <summary>
    /// Gets the comment text (for email preview).
    /// </summary>
    public string CommentText { get; }

    public CommentCreatedEvent(
        CommentId commentId,
        PromptId promptId,
        CommentId? parentCommentId,
        string authorUserId,
        string? promptOwnerUserId = null,
        string? commentText = null)
        : base(commentId, promptId)
    {
        if (string.IsNullOrWhiteSpace(authorUserId))
            throw new ArgumentException("Author user ID is required", nameof(authorUserId));

        ParentCommentId = parentCommentId;
        AuthorUserId = authorUserId;
        PromptOwnerUserId = promptOwnerUserId;
        CommentText = commentText ?? string.Empty;
    }
}

/// <summary>
/// Raised when a comment is edited.
/// </summary>
public sealed record CommentEditedEvent : CommentDomainEvent
{
    public CommentEditedEvent(CommentId commentId, PromptId promptId)
        : base(commentId, promptId)
    {
    }
}

/// <summary>
/// Raised when a comment is deleted.
/// </summary>
public sealed record CommentDeletedEvent : CommentDomainEvent
{
    public CommentDeletedEvent(CommentId commentId, PromptId promptId)
        : base(commentId, promptId)
    {
    }
}

/// <summary>
/// Raised when a comment is hidden by moderation.
/// </summary>
public sealed record CommentHiddenEvent : CommentDomainEvent
{
    /// <summary>
    /// Gets the user ID of the moderator.
    /// </summary>
    public string ModeratorUserId { get; }

    /// <summary>
    /// Gets the reason for hiding.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Gets the user ID of the comment author (for email notifications).
    /// </summary>
    public string? AuthorUserId { get; }

    /// <summary>
    /// Gets the comment text (for email content).
    /// </summary>
    public string CommentText { get; }

    public CommentHiddenEvent(
        CommentId commentId,
        PromptId promptId,
        string moderatorUserId,
        string reason,
        string? authorUserId = null,
        string? commentText = null)
        : base(commentId, promptId)
    {
        ModeratorUserId = moderatorUserId ?? throw new ArgumentNullException(nameof(moderatorUserId));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        AuthorUserId = authorUserId;
        CommentText = commentText ?? string.Empty;
    }
}

/// <summary>
/// Raised when a comment is unhidden by moderation.
/// </summary>
public sealed record CommentUnhiddenEvent : CommentDomainEvent
{
    /// <summary>
    /// Gets the user ID of the moderator.
    /// </summary>
    public string ModeratorUserId { get; }

    public CommentUnhiddenEvent(
        CommentId commentId,
        PromptId promptId,
        string moderatorUserId)
        : base(commentId, promptId)
    {
        ModeratorUserId = moderatorUserId ?? throw new ArgumentNullException(nameof(moderatorUserId));
    }
}
