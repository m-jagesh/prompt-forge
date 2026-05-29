using PromptVault.Domain.Entities;

namespace PromptVault.Domain.Repositories;

/// <summary>
/// Repository interface for managing user notification preferences.
/// </summary>
public interface INotificationPreferencesRepository
{
    /// <summary>
    /// Gets notification preferences for a specific user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user's notification preferences, or null if not found.</returns>
    Task<NotificationPreferences?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets notification preferences for a specific user with no tracking (read-only).
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user's notification preferences, or null if not found.</returns>
    Task<NotificationPreferences?> GetByUserIdAsNoTrackingAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds new notification preferences for a user.
    /// </summary>
    /// <param name="preferences">The preferences to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task AddAsync(NotificationPreferences preferences, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates existing notification preferences.
    /// Handles optimistic concurrency control via Version field.
    /// </summary>
    /// <param name="preferences">The preferences to update.</param>
    /// <remarks>Throws exception when the version has changed (concurrent update detected).</remarks>
    void Update(NotificationPreferences preferences);

    /// <summary>
    /// Checks if notification preferences exist for a user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if preferences exist, false otherwise.</returns>
    Task<bool> ExistsAsync(string userId, CancellationToken cancellationToken = default);
}
