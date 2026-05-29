using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds initial site settings for system configuration
/// v1.5: Data Retention Enhancement (Nov 8, 2025)
/// </summary>
public static class SiteSettingsSeeder
{
    /// <summary>
    /// Seeds initial site settings if they don't exist
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<PromptVaultDbContext>>();

        logger.LogInformation("Seeding site settings...");

        // Journey data retention setting
        var retentionSetting = await dbContext.SiteSettings
            .FirstOrDefaultAsync(s => s.Key == "journey_data_retention_days");

        if (retentionSetting == null)
        {
            var newSetting = new SiteSetting
            {
                Key = "journey_data_retention_days",
                Value = "90",
                ValueType = "int",
                Category = "maintenance",
                Description = "Number of days to retain user journey event data before automatic deletion. Default: 90 days.",
                IsPublic = false,
                IsSensitive = false,
                UpdatedAt = DateTime.UtcNow
            };

            dbContext.SiteSettings.Add(newSetting);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Added site setting: journey_data_retention_days = 90");
        }
        else
        {
            logger.LogInformation("Site setting 'journey_data_retention_days' already exists (value: {Value})", 
                retentionSetting.Value);
        }

        logger.LogInformation("Site settings seeding completed");
    }
}
