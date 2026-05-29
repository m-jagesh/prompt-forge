using PromptVault.Domain.Common;
using PromptVault.Domain.Events;
using PromptVault.Domain.Exceptions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Comments;

/// <summary>
/// Represents a comment aggregate root with rich domain behavior.
/// Encapsulates all business rules related to comment creation, modification, voting, and moderation.
/// </summary>
public sealed class Comment : AggregateRoot<CommentId>
{
    private const int MaxCommentLength = 5000;

    private PromptId _promptId;
    private string _commentText;
    private string _authorUserId;
    private string? _authorName;
    private string? _authorEmail;
    private bool _isHidden;
    private bool _isDeleted;
    private DateTime? _deletedAt;
    private string? _moderationReason;
    private string? _moderatedByUserId;
    private DateTime? _moderatedAt;

    // Reaction counts (denormalized for performance)
    private int _likeCount;
    private int _helpfulCount;
    private int _insightfulCount;
    private int _funnyCount;
    private int _celebrateCount;

    // FEATURE_026: User mentions
    private List<UserMention> _mentions = new();

    /// <summary>
    /// Gets the ID of the prompt this comment belongs to.
    /// </summary>
    public PromptId PromptId => _promptId;

    /// <summary>
    /// Gets the comment text content.
    /// </summary>
    public string CommentText => _commentText;

    /// <summary>
    /// Gets the author's user ID (authenticated users only).
    /// </summary>
    public string AuthorUserId => _authorUserId;

    /// <summary>
    /// Gets the author's display name.
    /// </summary>
    public string? AuthorName => _authorName;

    /// <summary>
    /// Gets the author's email (optional).
    /// </summary>
    public string? AuthorEmail => _authorEmail;

    /// <summary>
    /// Gets whether this comment is hidden by moderation.
    /// </summary>
    public bool IsHidden => _isHidden;

    /// <summary>
    /// Gets whether this comment is deleted.
    /// </summary>
    public bool IsDeleted => _isDeleted;

    /// <summary>
    /// Gets when this comment was deleted (if deleted).
    /// </summary>
    public DateTime? DeletedAt => _deletedAt;

    /// <summary>
    /// Gets the moderation reason (if hidden).
    /// </summary>
    public string? ModerationReason => _moderationReason;

    /// <summary>
    /// Gets the user ID of the moderator who hid this comment.
    /// </summary>
    public string? ModeratedByUserId => _moderatedByUserId;

    /// <summary>
    /// Gets when this comment was moderated (if hidden).
    /// </summary>
    public DateTime? ModeratedAt => _moderatedAt;

    /// <summary>
    /// Gets the count of 'Like' reactions.
    /// </summary>
    public int LikeCount => _likeCount;

    /// <summary>
    /// Gets the count of 'Helpful' reactions.
    /// </summary>
    public int HelpfulCount => _helpfulCount;

    /// <summary>
    /// Gets the count of 'Insightful' reactions.
    /// </summary>
    public int InsightfulCount => _insightfulCount;

    /// <summary>
    /// Gets the count of 'Funny' reactions.
    /// </summary>
    public int FunnyCount => _funnyCount;

    /// <summary>
    /// Gets the count of 'Celebrate' reactions.
    /// </summary>
    public int CelebrateCount => _celebrateCount;

    /// <summary>
    /// Gets the total count of all reactions.
    /// </summary>
    public int TotalReactionCount => _likeCount + _helpfulCount + _insightfulCount + _funnyCount + _celebrateCount;

    /// <summary>
    /// Gets the list of user mentions in this comment.
    /// FEATURE_026: User mentions.
    /// </summary>
    public IReadOnlyList<UserMention> Mentions => _mentions.AsReadOnly();

    // Private constructor for EF Core
    private Comment() : base(CommentId.NewId())
    {
        _promptId = null!;
        _commentText = string.Empty;
        _authorUserId = string.Empty;
    }

