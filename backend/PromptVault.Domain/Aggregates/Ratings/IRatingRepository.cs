using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Ratings;

/// <summary>
/// Repository interface for Rating aggregate
/// </summary>
public interface IRatingRepository : IRepository<Rating, RatingId>
{
    /// <summary>
    /// Get rating by user for a specific prompt
    /// </summary>
    Task<Rating?> GetByPromptAndUserAsync(PromptId promptId, string userId, CancellationToken ct = default);

    /// <summary>
    /// Get all ratings for a prompt
    /// </summary>
    Task<IReadOnlyList<Rating>> GetByPromptIdAsync(PromptId promptId, CancellationToken ct = default);

    /// <summary>
    /// Get rating statistics for a prompt (count and average)
    /// </summary>
    Task<(int Count, decimal Average)> GetStatisticsAsync(PromptId promptId, CancellationToken ct = default);

    /// <summary>
    /// Check if user has already rated a prompt
    /// </summary>
    Task<bool> HasRatedAsync(PromptId promptId, string userId, CancellationToken ct = default);
}
