using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using PromptVault.Api.Infrastructure.AuditLogger;

namespace PromptVault.Api.Authorization;

/// <summary>
/// Authorization handler that enforces content creation restrictions for Admin and Moderator roles.
/// Implements the VERSION_1_3.md "No Content Authorship" principle.
/// </summary>
public class ContentCreationHandler : AuthorizationHandler<ContentCreationRequirement>
{
    private readonly IAuditLogger _auditLogger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ContentCreationHandler> _logger;

    public ContentCreationHandler(
        IAuditLogger auditLogger,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ContentCreationHandler> logger)
    {
        _auditLogger = auditLogger;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ContentCreationRequirement requirement)
    {
        var user = context.User;

        // Allow anonymous (unauthenticated) users for session-based content creation
        if (!user.Identity?.IsAuthenticated ?? true)
        {
            _logger.LogDebug("Content creation allowed for anonymous user");
            context.Succeed(requirement);
            return;
        }

        // Block if user has Admin or Moderator role (takes precedence over other roles)
        if (user.IsInRole("Admin") || user.IsInRole("Moderator"))
        {
            var role = user.IsInRole("Admin") ? "Admin" : "Moderator";
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Log blocking attempt to audit table
            await LogBlockedAttemptAsync(userId, role);
            
            _logger.LogWarning(
                "Content creation blocked for user {UserId} with {Role} role",
                userId, role);
            
            context.Fail();
            return;
        }

        // Allow all other authenticated users (User role or no role)
        _logger.LogDebug(
            "Content creation allowed for user {UserId}",
            user.FindFirstValue(ClaimTypes.NameIdentifier));
        
        context.Succeed(requirement);
    }

    private async Task LogBlockedAttemptAsync(string? userId, string role)
    {
        try
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                _logger.LogWarning("HttpContext is null, cannot log blocked attempt");
                return;
            }

            var endpoint = httpContext.GetEndpoint()?.DisplayName ?? "Unknown";
            var method = httpContext.Request.Method;
            var path = httpContext.Request.Path.Value ?? "Unknown";

            await _auditLogger.LogContentCreationBlockedAsync(
                userId ?? "Unknown",
                role,
                $"{method} {path}",
                httpContext.Connection.RemoteIpAddress?.ToString()
            );
        }
        catch (Exception ex)
        {
            // Don't fail authorization on audit logging error
            _logger.LogError(ex, "Failed to log content creation blocking attempt");
        }
    }
}
