using PromptVault.Infrastructure.Services;

namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware to block requests from banned IP addresses
/// </summary>
public class IpBlockingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<IpBlockingMiddleware> _logger;

    public IpBlockingMiddleware(RequestDelegate next, ILogger<IpBlockingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ISecurityService securityService)
    {
        var ipAddress = GetClientIpAddress(context);

        if (!string.IsNullOrEmpty(ipAddress))
        {
            var isBlocked = await securityService.IsIpBlockedAsync(ipAddress);

            if (isBlocked)
            {
                _logger.LogWarning("Blocked request from IP: {IpAddress} to {Path}", ipAddress, context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Access Denied",
                    message = "Your IP address has been blocked due to security violations.",
                    statusCode = 403
                });

                return;
            }
        }

        await _next(context);
    }

    private static string? GetClientIpAddress(HttpContext context)
    {
        // Check for X-Forwarded-For header (proxy/load balancer)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            var ips = forwardedFor.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (ips.Length > 0)
            {
                return ips[0].Trim();
            }
        }

        // Check for X-Real-IP header (nginx)
        var realIp = context.Request.Headers["X-Real-IP"].FirstOrDefault();
        if (!string.IsNullOrEmpty(realIp))
        {
            return realIp.Trim();
        }

        // Fallback to RemoteIpAddress
        return context.Connection.RemoteIpAddress?.ToString();
    }
}

/// <summary>
/// Extension method to add IP blocking middleware
/// </summary>
public static class IpBlockingMiddlewareExtensions
{
    public static IApplicationBuilder UseIpBlocking(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<IpBlockingMiddleware>();
    }
}
