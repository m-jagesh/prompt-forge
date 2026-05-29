using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Interfaces;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing feature flags with caching
/// PERF-006: Feature flag caching with 24h TTL
/// </summary>
public interface IFeatureFlagCacheService
{
    Task<bool> IsFeatureEnabledAsync(string featureName, CancellationToken cancellationToken = default);
    Task<Dictionary<string, bool>> GetAllFeaturesAsync(CancellationToken cancellationToken = default);
    void InvalidateFeatureFlags();
}

public class FeatureFlagCacheService : IFeatureFlagCacheService
{
    private readonly PromptVaultDbContext _context;
    private readonly ICacheService _cache;
    private readonly ILogger<FeatureFlagCacheService> _logger;

    private const string AllFeaturesCacheKey = "features:all";
    private static readonly TimeSpan FeatureCacheDuration = TimeSpan.FromHours(24); // 24 hours (rarely change)

    public FeatureFlagCacheService(
        PromptVaultDbContext context,
        ICacheService cache,
        ILogger<FeatureFlagCacheService> logger)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
    }

    public async Task<bool> IsFeatureEnabledAsync(string featureName, CancellationToken cancellationToken = default)
    {
        var features = await GetAllFeaturesAsync(cancellationToken);
        return features.GetValueOrDefault(featureName, false);
    }

    public async Task<Dictionary<string, bool>> GetAllFeaturesAsync(CancellationToken cancellationToken = default)
    {
        return await _cache.GetOrSetAsync(
            AllFeaturesCacheKey,
            async () =>
            {
                _logger.LogInformation("Fetching feature flags from database");
                
                var flags = await _context.FeatureFlags
                    .AsNoTracking()
                    .ToDictionaryAsync(
                        f => f.Name,
                        f => f.IsEnabled,
                        cancellationToken
                    );

                return flags;
            },
            absoluteExpiration: FeatureCacheDuration,
            cancellationToken: cancellationToken
        ) ?? new Dictionary<string, bool>();
    }

    public void InvalidateFeatureFlags()
    {
        _cache.Remove(AllFeaturesCacheKey);
        _logger.LogInformation("Feature flags cache invalidated");
    }
}
