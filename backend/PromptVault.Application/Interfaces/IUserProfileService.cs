using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing public user profiles.
/// FEATURE_026: Public user profiles.
/// </summary>
public interface IUserProfileService
{
    /// <summary>
    /// Gets a user's public profile by username.
    /// Respects privacy settings.
    /// </summary>
    /// <param name="username">Username to lookup</param>
    /// <param name="viewerUserId">ID of the user viewing the profile (null if anonymous)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Public profile data or null if user not found or profile is private</returns>
    Task<PublicProfileResponse?> GetPublicProfileAsync(
        string username, 
        string? viewerUserId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of users following the specified user.
    /// </summary>
    Task<UserListResponse> GetFollowersAsync(
        string userId,
        string? viewerUserId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of users that the specified user follows.
    /// </summary>
    Task<UserListResponse> GetFollowingAsync(
        string userId,
        string? viewerUserId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the current user's profile information.
    /// </summary>
    Task UpdateProfileAsync(
        string userId,
        string? displayName,
        string? bio,
        bool isPublic,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the user's last active timestamp.
    /// </summary>
    Task UpdateLastActiveAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the user's avatar URL.
    /// FEATURE_026: Avatar upload.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="avatarUrl">New avatar URL (or null to remove avatar)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateAvatarAsync(string userId, string? avatarUrl, CancellationToken cancellationToken = default);
}
