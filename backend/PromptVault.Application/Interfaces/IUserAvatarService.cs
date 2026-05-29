namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for fetching user avatar URLs
/// FEATURE_026: Avatar display in API responses
/// </summary>
public interface IUserAvatarService
{
    /// <summary>
    /// Get avatar URL for a single user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Avatar URL or null if not set</returns>
    Task<string?> GetAvatarUrlAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get avatar URLs for multiple users (batch operation)
    /// </summary>
    /// <param name="userIds">List of user IDs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dictionary mapping user ID to avatar URL</returns>
    Task<Dictionary<string, string?>> GetAvatarUrlsAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default);
}
