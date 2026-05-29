using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing user settings (privacy, notifications, display).
/// FEATURE_026: Public user profiles - User settings management.
/// </summary>
public class UserSettingsService : IUserSettingsService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<UserSettingsService> _logger;

    public UserSettingsService(
        PromptVaultDbContext context,
        ILogger<UserSettingsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<UserSettingsResponse> GetSettingsAsync(
        string userId, 
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting settings for user {UserId}", userId);

        var settings = await _context.UserSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        // Create default settings if they don't exist
        if (settings == null)
        {
            _logger.LogInformation("Creating default settings for user {UserId}", userId);
            settings = UserSettings.CreateDefault(userId);
            _context.UserSettings.Add(settings);
            await _context.SaveChangesAsync(cancellationToken);
        }

        return MapToResponse(settings);
    }

    /// <inheritdoc />
    public async Task UpdateSettingsAsync(
        string userId,
        UpdateUserSettingsRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Updating settings for user {UserId}", userId);

        var settings = await _context.UserSettings
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);

        // Create settings if they don't exist
        if (settings == null)
        {
            _logger.LogInformation("Creating settings for user {UserId} during update", userId);
            settings = UserSettings.CreateDefault(userId);
            _context.UserSettings.Add(settings);
        }

        // Update privacy settings if provided
        if (request.Privacy != null)
        {
            settings.UpdatePrivacySettings(
                showEmail: request.Privacy.ShowEmail,
                showActivity: request.Privacy.ShowActivity,
                showStats: request.Privacy.ShowStats,
                allowFollowers: request.Privacy.AllowFollowers);

            _logger.LogDebug("Updated privacy settings for user {UserId}", userId);
        }

        // Update notification preferences if provided
        if (request.Notifications != null)
        {
            settings.UpdateNotificationPreferences(
                emailOnCommentReply: request.Notifications.EmailOnCommentReply,
                emailOnMention: request.Notifications.EmailOnMention,
                emailOnNewFollower: request.Notifications.EmailOnNewFollower,
                emailOnPromptUpdate: request.Notifications.EmailOnPromptUpdate,
                inAppNotifications: request.Notifications.InAppNotifications);

            _logger.LogDebug("Updated notification preferences for user {UserId}", userId);
        }

        // Update theme if provided
        if (request.Display != null)
        {
            settings.UpdateTheme(request.Display.Theme);
            _logger.LogDebug("Updated theme to {Theme} for user {UserId}", request.Display.Theme, userId);
        }

        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Settings updated successfully for user {UserId}", userId);
    }

    /// <summary>
    /// Maps UserSettings domain model to UserSettingsResponse DTO.
    /// </summary>
    private static UserSettingsResponse MapToResponse(UserSettings settings)
    {
        return new UserSettingsResponse
        {
            Privacy = new PrivacySettingsDto
            {
                ShowEmail = settings.ShowEmail,
                ShowActivity = settings.ShowActivity,
                ShowStats = settings.ShowStats,
                AllowFollowers = settings.AllowFollowers
            },
            Notifications = new NotificationPreferencesDto
            {
                EmailOnCommentReply = settings.EmailOnCommentReply,
                EmailOnMention = settings.EmailOnMention,
                EmailOnNewFollower = settings.EmailOnNewFollower,
                EmailOnPromptUpdate = settings.EmailOnPromptUpdate,
                InAppNotifications = settings.InAppNotifications
            },
            Display = new DisplaySettingsDto
            {
                Theme = settings.Theme
            }
        };
    }
}
