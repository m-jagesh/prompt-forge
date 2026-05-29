using PromptVault.Contracts.Ratings.Requests;
using PromptVault.Contracts.Ratings.Responses;
using PromptVault.Domain.Aggregates.Ratings;

namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service interface for rating operations
/// </summary>
public interface IRatingService
{
    /// <summary>
    /// Submit or update a rating for a prompt
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="sessionId">User session identifier</param>
    /// <param name="ratingValue">Star rating (1-5)</param>
    /// <returns>Rating response with updated prompt statistics</returns>
    /// <exception cref="InvalidOperationException">Thrown when prompt not found or concurrent update conflict</exception>
    Task<RatingResponse> SubmitRatingAsync(Guid promptId, Guid sessionId, int ratingValue);

    /// <summary>
    /// Get a user's rating for a specific prompt
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="sessionId">User session identifier</param>
    /// <returns>Rating aggregate if found, null otherwise</returns>
    Task<Rating?> GetRatingAsync(Guid promptId, Guid sessionId);
}
