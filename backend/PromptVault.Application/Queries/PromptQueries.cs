using PromptVault.Domain.Repositories;

namespace PromptVault.Application.Queries;

/// <summary>
/// Query for searching prompts.
/// </summary>
public sealed class SearchPromptsQuery
{
    /// <summary>
    /// Search term to filter by (searches title, text, and description).
    /// </summary>
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Tags to filter by.
    /// </summary>
    public List<string>? Tags { get; init; }

    /// <summary>
    /// Filter by prompt type (e.g., "Text Completion", "Chat", "Image Generation").
    /// </summary>
    public string? PromptType { get; init; }

    /// <summary>
    /// Filter by target AI models (e.g., "GPT-4", "Claude", "DALL-E").
    /// </summary>
    public List<string>? TargetModels { get; init; }

    /// <summary>
    /// Filter by programming languages (e.g., "Python", "JavaScript").
    /// </summary>
    public List<string>? Languages { get; init; }

    /// <summary>
    /// Filter by use case tags (e.g., "coding", "writing", "analysis").
    /// </summary>
    public List<string>? UseCaseTags { get; init; }

    /// <summary>
    /// Filter by author session ID.
    /// </summary>
    public string? AuthorSessionId { get; init; }

    /// <summary>
    /// Filter by owner user ID.
    /// </summary>
    public string? OwnerUserId { get; init; }

    /// <summary>
    /// Include hidden prompts (admin only).
    /// </summary>
    public bool IncludeHidden { get; init; }

    /// <summary>
    /// Sort order for results.
    /// Default: Relevance when SearchTerm is provided, Newest otherwise.
    /// </summary>
    public PromptSortBy? SortBy { get; init; }

    /// <summary>
    /// Number of records to skip.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Number of records to take.
    /// </summary>
    public int Take { get; init; } = 20;
}

/// <summary>
/// Query for getting a single prompt by ID.
/// </summary>
public sealed class GetPromptByIdQuery
{
    /// <summary>
    /// The ID of the prompt to retrieve.
    /// </summary>
    public required Guid PromptId { get; init; }

    /// <summary>
    /// Include hidden prompts (admin only).
    /// </summary>
    public bool IncludeHidden { get; init; }
}
