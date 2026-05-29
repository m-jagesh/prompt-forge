using System.Net;
using Microsoft.Extensions.Options;
using PromptVault.Api.Configuration;
using PromptVault.Core.Interfaces.Services;

namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware for enforcing rate limits on API endpoints
/// </summary>
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitMiddleware> _logger;
    private readonly RateLimitOptions _options;

    public RateLimitMiddleware(
        RequestDelegate next,
        ILogger<RateLimitMiddleware> logger,
        IOptions<RateLimitOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context, IRateLimitService rateLimitService)
    {
        // Skip if rate limiting is disabled
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var endpoint = context.GetEndpoint();
        var path = context.Request.Path.ToString();
        var method = context.Request.Method;

        // Skip rate limiting for certain paths
        if (ShouldSkipRateLimit(path))
        {
            await _next(context);
            return;
        }

        // Get client identifier (IP + User ID if authenticated)
        var clientId = GetClientIdentifier(context);
        var ipAddress = GetClientIpAddress(context);

        // Check if IP is whitelisted
        if (_options.IpBlocking.Whitelist.Contains(ipAddress))
        {
            await _next(context);
            return;
        }

        // Determine rate limit tier based on endpoint
        var tier = DetermineRateLimitTier(path, method);
        if (tier == null)
        {
            await _next(context);
            return;
        }

        // Create rate limit key
        var rateLimitKey = $"{clientId}:{path}";

        // Check per-minute limit
        var minuteAllowed = await rateLimitService.IsRequestAllowedAsync(
            $"min:{rateLimitKey}",
            tier.RequestsPerMinute,
            60);

        // Check per-hour limit
        var hourAllowed = await rateLimitService.IsRequestAllowedAsync(
            $"hour:{rateLimitKey}",
            tier.RequestsPerHour,
            3600);

        if (!minuteAllowed || !hourAllowed)
        {
            _logger.LogWarning(
                "Rate limit exceeded for {ClientId} on {Path}. Minute: {MinuteAllowed}, Hour: {HourAllowed}",
                clientId, path, minuteAllowed, hourAllowed);

            // Get remaining counts for headers
            var minuteRemaining = await rateLimitService.GetRemainingRequestsAsync(
                $"min:{rateLimitKey}",
                tier.RequestsPerMinute,
                60);

            var hourRemaining = await rateLimitService.GetRemainingRequestsAsync(
                $"hour:{rateLimitKey}",
                tier.RequestsPerHour,
                3600);

            var remaining = Math.Min(minuteRemaining, hourRemaining);
            var retryAfter = await rateLimitService.GetSecondsUntilResetAsync($"min:{rateLimitKey}");

            // Add rate limit headers
            context.Response.Headers.Append("X-RateLimit-Limit", tier.RequestsPerMinute.ToString());
            context.Response.Headers.Append("X-RateLimit-Remaining", "0");
            context.Response.Headers.Append("Retry-After", retryAfter.ToString());

            // Return 429 Too Many Requests
            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = "Rate limit exceeded",
                message = $"Too many requests. Please try again in {retryAfter} seconds.",
                retryAfter = retryAfter,
                limit = tier.RequestsPerMinute,
                remaining = 0
            };

            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        // Add rate limit headers to successful responses
        var minuteRem = await rateLimitService.GetRemainingRequestsAsync(
            $"min:{rateLimitKey}",
            tier.RequestsPerMinute,
            60);

        var hourRem = await rateLimitService.GetRemainingRequestsAsync(
            $"hour:{rateLimitKey}",
            tier.RequestsPerHour,
            3600);

        var remainingRequests = Math.Min(minuteRem, hourRem);

        context.Response.OnStarting(() =>
        {
            context.Response.Headers.Append("X-RateLimit-Limit", tier.RequestsPerMinute.ToString());
            context.Response.Headers.Append("X-RateLimit-Remaining", remainingRequests.ToString());
            return Task.CompletedTask;
        });

        await _next(context);
    }

    private static bool ShouldSkipRateLimit(string path)
    {
        // Skip rate limiting for health checks, swagger, static files
        return path.StartsWith("/health", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith("/api/swagger", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith("/_framework", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith("/css", StringComparison.OrdinalIgnoreCase) ||
               path.StartsWith("/js", StringComparison.OrdinalIgnoreCase) ||
               path.EndsWith(".css", StringComparison.OrdinalIgnoreCase) ||
               path.EndsWith(".js", StringComparison.OrdinalIgnoreCase) ||
               path.EndsWith(".map", StringComparison.OrdinalIgnoreCase);
    }

    private RateLimitTier? DetermineRateLimitTier(string path, string method)
    {
        // Authentication endpoints (strictest)
        if (path.Contains("/auth/login", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/auth/register", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/auth/forgot-password", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/auth/refresh", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/api/admin/login", StringComparison.OrdinalIgnoreCase)) // CS-41237: Admin local login
        {
            return _options.Authentication;
        }

        // Admin endpoints (very strict)
        if (path.StartsWith("/api/v2/admin", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/api/admin", StringComparison.OrdinalIgnoreCase))
        {
            return _options.AdminOperations;
        }

        // Write operations (strict) - POST, PUT, DELETE, PATCH
        if (method is "POST" or "PUT" or "DELETE" or "PATCH")
        {
            return _options.WriteOperations;
        }

        // Read operations (relaxed) - GET, HEAD, OPTIONS
        if (method is "GET" or "HEAD" or "OPTIONS")
        {
            return _options.ReadOperations;
        }

        return null;
    }

    private static string GetClientIdentifier(HttpContext context)
    {
        // Prefer user ID if authenticated
        var userId = context.User?.FindFirst("sub")?.Value ??
                     context.User?.FindFirst("userId")?.Value ??
                     context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        // Fall back to IP address
        var ipAddress = GetClientIpAddress(context);
        return $"ip:{ipAddress}";
    }

    private static string GetClientIpAddress(HttpContext context)
    {
        // Check for X-Forwarded-For header (behind proxy/load balancer)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            // Take the first IP in the chain
            return forwardedFor.Split(',')[0].Trim();
        }

        // Check for X-Real-IP header
        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp;
        }

        // Fall back to RemoteIpAddress
        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}
