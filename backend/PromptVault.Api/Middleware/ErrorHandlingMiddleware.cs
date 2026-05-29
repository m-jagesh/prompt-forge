using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Core.Exceptions;

namespace PromptVault.Api.Middleware;

/// <summary>
/// Middleware that catches unhandled exceptions and converts them to RFC 7807 Problem Details responses.
/// Provides friendly error messages and prevents sensitive information leakage in production.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ErrorHandlingMiddleware(
        RequestDelegate next, 
        ILogger<ErrorHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred: {ExceptionType}", ex.GetType().Name);
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, errorCode, title, detail, validationErrors) = MapException(exception);

        // Create problem details based on exception type
        ProblemDetails problemDetails;

        if (validationErrors != null && validationErrors.Any())
        {
            // Validation error with field-level details
            problemDetails = new ValidationProblemDetails(validationErrors)
            {
                Type = GetProblemType(statusCode),
                Title = title,
                Status = statusCode,
                Detail = detail,
                Instance = context.Request.Path,
            };
        }
        else
        {
            // Standard problem details
            problemDetails = new ProblemDetails
            {
                Type = GetProblemType(statusCode),
                Title = title,
                Status = statusCode,
                Detail = detail,
                Instance = context.Request.Path,
            };
        }

        // Add trace ID for correlation
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        
        // Add error code if available
        if (!string.IsNullOrEmpty(errorCode))
        {
            problemDetails.Extensions["errorCode"] = errorCode;
        }

        // Add timestamp
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow.ToString("O");

        // In development, include exception details for debugging
        if (_environment.IsDevelopment())
        {
            problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
            problemDetails.Extensions["stackTrace"] = exception.StackTrace;
            
            if (exception.InnerException != null)
            {
                problemDetails.Extensions["innerException"] = new
                {
                    type = exception.InnerException.GetType().Name,
                    message = exception.InnerException.Message
                };
            }
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment(),
        };

        var json = JsonSerializer.Serialize(problemDetails, options);
        return context.Response.WriteAsync(json);
    }

    /// <summary>
    /// Maps exceptions to appropriate HTTP status codes and friendly messages.
    /// </summary>
    private (int statusCode, string errorCode, string title, string detail, Dictionary<string, string[]>? validationErrors) MapException(Exception exception)
    {
        return exception switch
        {
            // Domain-specific exceptions (custom business logic errors)
            NotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                notFoundEx.ErrorCode,
                "Resource Not Found",
                GetFriendlyMessage(notFoundEx, "The requested resource could not be found."),
                null
            ),

            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                validationEx.ErrorCode,
                "Validation Error",
                GetFriendlyMessage(validationEx, "One or more validation errors occurred."),
                validationEx.Errors?.Any() == true ? validationEx.Errors : null
            ),

            ConflictException conflictEx => (
                StatusCodes.Status409Conflict,
                conflictEx.ErrorCode,
                "Conflict",
                GetFriendlyMessage(conflictEx, "The request conflicts with existing data."),
                null
            ),

            UnauthorizedException unauthorizedEx => (
                StatusCodes.Status401Unauthorized,
                unauthorizedEx.ErrorCode,
                "Unauthorized",
                GetFriendlyMessage(unauthorizedEx, "Authentication is required to access this resource."),
                null
            ),

            BusinessRuleException businessEx => (
                StatusCodes.Status422UnprocessableEntity,
                businessEx.ErrorCode,
                "Business Rule Violation",
                GetFriendlyMessage(businessEx, "The request violates a business rule."),
                null
            ),

            DomainException domainEx => (
                StatusCodes.Status400BadRequest,
                domainEx.ErrorCode,
                "Request Error",
                GetFriendlyMessage(domainEx, "An error occurred while processing your request."),
                null
            ),

            // Framework exceptions
            ArgumentNullException argNullEx => (
                StatusCodes.Status400BadRequest,
                "ARGUMENT_NULL",
                "Invalid Request",
                _environment.IsDevelopment() 
                    ? $"Required parameter '{argNullEx.ParamName}' is missing."
                    : "A required parameter is missing.",
                null
            ),

            ArgumentException argEx => (
                StatusCodes.Status400BadRequest,
                "INVALID_ARGUMENT",
                "Invalid Request",
                _environment.IsDevelopment() 
                    ? argEx.Message
                    : "One or more request parameters are invalid.",
                null
            ),

            UnauthorizedAccessException => (
                StatusCodes.Status403Forbidden,
                "ACCESS_DENIED",
                "Access Denied",
                "You do not have permission to access this resource.",
                null
            ),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                "NOT_FOUND",
                "Not Found",
                "The requested resource could not be found.",
                null
            ),

            InvalidOperationException invalidOpEx => (
                StatusCodes.Status422UnprocessableEntity,
                "INVALID_OPERATION",
                "Invalid Operation",
                _environment.IsDevelopment() 
                    ? invalidOpEx.Message
                    : "The requested operation cannot be performed in the current state.",
                null
            ),

            DbUpdateConcurrencyException => (
                StatusCodes.Status409Conflict,
                "CONCURRENCY_CONFLICT",
                "Concurrency Conflict",
                "The resource was modified by another request. Please refresh and try again.",
                null
            ),

            TimeoutException => (
                StatusCodes.Status504GatewayTimeout,
                "TIMEOUT",
                "Request Timeout",
                "The request took too long to complete. Please try again.",
                null
            ),

            // Default for unhandled exceptions
            _ => (
                StatusCodes.Status500InternalServerError,
                "INTERNAL_ERROR",
                "Internal Server Error",
                _environment.IsDevelopment() 
                    ? exception.Message
                    : "An unexpected error occurred. Please try again later.",
                null
            ),
        };
    }

    /// <summary>
    /// Gets a friendly message from exception, falling back to default if message is technical.
    /// </summary>
    private string GetFriendlyMessage(Exception exception, string fallback)
    {
        // In production, use the exception message if it's user-friendly, otherwise use fallback
        if (_environment.IsProduction())
        {
            // Check if message contains technical terms (stack traces, type names, etc.)
            var message = exception.Message;
            if (string.IsNullOrWhiteSpace(message) || 
                message.Contains("System.") || 
                message.Contains("Exception") ||
                message.Contains("at ") ||
                message.Length > 500)
            {
                return fallback;
            }
            return message;
        }

        // In development, always show the actual message
        return exception.Message;
    }

    private static string GetProblemType(int statusCode)
    {
        return statusCode switch
        {
            400 => "/errors/bad-request",
            401 => "/errors/unauthorized",
            403 => "/errors/forbidden",
            404 => "/errors/not-found",
            409 => "/errors/conflict",
            422 => "/errors/unprocessable-entity",
            500 => "/errors/internal-server-error",
            504 => "/errors/timeout",
            _ => "/errors/unknown",
        };
    }
}
