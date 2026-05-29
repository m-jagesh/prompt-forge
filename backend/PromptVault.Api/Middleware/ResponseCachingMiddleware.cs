using System.Text;
using Microsoft.Extensions.Caching.Memory;

namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware for caching GET request responses to improve performance
/// </summary>
public class ResponseCachingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ResponseCachingMiddleware> _logger;

    // Track cached prompt list keys for invalidation
    private static readonly HashSet<string> _promptListCacheKeys = new();
    private static readonly object _cacheKeysLock = new();

    // Cache keys for different endpoints
    private static readonly string[] CacheableRoutes =
    {
        "/api/v2/prompts",
        "/api/v2/prompts/{id}",
        "/api/v2/prompts/{id}/comments",
        "/api/v2/prompts/{id}/versions",
    };

    public ResponseCachingMiddleware(
        RequestDelegate next,
        IMemoryCache cache,
        ILogger<ResponseCachingMiddleware> logger
    )
    {
        _next = next;
        _cache = cache;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only cache GET requests
        if (context.Request.Method != HttpMethods.Get)
        {
            await _next(context);
            return;
        }

        // Check if route is cacheable
        if (!IsCacheableRoute(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Generate cache key from request path and query string
        var cacheKey = GenerateCacheKey(context.Request);

        // Try to get cached response
        if (
            _cache.TryGetValue(cacheKey, out CachedResponse? cachedResponse)
            && cachedResponse != null
        )
        {
            _logger.LogDebug("Cache hit for {CacheKey}", cacheKey);

            // Set cached headers
            context.Response.ContentType = cachedResponse.ContentType;
            context.Response.StatusCode = cachedResponse.StatusCode;

            // Add cache headers
            context.Response.Headers.Append("X-Cache", "HIT");
            context.Response.Headers.Append("Cache-Control", "public, max-age=300"); // 5 minutes

            await context.Response.WriteAsync(cachedResponse.Body);
            return;
        }

        _logger.LogDebug("Cache miss for {CacheKey}", cacheKey);

        // Capture the response
        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        // Only cache successful responses (200-299)
        if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
        {
            responseBody.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(responseBody).ReadToEndAsync();

            // Cache the response
            var cached = new CachedResponse
            {
                Body = responseText,
                ContentType = context.Response.ContentType ?? "application/json",
                StatusCode = context.Response.StatusCode,
            };

            var cacheOptions = GetCacheOptions(context.Request.Path);
            _cache.Set(cacheKey, cached, cacheOptions);

            // Track prompt list cache keys for later invalidation
            if (
                context.Request.Path.StartsWithSegments("/api/v2/prompts")
                && !context.Request.Path.Value!.Contains(
                    "/prompts/",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                lock (_cacheKeysLock)
                {
                    _promptListCacheKeys.Add(cacheKey);
                }
            }

            _logger.LogDebug(
                "Cached response for {CacheKey} with expiration {Expiration}",
                cacheKey,
                cacheOptions.AbsoluteExpirationRelativeToNow
            );

            // Add cache headers
            context.Response.Headers.Append("X-Cache", "MISS");
            context.Response.Headers.Append(
                "Cache-Control",
                $"public, max-age={cacheOptions.AbsoluteExpirationRelativeToNow?.TotalSeconds ?? 300}"
            );

            // Copy the response back to the original stream
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }
        else
        {
            // Don't cache error responses, just pass them through
            responseBody.Seek(0, SeekOrigin.Begin);
            await responseBody.CopyToAsync(originalBodyStream);
        }

        context.Response.Body = originalBodyStream;
    }

    private bool IsCacheableRoute(PathString path)
    {
        var pathValue = path.Value?.ToLowerInvariant() ?? string.Empty;

        // Check if path starts with any cacheable route
        foreach (var route in CacheableRoutes)
        {
            var routePattern = route.ToLowerInvariant().Replace("{id}", "");
            if (pathValue.StartsWith(routePattern.TrimEnd('/')))
            {
                return true;
            }
        }

        return false;
    }

    private string GenerateCacheKey(HttpRequest request)
    {
        var keyBuilder = new StringBuilder();
        keyBuilder.Append(request.Path.Value?.ToLowerInvariant() ?? string.Empty);

        // Include query string in cache key for different parameters
        if (request.QueryString.HasValue)
        {
            keyBuilder.Append(request.QueryString.Value);
        }

        return keyBuilder.ToString();
    }

    private MemoryCacheEntryOptions GetCacheOptions(PathString path)
    {
        var pathValue = path.Value?.ToLowerInvariant() ?? string.Empty;

        // Different cache durations for different endpoints
        TimeSpan expiration = pathValue switch
        {
            _ when pathValue.Contains("/prompts/") && pathValue.Contains("/versions") =>
                TimeSpan.FromMinutes(30), // Version history rarely changes
            _ when pathValue.Contains("/prompts/") && pathValue.Contains("/comments") =>
                TimeSpan.FromMinutes(2), // Comments change frequently
            _ when pathValue.Contains("/prompts/") && pathValue.Contains("/") =>
                TimeSpan.FromMinutes(10), // Individual prompts
            _ when pathValue.StartsWith("/api/v2/prompts") => TimeSpan.FromMinutes(5), // Prompt list
            _ => TimeSpan.FromMinutes(5), // Default
        };

        return new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration,
            Size = 1, // For size-based eviction if configured
        };
    }

    /// <summary>
    /// Invalidate cache for a specific prompt and related resources
    /// </summary>
    public static void InvalidatePromptCache(IMemoryCache cache, Guid promptId)
    {
        // Cache keys that need to be invalidated when a prompt changes
        var keysToInvalidate = new[]
        {
            $"/api/v2/prompts/{promptId}",
            $"/api/v2/prompts/{promptId}/comments",
            $"/api/v2/prompts/{promptId}/versions",
            $"/api/v2/prompts/{promptId}/ratings", // User's current rating
        };

        foreach (var key in keysToInvalidate)
        {
            cache.Remove(key);
        }

        // Invalidate all prompt list cache entries (with various query params)
        lock (_cacheKeysLock)
        {
            foreach (var listKey in _promptListCacheKeys.ToList())
            {
                cache.Remove(listKey);
            }
            _promptListCacheKeys.Clear();
        }
    }
}

/// <summary>
/// Cached response data
/// </summary>
internal class CachedResponse
{
    public required string Body { get; set; }
    public required string ContentType { get; set; }
    public required int StatusCode { get; set; }
}
