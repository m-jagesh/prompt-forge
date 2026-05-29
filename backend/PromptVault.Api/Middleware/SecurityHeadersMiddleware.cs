namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware to add security headers to all responses
/// FEATURE_027: Security Enhancements - Phase 5
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityHeadersMiddleware> _logger;
    private readonly bool _isDevelopment;

    public SecurityHeadersMiddleware(
        RequestDelegate next,
        ILogger<SecurityHeadersMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _isDevelopment = environment.IsDevelopment();
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Add security headers before processing request
        AddSecurityHeaders(context);

        await _next(context);
    }

    private void AddSecurityHeaders(HttpContext context)
    {
        var headers = context.Response.Headers;

        // X-Content-Type-Options: Prevent MIME type sniffing
        headers["X-Content-Type-Options"] = "nosniff";

        // X-Frame-Options: Prevent clickjacking
        headers["X-Frame-Options"] = "DENY";

        // X-XSS-Protection: Enable browser XSS protection (legacy browsers)
        headers["X-XSS-Protection"] = "1; mode=block";

        // Referrer-Policy: Control referrer information
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        // Permissions-Policy: Control browser features
        headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

        // Content-Security-Policy: Prevent XSS and injection attacks
        var csp = BuildContentSecurityPolicy();
        headers["Content-Security-Policy"] = csp;

        // Strict-Transport-Security (HSTS): Enforce HTTPS
        if (!_isDevelopment)
        {
            // Only add HSTS in production (requires HTTPS)
            headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";
        }

        _logger.LogDebug("Security headers added to response for {Path}", context.Request.Path);
    }

    private string BuildContentSecurityPolicy()
    {
        if (_isDevelopment)
        {
            // More permissive CSP for development
            return string.Join("; ",
                "default-src 'self'",
                "script-src 'self' 'unsafe-inline' 'unsafe-eval'", // Allow inline scripts for dev tools
                "style-src 'self' 'unsafe-inline'", // Allow inline styles
                "img-src 'self' data: blob: https:",
                "font-src 'self' data:",
                "connect-src 'self' http://localhost:* ws://localhost:* wss://localhost:*", // Allow dev servers
                "frame-ancestors 'none'",
                "base-uri 'self'",
                "form-action 'self'"
            );
        }
        else
        {
            // Strict CSP for production
            return string.Join("; ",
                "default-src 'self'",
                "script-src 'self'",
                "style-src 'self'",
                "img-src 'self' data: https:",
                "font-src 'self' data:",
                "connect-src 'self' https:",
                "frame-ancestors 'none'",
                "base-uri 'self'",
                "form-action 'self'",
                "upgrade-insecure-requests"
            );
        }
    }
}

/// <summary>
/// Extension method to register SecurityHeadersMiddleware
/// </summary>
public static class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
