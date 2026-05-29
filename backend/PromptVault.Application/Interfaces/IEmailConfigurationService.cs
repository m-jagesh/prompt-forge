using PromptVault.Contracts.Admin.EmailSettings;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing email configuration with caching and fallback support
/// </summary>
public interface IEmailConfigurationService
{
    /// <summary>
    /// Gets the current email configuration from cache, database, or appsettings.json (in that order)
    /// </summary>
    Task<EmailConfigurationResponse?> GetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the email configuration and clears cache
    /// </summary>
    Task<EmailConfigurationResponse> UpdateConfigurationAsync(
        UpdateEmailConfigurationRequest request,
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tests email configuration by sending a test email
    /// </summary>
    Task<bool> TestConfigurationAsync(
        string testEmailAddress,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the configuration cache
    /// </summary>
    void ClearCache();
}
