using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Repository for managing email configuration
/// Singleton pattern - only one configuration exists in database
/// </summary>
public interface IEmailConfigurationRepository
{
    /// <summary>
    /// Gets the current email configuration (singleton)
    /// </summary>
    /// <returns>Email configuration or null if not configured</returns>
    Task<EmailConfiguration?> GetCurrentConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates or updates the email configuration
    /// </summary>
    /// <param name="configuration">Configuration to save</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task<EmailConfiguration> SaveConfigurationAsync(EmailConfiguration configuration, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the current email configuration
    /// </summary>
    Task DeleteConfigurationAsync(CancellationToken cancellationToken = default);
}
