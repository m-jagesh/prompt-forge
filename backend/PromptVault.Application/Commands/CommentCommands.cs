namespace PromptVault.Application.Commands;

/// <summary>
/// Command for creating a new comment.
/// </summary>
public sealed class CreateCommentCommand
{
    /// <summary>
    /// The ID of the prompt this comment belongs to.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// The comment text content (max 5000 characters).
    /// </summary>
    public required string CommentText { get; init; }

    /// <summary>
    /// Session ID of the commenter (for anonymous users).
    /// </summary>
    public required Guid AuthorSessionId { get; init; }

    /// <summary>
    /// User ID of the commenter (for authenticated users).
    /// </summary>
    public string? AuthorUserId { get; init; }

    /// <summary>
    /// Display name of the commenter.
    /// </summary>
    public string? AuthorName { get; init; }

    /// <summary>
    /// Email of the commenter (optional).
    /// </summary>
    public string? AuthorEmail { get; init; }
}

/// <summary>
/// Command for editing an existing comment.
/// </summary>
public sealed class EditCommentCommand
{
    /// <summary>
    /// The ID of the comment to edit.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// The new comment text.
    /// </summary>
    public required string CommentText { get; init; }

    /// <summary>
    /// User ID performing the edit (must be author or admin).
    /// </summary>
    public string? EditorUserId { get; init; }
}

/// <summary>
/// Command for deleting a comment.
/// </summary>
public sealed class DeleteCommentCommand
{
    /// <summary>
    /// The ID of the comment to delete.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// User ID performing the deletion (must be author or admin).
    /// </summary>
    public string? DeleterUserId { get; init; }
}

/// <summary>
/// Command for upvoting a comment.
/// </summary>
public sealed class UpvoteCommentCommand
{
    /// <summary>
    /// The ID of the comment to upvote.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required Guid VoterSessionId { get; init; }

    /// <summary>
    /// User ID of the voter (if authenticated).
    /// </summary>
    public string? VoterUserId { get; init; }
}

/// <summary>
/// Command for downvoting a comment.
/// </summary>
public sealed class DownvoteCommentCommand
{
    /// <summary>
    /// The ID of the comment to downvote.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required Guid VoterSessionId { get; init; }

    /// <summary>
    /// User ID of the voter (if authenticated).
    /// </summary>
    public string? VoterUserId { get; init; }
}

/// <summary>
/// Command for removing a vote from a comment.
/// </summary>
public sealed class RemoveCommentVoteCommand
{
    /// <summary>
    /// The ID of the comment to remove vote from.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// Session ID of the voter.
    /// </summary>
    public required Guid VoterSessionId { get; init; }
}

/// <summary>
/// Command for hiding a comment (moderation action).
/// </summary>
public sealed class HideCommentCommand
{
    /// <summary>
    /// The ID of the comment to hide.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// Reason for hiding the comment.
    /// </summary>
    public required string Reason { get; init; }

    /// <summary>
    /// User ID of the moderator.
    /// </summary>
    public required string ModeratorUserId { get; init; }
}

/// <summary>
/// Command for unhiding a comment (moderation action).
/// </summary>
public sealed class UnhideCommentCommand
{
    /// <summary>
    /// The ID of the comment to unhide.
    /// </summary>
    public required Guid CommentId { get; init; }

    /// <summary>
    /// User ID of the moderator.
    /// </summary>
    public required string ModeratorUserId { get; init; }
}
