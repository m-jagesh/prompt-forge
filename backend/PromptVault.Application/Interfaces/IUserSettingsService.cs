using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing user settings (privacy, notifications, display).
/// FEATURE_026: Public user profiles - User settings management.
/// </summary>
public interface IUserSettingsService
{
    /// <summary>
    /// Gets the user's settings.
    /// Creates default settings if they don't exist.
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User settings</returns>
    Task<UserSettingsResponse> GetSettingsAsync(
        string userId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the user's settings.
    /// Only updates fields that are provided (non-null).
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="request">Settings to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task UpdateSettingsAsync(
        string userId,
        UpdateUserSettingsRequest request,
        CancellationToken cancellationToken = default);
}
