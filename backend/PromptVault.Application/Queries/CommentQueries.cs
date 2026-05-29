namespace PromptVault.Application.Queries;

/// <summary>
/// Query for getting comments by prompt ID.
/// </summary>
public sealed class GetCommentsByPromptQuery
{
    /// <summary>
    /// The ID of the prompt to get comments for.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Include hidden comments (admin/moderator only).
    /// </summary>
    public bool IncludeHidden { get; init; }

    /// <summary>
    /// Include deleted comments (admin/moderator only).
    /// </summary>
    public bool IncludeDeleted { get; init; }

    /// <summary>
    /// Sort order: "newest", "oldest", "score" (default: "newest").
    /// </summary>
    public string SortBy { get; init; } = "newest";

    /// <summary>
    /// Number of records to skip.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Number of records to take.
    /// </summary>
    public int Take { get; init; } = 50;

    /// <summary>
    /// Session ID of the current user (for fetching user-specific data like reactions).
    /// </summary>
    public Guid? SessionId { get; init; }

    /// <summary>
    /// User ID of the current user (for fetching user-specific data like reactions).
    /// </summary>
    public string? UserId { get; init; }
}

/// <summary>
/// Query for getting a single comment by ID.
/// </summary>
public sealed class GetCommentByIdQuery
{
    /// <summary>
    /// The ID of the comment to retrieve.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// Include hidden comments (admin/moderator only).
    /// </summary>
    public bool IncludeHidden { get; init; }

    /// <summary>
    /// Include deleted comments (admin/moderator only).
    /// </summary>
    public bool IncludeDeleted { get; init; }

    /// <summary>
    /// Session ID of the current user (for fetching user-specific data like reactions).
    /// </summary>
    public Guid? SessionId { get; init; }

    /// <summary>
    /// User ID of the current user (for fetching user-specific data like reactions).
    /// </summary>
    public string? UserId { get; init; }
}

// GetCommentRepliesQuery removed - nested comments feature discontinued

