using System.Net;

namespace PromptVault.Api.Middleware;

public class AuthErrorMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthErrorMiddleware> _logger;

    public AuthErrorMiddleware(RequestDelegate next, ILogger<AuthErrorMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
        {
            _logger.LogDebug("Standardizing 401 response for path {Path}", context.Request.Path);
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(
                new
                {
                    type = "/errors/unauthorized",
                    title = "Unauthorized",
                    status = 401,
                    detail = "Authentication required.",
                    instance = context.Request.Path,
                }
            );
        }
        else if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
        {
            _logger.LogDebug("Standardizing 403 response for path {Path}", context.Request.Path);
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(
                new
                {
                    type = "/errors/forbidden",
                    title = "Forbidden",
                    status = 403,
                    detail = "You do not have permission to perform this action.",
                    instance = context.Request.Path,
                }
            );
        }
    }
}
