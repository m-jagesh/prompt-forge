using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using PromptVault.Infrastructure.Interfaces;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Implementation of cache service with metrics tracking
/// PERF-006: In-memory caching for static and semi-static data
/// </summary>
public class CacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<CacheService> _logger;
    
    // Track all cache keys for pattern matching and statistics
    private readonly ConcurrentDictionary<string, byte> _keys = new();
    
    // Cache statistics (thread-safe counters)
    private long _totalRequests = 0;
    private long _cacheHits = 0;
    private long _cacheMisses = 0;
    private long _totalEvictions = 0;

    public CacheService(IMemoryCache cache, ILogger<CacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T?> GetOrSetAsync<T>(
        string key,
        Func<Task<T>> factory,
        TimeSpan? absoluteExpiration = null,
        TimeSpan? slidingExpiration = null,
        CancellationToken cancellationToken = default
    ) where T : class
    {
        Interlocked.Increment(ref _totalRequests);

        // Try to get from cache
        if (_cache.TryGetValue(key, out T? cached))
        {
            Interlocked.Increment(ref _cacheHits);
            _logger.LogDebug("Cache HIT for key: {Key}", key);
            return cached;
        }

        // Cache miss - execute factory
        Interlocked.Increment(ref _cacheMisses);
        _logger.LogDebug("Cache MISS for key: {Key}", key);

        var value = await factory();
        if (value != null)
        {
            Set(key, value, absoluteExpiration, slidingExpiration);
        }

        return value;
    }

    public T? Get<T>(string key) where T : class
    {
        Interlocked.Increment(ref _totalRequests);

        if (_cache.TryGetValue(key, out T? value))
        {
            Interlocked.Increment(ref _cacheHits);
            _logger.LogDebug("Cache HIT for key: {Key}", key);
            return value;
        }

        Interlocked.Increment(ref _cacheMisses);
        _logger.LogDebug("Cache MISS for key: {Key}", key);
        return null;
    }

    public void Set<T>(string key, T value, TimeSpan? absoluteExpiration = null, TimeSpan? slidingExpiration = null) where T : class
    {
        var options = new MemoryCacheEntryOptions();

        if (absoluteExpiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = absoluteExpiration;
        }

        if (slidingExpiration.HasValue)
        {
            options.SlidingExpiration = slidingExpiration;
        }

        // Set size for cache entry (required when SizeLimit is configured)
        options.SetSize(1); // Each entry counts as size 1

        // Register eviction callback for statistics
        options.RegisterPostEvictionCallback((k, v, r, s) =>
        {
            Interlocked.Increment(ref _totalEvictions);
            _keys.TryRemove(k.ToString()!, out _);
            _logger.LogDebug("Cache entry evicted: {Key}, Reason: {Reason}", k, r);
        });

        _cache.Set(key, value, options);
        _keys.TryAdd(key, 0);
        
        _logger.LogDebug("Cache SET for key: {Key}, AbsExpiration: {Abs}, SlidingExpiration: {Sliding}", 
            key, absoluteExpiration, slidingExpiration);
    }

    public void Remove(string key)
    {
        _cache.Remove(key);
        _keys.TryRemove(key, out _);
        _logger.LogInformation("Cache entry removed: {Key}", key);
    }

    public void RemoveByPattern(string pattern)
    {
        var keysToRemove = _keys.Keys
            .Where(k => k.Contains(pattern, StringComparison.OrdinalIgnoreCase))
            .ToList();
        
        foreach (var key in keysToRemove)
        {
            Remove(key);
        }

        _logger.LogInformation("Removed {Count} cache entries matching pattern: {Pattern}", keysToRemove.Count, pattern);
    }

    public void Clear()
    {
        var count = _keys.Count;
        foreach (var key in _keys.Keys.ToList())
        {
            _cache.Remove(key);
        }
        _keys.Clear();
        
        _logger.LogWarning("Cache cleared. Removed {Count} entries", count);
    }

    public CacheStatistics GetStatistics()
    {
        return new CacheStatistics
        {
            TotalRequests = Interlocked.Read(ref _totalRequests),
            CacheHits = Interlocked.Read(ref _cacheHits),
            CacheMisses = Interlocked.Read(ref _cacheMisses),
            CurrentSize = _keys.Count,
            TotalEvictions = Interlocked.Read(ref _totalEvictions)
        };
    }
}
