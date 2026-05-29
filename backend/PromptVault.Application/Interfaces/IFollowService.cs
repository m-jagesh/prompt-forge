namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing user follow relationships.
/// FEATURE_026: Public user profiles - Follow system.
/// </summary>
public interface IFollowService
{
    /// <summary>
    /// Creates a follow relationship from the current user to another user.
    /// Increments follower/following counts atomically.
    /// </summary>
    /// <param name="followerId">User ID of the follower</param>
    /// <param name="followingId">User ID to follow</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="InvalidOperationException">If user tries to follow themselves or already following</exception>
    Task FollowUserAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a follow relationship.
    /// Decrements follower/following counts atomically.
    /// </summary>
    /// <param name="followerId">User ID of the follower</param>
    /// <param name="followingId">User ID to unfollow</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <exception cref="InvalidOperationException">If not currently following</exception>
    Task UnfollowUserAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a user is following another user.
    /// </summary>
    /// <param name="followerId">User ID of the potential follower</param>
    /// <param name="followingId">User ID to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if following, false otherwise</returns>
    Task<bool> IsFollowingAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default);
}
