using PromptVault.Application.Commands;

namespace PromptVault.Application.DTOs;

/// <summary>
/// Full prompt details DTO.
/// </summary>
public sealed class PromptDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string PromptText { get; init; }
    public string? Description { get; init; }

    // Content format (SPEC-029)
    public required string ContentFormat { get; init; }

    // Metadata
    public PromptMetadataDto? Metadata { get; init; }

    // Ownership (authenticated users only)
    public string? OwnerUserId { get; init; }
    public string? OwnerName { get; init; }
    public string? OwnerEmail { get; init; }
    public required bool IsClaimed { get; init; }
    public required bool IsAnonymous { get; init; }

    // Engagement metrics
    public required int ViewCount { get; init; }
    public required int CopyCount { get; init; }
    public decimal? AverageRating { get; init; }
    public required int RatingCount { get; init; }
    public required int CommentCount { get; set; } // Set to allow dynamic calculation after initialization

    // Moderation
    public required bool IsHidden { get; init; }
    public string? ModerationReason { get; init; }
    public string? ModeratedByUserId { get; init; }
    public DateTime? ModeratedAt { get; init; }

    // Timestamps
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// Prompt list item DTO (summary view).
/// </summary>
public sealed class PromptListDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }

    // Content format (SPEC-029)
    public required string ContentFormat { get; init; }

    // Key metrics only
    public required int ViewCount { get; init; }
    public required int CopyCount { get; init; }
    public required int CommentCount { get; set; } // Set to allow dynamic calculation after initialization
    public decimal? AverageRating { get; init; }
    public required int RatingCount { get; init; }

    // Ownership (limited)
    public string? OwnerName { get; init; }
    public required bool IsAnonymous { get; init; }

    // Tags for filtering
    public List<string>? UseCaseTags { get; init; }

    // Timestamps
    public required DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}

/// <summary>
/// Paginated result for prompt lists.
/// </summary>
public sealed class PromptListResult
{
    public required List<PromptListDto> items { get; init; }
    public required int totalCount { get; init; }
    public required int skip { get; init; }
    public required int take { get; init; }
    public bool hasMore => skip + items.Count < totalCount;
}
