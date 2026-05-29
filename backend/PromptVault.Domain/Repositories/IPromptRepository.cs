using PromptVault.Domain.Aggregates.Prompts;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Sort options for prompt queries.
/// </summary>
public enum PromptSortBy
{
    /// <summary>
    /// Sort by relevance (default when search term is provided).
    /// </summary>
    Relevance = 0,

    /// <summary>
    /// Sort by creation date, newest first (default when no search term).
    /// </summary>
    Newest = 1,

    /// <summary>
    /// Sort by creation date, oldest first.
    /// </summary>
    Oldest = 2,

    /// <summary>
    /// Sort by number of ratings, highest count first.
    /// </summary>
    MostRated = 3,

    /// <summary>
    /// Sort by average rating score, highest first.
    /// </summary>
    BestRated = 4,

    /// <summary>
    /// Sort by view count, most viewed first.
    /// </summary>
    MostViewed = 5,

    /// <summary>
    /// Sort by copy count, most copied first.
    /// </summary>
    MostCopied = 6,

    /// <summary>
    /// Sort by comment count, most discussed first.
    /// </summary>
    MostDiscussed = 7
}

/// <summary>
/// Repository interface for Prompt aggregates.
/// Defines operations specific to prompts beyond basic CRUD.
/// </summary>
public interface IPromptRepository : IRepository<Prompt, PromptId>
{
    /// <summary>
    /// Gets all prompts with pagination and sorting.
    /// </summary>
    Task<IReadOnlyList<Prompt>> GetAllAsync(int skip, int take, PromptSortBy sortBy = PromptSortBy.Newest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets prompts owned by a specific authenticated user.
    /// </summary>
    Task<IReadOnlyList<Prompt>> GetByOwnerUserIdAsync(string userId, int skip, int take, PromptSortBy sortBy = PromptSortBy.Newest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of prompts owned by a specific user.
    /// </summary>
    Task<int> GetCountByOwnerUserIdAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches prompts by title, description, or prompt text with sorting.
    /// </summary>
    Task<IReadOnlyList<Prompt>> SearchAsync(string searchTerm, int skip, int take, PromptSortBy sortBy = PromptSortBy.Relevance, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets prompts that match any of the specified tags with sorting.
    /// </summary>
    Task<IReadOnlyList<Prompt>> GetByTagsAsync(IEnumerable<string> tags, int skip, int take, PromptSortBy sortBy = PromptSortBy.Newest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets visible (non-hidden) prompts with pagination and sorting.
    /// </summary>
    Task<IReadOnlyList<Prompt>> GetVisiblePromptsAsync(int skip, int take, PromptSortBy sortBy = PromptSortBy.Newest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of all prompts.
    /// </summary>
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the total count of visible (non-hidden) prompts.
    /// </summary>
    Task<int> GetVisibleCountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a session has already viewed a specific prompt.
    /// </summary>
    /// <param name="promptId">The prompt ID.</param>
    /// <param name="sessionId">The viewer session ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the session has viewed the prompt; otherwise, false.</returns>
    Task<bool> HasViewedAsync(PromptId promptId, Guid sessionId, CancellationToken cancellationToken = default);
}
