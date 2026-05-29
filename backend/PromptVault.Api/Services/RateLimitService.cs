using Microsoft.Extensions.Caching.Memory;
using PromptVault.Core.Interfaces.Services;

namespace PromptVault.Api.Services;

/// <summary>
/// In-memory rate limiting service using IMemoryCache.
/// Tracks request counts per key within configurable time windows.
/// </summary>
public class RateLimitService : IRateLimitService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<RateLimitService> _logger;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public RateLimitService(IMemoryCache cache, ILogger<RateLimitService> logger)
    {
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<bool> IsRequestAllowedAsync(string key, int maxRequests, int timeWindowSeconds)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Key cannot be null or empty", nameof(key));
        
        if (maxRequests <= 0)
            throw new ArgumentException("Max requests must be greater than 0", nameof(maxRequests));
        
        if (timeWindowSeconds <= 0)
            throw new ArgumentException("Time window must be greater than 0", nameof(timeWindowSeconds));

        await _lock.WaitAsync();
        try
        {
            var cacheKey = $"ratelimit:{key}";
            var timestampKey = $"ratelimit:timestamp:{key}";

            // Get current request count and timestamp
            if (!_cache.TryGetValue(cacheKey, out int currentCount))
            {
                currentCount = 0;
            }

            if (!_cache.TryGetValue(timestampKey, out DateTime windowStart))
            {
                windowStart = DateTime.UtcNow;
            }

            var now = DateTime.UtcNow;
            var elapsed = (now - windowStart).TotalSeconds;

            // Reset window if time has passed
            if (elapsed >= timeWindowSeconds)
            {
                currentCount = 0;
                windowStart = now;
            }

            // Check if request is allowed
            if (currentCount >= maxRequests)
            {
                _logger.LogWarning(
                    "Rate limit exceeded for key: {Key}, Current: {Current}, Max: {Max}, Window: {Window}s",
                    key, currentCount, maxRequests, timeWindowSeconds
                );
                return false;
            }

            // Increment counter
            currentCount++;
            var expirationTime = TimeSpan.FromSeconds(timeWindowSeconds);

            _cache.Set(cacheKey, currentCount, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime,
                Size = 1 // Required when SizeLimit is set on cache
            });

            _cache.Set(timestampKey, windowStart, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expirationTime,
                Size = 1 // Required when SizeLimit is set on cache
            });

            _logger.LogDebug(
                "Rate limit check passed for key: {Key}, Count: {Count}/{Max}",
                key, currentCount, maxRequests
            );

            return true;
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task<int> GetRemainingRequestsAsync(string key, int maxRequests, int timeWindowSeconds)
    {
        if (string.IsNullOrWhiteSpace(key))
            return maxRequests;

        await _lock.WaitAsync();
        try
        {
            var cacheKey = $"ratelimit:{key}";
            var timestampKey = $"ratelimit:timestamp:{key}";

            if (!_cache.TryGetValue(cacheKey, out int currentCount))
            {
                return maxRequests;
            }

            if (!_cache.TryGetValue(timestampKey, out DateTime windowStart))
            {
                return maxRequests;
            }

            var now = DateTime.UtcNow;
            var elapsed = (now - windowStart).TotalSeconds;

            // Window expired
            if (elapsed >= timeWindowSeconds)
            {
                return maxRequests;
            }

            var remaining = maxRequests - currentCount;
            return remaining > 0 ? remaining : 0;
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <inheritdoc/>
    public async Task<int> GetSecondsUntilResetAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return 0;

        await _lock.WaitAsync();
        try
        {
            var timestampKey = $"ratelimit:timestamp:{key}";

            if (!_cache.TryGetValue(timestampKey, out DateTime windowStart))
            {
                return 0;
            }

            // Get expiration time from cache entry
            if (_cache.TryGetValue($"ratelimit:{key}", out int _))
            {
                // Estimate based on typical window (we'd need to store window duration separately for exact value)
                // For now, return a conservative estimate
                var elapsed = (DateTime.UtcNow - windowStart).TotalSeconds;
                // Assume max window is 3600 seconds (1 hour)
                var remaining = Math.Max(0, 3600 - elapsed);
                return (int)remaining;
            }

            return 0;
        }
        finally
        {
            _lock.Release();
        }
    }
}
