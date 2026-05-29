using PromptVault.Domain.Entities;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing Auth0 OIDC user provisioning and authentication
/// AUTH_MIGRATION Phase 2: Extended with additional user management methods
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Gets a user by their Auth0 subject ID
    /// </summary>
    Task<User?> GetByAuth0SubjectIdAsync(string auth0SubjectId);

    /// <summary>
    /// Gets a user by their internal ID
    /// </summary>
    Task<User?> GetByIdAsync(string userId);

    /// <summary>
    /// Creates or updates a user from Auth0 claims (auto-provisioning)
    /// </summary>
    Task<User> UpsertFromAuth0ClaimsAsync(string auth0SubjectId, string email, string displayName);

    /// <summary>
    /// Updates user's last login timestamp
    /// </summary>
    Task UpdateLastLoginAsync(string userId);

    /// <summary>
    /// Gets user roles
    /// </summary>
    Task<IList<string>> GetUserRolesAsync(string userId);

    /// <summary>
    /// Adds role to user
    /// </summary>
    Task AddRoleAsync(string userId, string role);

    // AUTH_MIGRATION Phase 2: Additional methods for admin services

    /// <summary>
    /// Removes a role from user
    /// </summary>
    Task<bool> RemoveRoleAsync(string userId, string role);

    /// <summary>
    /// Gets all users (queryable for filtering)
    /// </summary>
    IQueryable<User> GetAllUsersQueryable();

    /// <summary>
    /// Gets all users with a specific role
    /// </summary>
    Task<IList<User>> GetUsersInRoleAsync(string role);

    /// <summary>
    /// Gets total user count
    /// </summary>
    Task<int> GetUserCountAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets users by role count
    /// </summary>
    Task<int> GetUsersCountByRoleAsync(string role, CancellationToken ct = default);

    /// <summary>
    /// Updates a user entity
    /// </summary>
    Task UpdateAsync(User user, CancellationToken ct = default);

    /// <summary>
    /// Gets avatar URL for a user
    /// </summary>
    Task<string?> GetAvatarUrlAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Gets avatar URLs for multiple users (batch)
    /// </summary>
    Task<Dictionary<string, string?>> GetAvatarUrlsAsync(IEnumerable<string> userIds, CancellationToken ct = default);
}
