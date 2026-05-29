using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities;
using PromptVault.Domain.Repositories;

namespace PromptVault.Application.Services;

/// <summary>
/// Service for managing user notification preferences.
/// </summary>
public class NotificationPreferencesService : INotificationPreferencesService
{
    private readonly INotificationPreferencesRepository _preferencesRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificationPreferencesService(
        INotificationPreferencesRepository preferencesRepository,
        IUnitOfWork unitOfWork)
    {
        _preferencesRepository = preferencesRepository;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Gets the notification preferences for a user.
    /// Creates default preferences if none exist.
    /// </summary>
    public async Task<NotificationPreferences> GetUserPreferencesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var preferences = await _preferencesRepository.GetByUserIdAsNoTrackingAsync(userId, cancellationToken);

        if (preferences == null)
        {
            preferences = await CreateDefaultPreferencesAsync(userId, cancellationToken);
        }

        return preferences;
    }

    /// <summary>
    /// Updates the notification preferences for a user.
    /// </summary>
    public async Task<NotificationPreferences> UpdateUserPreferencesAsync(
        string userId,
        NotificationPreferences preferences,
        CancellationToken cancellationToken = default)
    {
        // Validate userId matches
        if (preferences.UserId != userId)
        {
            throw new InvalidOperationException("Cannot update preferences for a different user");
        }

        // Get existing preferences to verify they exist and check version
        var existing = await _preferencesRepository.GetByUserIdAsync(userId, cancellationToken);
        if (existing == null)
        {
            throw new InvalidOperationException($"Notification preferences not found for user {userId}");
        }

        // Check version for optimistic concurrency
        if (existing.Version != preferences.Version)
        {
            throw new InvalidOperationException(
                $"Notification preferences for user {userId} have been modified by another request. Please refresh and try again.");
        }

        // Update existing entity with new values
        existing.CommentsEnabled = preferences.CommentsEnabled;
        existing.CommentsFrequency = preferences.CommentsFrequency;
        existing.VotesEnabled = preferences.VotesEnabled;
        existing.VotesFrequency = preferences.VotesFrequency;
        existing.DigestsEnabled = preferences.DigestsEnabled;
        existing.DigestsFrequency = preferences.DigestsFrequency;
        existing.SystemEnabled = preferences.SystemEnabled;
        existing.UnsubscribedAll = preferences.UnsubscribedAll;

        // Enforce business rules: Moderation notifications cannot be disabled
        existing.ModerationEnabled = true;
        existing.ModerationFrequency = "Immediate";

        _preferencesRepository.Update(existing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return existing;
    }

    /// <summary>
    /// Creates default notification preferences for a new user.
    /// </summary>
    public async Task<NotificationPreferences> CreateDefaultPreferencesAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var preferences = new NotificationPreferences
        {
            UserId = userId,
            CommentsEnabled = true,
            CommentsFrequency = "Immediate",
            VotesEnabled = false,
            VotesFrequency = "Daily",
            ModerationEnabled = true, // Always true - critical notifications
            ModerationFrequency = "Immediate", // Always immediate - critical
            DigestsEnabled = false,
            DigestsFrequency = "Weekly",
            SystemEnabled = true,
            UnsubscribedAll = false,
            Version = 0,
            UpdatedAt = DateTime.UtcNow
        };

        await _preferencesRepository.AddAsync(preferences, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return preferences;
    }

    /// <summary>
    /// Determines if an email should be sent based on user preferences and notification type.
    /// </summary>
    public async Task<bool> ShouldSendEmailAsync(
        string userId,
        string notificationType,
        CancellationToken cancellationToken = default)
    {
        var preferences = await _preferencesRepository.GetByUserIdAsNoTrackingAsync(userId, cancellationToken);
        
        // If no preferences exist, use defaults
        if (preferences == null)
        {
            preferences = await GetUserPreferencesAsync(userId, cancellationToken);
        }

        // Check global unsubscribe (but allow critical notifications)
        if (preferences.UnsubscribedAll && notificationType != "Moderation" && notificationType != "System")
        {
            return false;
        }

        // Check notification type specific settings
        return notificationType switch
        {
            "Comments" => preferences.CommentsEnabled && preferences.CommentsFrequency != "Disabled",
            "Votes" => preferences.VotesEnabled && preferences.VotesFrequency != "Disabled",
            "Moderation" => true, // Always send moderation emails (critical)
            "Digests" => preferences.DigestsEnabled && preferences.DigestsFrequency != "Disabled",
            "System" => preferences.SystemEnabled,
            _ => false
        };
    }
}
