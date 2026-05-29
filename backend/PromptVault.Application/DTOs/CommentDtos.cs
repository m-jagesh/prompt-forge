using PromptVault.Contracts.Comments.Responses;

namespace PromptVault.Application.DTOs;

/// <summary>
/// Full comment details DTO.
/// </summary>
public sealed class CommentDto
{
    public required Guid Id { get; init; }
    public required Guid PromptId { get; init; }
    public required string CommentText { get; init; }

    // Author information (authenticated users only)
    public required string AuthorUserId { get; init; }
    public string? AuthorName { get; init; }
    public string? AuthorEmail { get; init; }

    // Reaction statistics (CS-41235: Use nested object to match contract)
    public required ReactionCounts Reactions { get; init; }
    public int? UserReaction { get; init; } // Nullable: user's reaction type (1-5) or null

    // Moderation
    public required bool IsHidden { get; init; }
    public string? ModerationReason { get; init; }
    public string? ModeratedByUserId { get; init; }
    public DateTime? ModeratedAt { get; init; }

    // Deletion
    public required bool IsDeleted { get; init; }
    public DateTime? DeletedAt { get; init; }

    // FEATURE_026: User mentions (validated usernames only)
    public List<string>? Mentions { get; init; }

    // CS-41247: Author badge
    public required bool IsAuthor { get; init; }

    // Timestamps
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// Comment list item DTO (summary view).
/// </summary>
public sealed class CommentListDto
{
    public required Guid Id { get; init; }
    public required Guid PromptId { get; init; }
    public required string CommentText { get; init; }

    // Author (limited info)
    public string? AuthorName { get; init; }
    public string? AuthorAvatarUrl { get; init; } // FEATURE_026: Avatar URL
    public required bool IsAuthorAuthenticated { get; init; }

    // Reaction statistics (CS-41235: Use nested object to match contract)
    public required ReactionCounts Reactions { get; init; }
    public int? UserReaction { get; init; } // Nullable: user's reaction type (1-5) or null

    // Status flags
    public required bool IsHidden { get; init; }
    public required bool IsDeleted { get; init; }

    // FEATURE_026: User mentions (validated usernames only)
    public List<string>? Mentions { get; init; }

    // CS-41247: Author badge
    public required bool IsAuthor { get; init; }

    // Timestamps
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// Paginated result for comment lists.
/// </summary>
public sealed class CommentListResult
{
    public required List<CommentListDto> Items { get; init; }
    public required int TotalCount { get; init; }
    public required int Skip { get; init; }
    public required int Take { get; init; }
    public bool HasMore => Skip + Items.Count < TotalCount;
}

/// <summary>
/// Threaded comment tree DTO (for nested display).
/// </summary>
public sealed class CommentTreeDto
{
    public required Guid Id { get; init; }
    public required Guid PromptId { get; init; }
    public Guid? ParentCommentId { get; init; }
    public required string CommentText { get; init; }

    // Author
    public string? AuthorName { get; init; }

    // Threading
    public required int Depth { get; init; }
    public required bool CanReply { get; init; }

    // Status
    public required bool IsHidden { get; init; }
    public required bool IsDeleted { get; init; }

    // Timestamp
    public required DateTime CreatedAt { get; init; }

    // Nested replies
    public required List<CommentTreeDto> Replies { get; init; }
}
