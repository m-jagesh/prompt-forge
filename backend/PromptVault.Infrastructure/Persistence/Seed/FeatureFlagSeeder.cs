using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Persistence.Seed;

/// <summary>
/// Seeds initial feature flags for system configuration
/// v1.5: Real-time Dashboard Enhancement (Nov 8, 2025)
/// </summary>
public static class FeatureFlagSeeder
{
    /// <summary>
    /// Seeds initial feature flags if they don't exist
    /// </summary>
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var scopeFactory = serviceProvider.GetRequiredService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<PromptVaultDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<PromptVaultDbContext>>();

        logger.LogInformation("Seeding feature flags...");

        // Check if real-time journey tracking flag exists
        var realtimeFlag = await dbContext.FeatureFlags
            .FirstOrDefaultAsync(f => f.Key == "realtime_journey_tracking");

        if (realtimeFlag == null)
        {
            var newFlag = new FeatureFlag
            {
                Key = "realtime_journey_tracking",
                IsEnabled = true, // Enabled by default
                Name = "Real-time Journey Tracking",
                Description = "Enable WebSocket-based real-time updates for user journey events in admin dashboard. When enabled, admins will see live journey events without page refresh.",
                UpdatedAt = DateTime.UtcNow
            };

            dbContext.FeatureFlags.Add(newFlag);
            await dbContext.SaveChangesAsync();

            logger.LogInformation("Added feature flag: realtime_journey_tracking (enabled)");
        }
        else
        {
            logger.LogInformation("Feature flag 'realtime_journey_tracking' already exists (enabled: {IsEnabled})", 
                realtimeFlag.IsEnabled);
        }

        logger.LogInformation("Feature flag seeding completed");
    }
}
