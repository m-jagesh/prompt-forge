using PromptVault.Application.DTOs;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for generating digest emails with aggregated user activity.
/// </summary>
public interface IDigestService
{
    /// <summary>
    /// Generates a weekly digest for a specific user.
    /// </summary>
    /// <param name="userId">The user ID to generate the digest for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The weekly digest model, or null if the user has no relevant activity.</returns>
    Task<WeeklyDigestModel?> GenerateWeeklyDigestAsync(
        string userId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates and queues weekly digests for all users who have opted in.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of digests queued.</returns>
    Task<int> GenerateAndQueueAllWeeklyDigestsAsync(
        CancellationToken cancellationToken = default);
}