    private Comment(
        CommentId id,
        PromptId promptId,
        string commentText,
        string authorUserId,
        string? authorName,
        string? authorEmail)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(authorUserId))
            throw new ArgumentException("User ID is required for comments", nameof(authorUserId));

        _promptId = promptId;
        _commentText = commentText;
        _authorUserId = authorUserId;
        _authorName = authorName;
        _authorEmail = authorEmail;
        _isHidden = false;
        _isDeleted = false;
    }

    /// <summary>
    /// Creates a new comment.
    /// </summary>
    /// <param name="promptId">The prompt this comment belongs to</param>
    /// <param name="commentText">The comment text</param>
    /// <param name="authorUserId">The author's user ID (authenticated users only)</param>
    /// <param name="authorName">The author's display name</param>
    /// <param name="authorEmail">The author's email (optional)</param>
    /// <param name="promptOwnerUserId">The prompt owner's user ID (for email notifications)</param>
    /// <returns>A new Comment instance</returns>
    /// <exception cref="DomainException">If validation fails</exception>
    public static Comment Create(
        PromptId promptId,
        string commentText,
        string authorUserId,
        string? authorName,
        string? authorEmail,
        string? promptOwnerUserId = null)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(commentText))
            throw new InvalidOperationException("Comment text cannot be empty");

        if (commentText.Length > MaxCommentLength)
            throw new InvalidOperationException($"Comment text cannot exceed {MaxCommentLength} characters");

        var comment = new Comment(
            CommentId.NewId(),
            promptId,
            commentText.Trim(),
            authorUserId,
            authorName,
            authorEmail);

        comment.AddDomainEvent(new CommentCreatedEvent(
            comment.Id,
            promptId,
            null, // No parent comment in flat structure
            authorUserId,
            promptOwnerUserId,
            commentText.Trim()));

        return comment;
    }

    /// <summary>
    /// Edits the comment text.
    /// </summary>
    /// <param name="newCommentText">The new comment text</param>
    /// <param name="editorUserId">The user ID performing the edit (must be owner or admin)</param>
    /// <exception cref="DomainException">If validation fails or user not authorized</exception>
    public void Edit(string newCommentText, string? editorUserId)
    {
        if (_isDeleted)
            throw new InvalidOperationException("Cannot edit a deleted comment");

        if (_isHidden)
            throw new InvalidOperationException("Cannot edit a hidden comment");

        if (string.IsNullOrWhiteSpace(newCommentText))
            throw new InvalidOperationException("Comment text cannot be empty");

        if (newCommentText.Length > MaxCommentLength)
            throw new InvalidOperationException($"Comment text cannot exceed {MaxCommentLength} characters");

        // Authorization: only the author can edit (or admin)
        if (_authorUserId != null && editorUserId != _authorUserId)
        {
            // Note: Admin check should be done at application layer
            throw new InvalidOperationException("Only the comment author can edit this comment");
        }

        _commentText = newCommentText.Trim();
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new CommentEditedEvent(Id, _promptId));
    }

    /// <summary>
    /// Soft-deletes the comment.
    /// </summary>
    /// <param name="deleterUserId">The user ID performing the deletion (must be owner or admin)</param>
    /// <exception cref="DomainException">If user not authorized</exception>
    public void Delete(string? deleterUserId)
    {
        if (_isDeleted)
            throw new InvalidOperationException("Comment is already deleted");

        // Authorization: only the author can delete (or admin)
        if (_authorUserId != null && deleterUserId != _authorUserId)
        {
            // Note: Admin check should be done at application layer
            throw new InvalidOperationException("Only the comment author can delete this comment");
        }

        _isDeleted = true;
        _deletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // Replace comment text with deletion notice
        _commentText = "[deleted]";

        AddDomainEvent(new CommentDeletedEvent(Id, _promptId));
    }

    /// <summary>
    /// Hides the comment (moderation action).
    /// </summary>
    /// <param name="reason">The reason for hiding</param>
    /// <param name="moderatorUserId">The moderator's user ID</param>
    public void Hide(string reason, string moderatorUserId)
    {
        if (_isHidden)
            throw new InvalidOperationException("Comment is already hidden");

        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("Moderation reason is required");

        _isHidden = true;
        _moderationReason = reason;
        _moderatedByUserId = moderatorUserId;
        _moderatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new CommentHiddenEvent(Id, _promptId, moderatorUserId, reason));
    }

    /// <summary>
    /// Unhides the comment (moderation action).
    /// </summary>
    /// <param name="moderatorUserId">The moderator's user ID</param>
    public void Unhide(string moderatorUserId)
    {
        if (!_isHidden)
            throw new InvalidOperationException("Comment is not hidden");

        _isHidden = false;
        _moderationReason = null;
        _moderatedByUserId = null;
        _moderatedAt = null;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new CommentUnhiddenEvent(Id, _promptId, moderatorUserId));
    }

    /// <summary>
    /// Sets the user mentions detected in this comment.
    /// FEATURE_026: User mentions.
    /// </summary>
    public void SetMentions(List<UserMention> mentions)
    {
        _mentions = mentions ?? new List<UserMention>();
        UpdatedAt = DateTime.UtcNow;

        // FEATURE_026: Emit UserMentionedEvent for each unique user mentioned
        if (_mentions.Any() && !string.IsNullOrEmpty(_authorUserId))
        {
            var uniqueUserIds = _mentions.Select(m => m.UserId).Distinct();
            foreach (var mentionedUserId in uniqueUserIds)
            {
                // Don't notify if user mentions themselves
                if (mentionedUserId != _authorUserId)
                {
                    AddDomainEvent(new UserMentionedEvent(
                        mentionedUserId,
                        Id.Value,
                        _promptId.Value,
                        _authorUserId,
                        _authorName ?? "Someone",
                        DateTime.UtcNow
                    ));
                }
            }
        }
    }

    /// <summary>
    /// Increments the reaction count for the specified reaction type.
    /// Note: UpdatedAt is NOT modified for counter-only changes (handled by AuditInterceptor exclusion list).
    /// </summary>
    public void AddReaction(ReactionType reactionType)
    {
        switch (reactionType)
        {
            case ReactionType.Like:
                _likeCount++;
                break;
            case ReactionType.Helpful:
                _helpfulCount++;
                break;
            case ReactionType.Insightful:
                _insightfulCount++;
                break;
            case ReactionType.Funny:
                _funnyCount++;
                break;
            case ReactionType.Celebrate:
                _celebrateCount++;
                break;
        }
    }

    /// <summary>
    /// Decrements the reaction count for the specified reaction type.
    /// Note: UpdatedAt is NOT modified for counter-only changes (handled by AuditInterceptor exclusion list).
    /// </summary>
    public void RemoveReaction(ReactionType reactionType)
    {
        switch (reactionType)
        {
            case ReactionType.Like:
                _likeCount = Math.Max(0, _likeCount - 1);
                break;
            case ReactionType.Helpful:
                _helpfulCount = Math.Max(0, _helpfulCount - 1);
                break;
            case ReactionType.Insightful:
                _insightfulCount = Math.Max(0, _insightfulCount - 1);
                break;
            case ReactionType.Funny:
                _funnyCount = Math.Max(0, _funnyCount - 1);
                break;
            case ReactionType.Celebrate:
                _celebrateCount = Math.Max(0, _celebrateCount - 1);
                break;
        }
    }
}
