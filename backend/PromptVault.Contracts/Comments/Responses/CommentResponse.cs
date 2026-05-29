namespace PromptVault.Contracts.Comments.Responses;

/// <summary>
/// Response DTO for comment with threaded replies
/// </summary>
public class CommentResponse
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Parent prompt ID
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// Commenter's display name
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Commenter's email address
    /// </summary>
    public string AuthorEmail { get; set; } = string.Empty;

    /// <summary>
    /// Commenter's avatar URL
    /// FEATURE_026: Avatar display in comments
    /// </summary>
    public string? AuthorAvatarUrl { get; set; }

    /// <summary>
    /// Comment content
    /// </summary>
    public string CommentText { get; set; } = string.Empty;

    /// <summary>
    /// Upvote count
    /// </summary>
    public int Upvotes { get; set; }

    /// <summary>
    /// Downvote count
    /// </summary>
    public int Downvotes { get; set; }

    /// <summary>
    /// Current user's vote on this comment (null, "upvote", or "downvote")
    /// </summary>
    public string? UserVote { get; set; }

    /// <summary>
    /// Reaction counts by type
    /// </summary>
    public ReactionCounts Reactions { get; set; } = new ReactionCounts();

    /// <summary>
    /// Current user's reaction on this comment (null or reaction type: 1-5)
    /// </summary>
    public int? UserReaction { get; set; }

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Soft delete timestamp (null if not deleted)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Moderation flag - whether comment is hidden from public view
    /// </summary>
    public bool IsHidden { get; set; }

    /// <summary>
    /// Reason for moderation (if hidden)
    /// </summary>
    public string? ModerationReason { get; set; }

    /// <summary>
    /// ID of moderator who hid the comment
    /// </summary>
    public Guid? ModeratedByUserId { get; set; }

    /// <summary>
    /// Timestamp when comment was moderated
    /// </summary>
    public DateTime? ModeratedAt { get; set; }

    /// <summary>
    /// Nested child comments (replies)
    /// </summary>
    public List<CommentResponse> Replies { get; set; } = new List<CommentResponse>();
}
