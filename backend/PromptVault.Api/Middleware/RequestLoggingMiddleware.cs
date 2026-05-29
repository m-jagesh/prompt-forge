using System.Diagnostics;
using Serilog.Context;

namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware that logs HTTP requests with structured logging including duration and correlation ID.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = context.TraceIdentifier;

        // Push correlation ID to Serilog context
        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            try
            {
                _logger.LogInformation(
                    "HTTP {Method} {Path} started",
                    context.Request.Method,
                    context.Request.Path
                );

                await _next(context);

                stopwatch.Stop();

                _logger.LogInformation(
                    "HTTP {Method} {Path} completed with {StatusCode} in {ElapsedMilliseconds}ms",
                    context.Request.Method,
                    context.Request.Path,
                    context.Response.StatusCode,
                    stopwatch.ElapsedMilliseconds
                );
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(
                    ex,
                    "HTTP {Method} {Path} failed with exception after {ElapsedMilliseconds}ms",
                    context.Request.Method,
                    context.Request.Path,
                    stopwatch.ElapsedMilliseconds
                );

                throw; // Re-throw for ErrorHandlingMiddleware to catch
            }
        }
    }
}
