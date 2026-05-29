using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Entities.Configuration;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for email configuration
/// Manages singleton email configuration in database
/// </summary>
public class EmailConfigurationRepository : IEmailConfigurationRepository
{
    private readonly PromptVaultDbContext _context;

    public EmailConfigurationRepository(PromptVaultDbContext context)
    {
        _context = context;
    }

    public async Task<EmailConfiguration?> GetCurrentConfigurationAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EmailConfigurations
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<EmailConfiguration> SaveConfigurationAsync(
        EmailConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        var existing = await GetCurrentConfigurationAsync(cancellationToken);

        if (existing == null)
        {
            // Create new configuration
            configuration.CreatedAt = DateTime.UtcNow;
            configuration.UpdatedAt = DateTime.UtcNow;
            _context.EmailConfigurations.Add(configuration);
        }
        else
        {
            // Update existing configuration
            existing.SmtpHost = configuration.SmtpHost;
            existing.SmtpPort = configuration.SmtpPort;
            existing.SmtpUsername = configuration.SmtpUsername;

            // Only update password if provided
            if (!string.IsNullOrEmpty(configuration.SmtpPasswordEncrypted))
            {
                existing.SmtpPasswordEncrypted = configuration.SmtpPasswordEncrypted;
            }

            existing.FromAddress = configuration.FromAddress;
            existing.FromName = configuration.FromName;
            existing.EnableSsl = configuration.EnableSsl;
            existing.EnableTls = configuration.EnableTls;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.UpdatedByUserId = configuration.UpdatedByUserId;

            configuration = existing;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return configuration;
    }

    public async Task DeleteConfigurationAsync(CancellationToken cancellationToken = default)
    {
        var existing = await GetCurrentConfigurationAsync(cancellationToken);
        if (existing != null)
        {
            _context.EmailConfigurations.Remove(existing);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
