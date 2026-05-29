using PromptVault.Domain.Entities;

namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service for managing user notification preferences.
/// </summary>
public interface INotificationPreferencesService
{
    /// <summary>
    /// Gets the notification preferences for a user.
    /// Creates default preferences if none exist.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The user's notification preferences.</returns>
    Task<NotificationPreferences> GetUserPreferencesAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the notification preferences for a user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="preferences">The updated preferences.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The updated preferences.</returns>
    /// <exception cref="InvalidOperationException">Thrown when attempting to disable critical notifications or when concurrent update detected.</exception>
    Task<NotificationPreferences> UpdateUserPreferencesAsync(
        string userId,
        NotificationPreferences preferences,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates default notification preferences for a new user.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created preferences.</returns>
    Task<NotificationPreferences> CreateDefaultPreferencesAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines if an email should be sent based on user preferences and notification type.
    /// </summary>
    /// <param name="userId">The user ID.</param>
    /// <param name="notificationType">The type of notification (Comments, Votes, Moderation, etc.).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the email should be sent, false otherwise.</returns>
    Task<bool> ShouldSendEmailAsync(
        string userId,
        string notificationType,
        CancellationToken cancellationToken = default);
}
