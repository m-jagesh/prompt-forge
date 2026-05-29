namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware that manages session IDs via X-Session-ID header.
/// Generates new session ID if none provided or invalid format.
/// Stores session ID in HttpContext.Items for controller access.
/// Adds X-Session-ID to response headers.
/// </summary>
public class SessionMiddleware
{
    private readonly RequestDelegate _next;
    private const string SessionIdKey = "SessionId";
    private const string SessionIdHeader = "X-Session-ID";

    public SessionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Guid sessionId;

        // Try to get session ID from request header
        if (
            context.Request.Headers.TryGetValue(SessionIdHeader, out var headerValue)
            && Guid.TryParse(headerValue, out var parsedGuid)
        )
        {
            sessionId = parsedGuid;
        }
        else
        {
            // Generate new session ID if missing or invalid
            sessionId = Guid.NewGuid();
        }

        // Store in HttpContext.Items for controller access
        context.Items[SessionIdKey] = sessionId;

        // Add session ID to response headers
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[SessionIdHeader] = sessionId.ToString();
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
