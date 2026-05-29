using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using PromptVault.Domain.Repositories;

namespace PromptVault.Api.Authorization;

/// <summary>
/// Requirement for prompt ownership verification.
/// </summary>
public class PromptOwnershipRequirement : IAuthorizationRequirement
{
    // Empty requirement - just marks the intent
}

/// <summary>
/// Authorization handler that verifies the current user owns the prompt being accessed.
/// Phase 3: Updated to use DDD Prompt aggregate (Nov 4, 2025)
/// </summary>
public class PromptOwnershipHandler : AuthorizationHandler<PromptOwnershipRequirement>
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IPromptRepository _promptRepository;
    private readonly ILogger<PromptOwnershipHandler> _logger;

    public PromptOwnershipHandler(
        IHttpContextAccessor httpContextAccessor,
        IPromptRepository promptRepository,
        ILogger<PromptOwnershipHandler> logger
    )
    {
        _httpContextAccessor = httpContextAccessor;
        _promptRepository = promptRepository;
        _logger = logger;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PromptOwnershipRequirement requirement
    )
    {
        // Extract prompt ID from route data
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            _logger.LogWarning("PromptOwnership check failed: No HTTP context available");
            context.Fail();
            return;
        }

        // Try to get prompt ID from route values (e.g., /api/v2/prompts/{id})
        if (
            !httpContext.Request.RouteValues.TryGetValue("id", out var promptIdObj)
            || promptIdObj == null
        )
        {
            _logger.LogWarning("PromptOwnership check failed: No prompt ID in route");
            context.Fail();
            return;
        }

        if (!Guid.TryParse(promptIdObj.ToString(), out var promptId))
        {
            _logger.LogWarning(
                "PromptOwnership check failed: Invalid prompt ID format: {PromptId}",
                promptIdObj
            );
            context.Fail();
            return;
        }

        // Query the repository to verify ownership (using DDD Prompt aggregate)
        var promptId_domain = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId_domain);

        if (prompt == null)
        {
            _logger.LogWarning(
                "PromptOwnership check failed: Prompt {PromptId} not found",
                promptId
            );
            context.Fail();
            return;
        }

        // Hybrid ownership check: Support both authenticated users and anonymous sessions

        // Option 1: Check if authenticated user owns this prompt (via OwnerUserId)
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!string.IsNullOrEmpty(userIdClaim) && prompt.Ownership.OwnerUserId == userIdClaim)
        {
            _logger.LogInformation(
                "PromptOwnership check succeeded: Authenticated user {UserId} owns prompt {PromptId}",
                userIdClaim,
                promptId
            );
            context.Succeed(requirement);
            return;
        }

        // Ownership check failed - only authenticated users can own prompts
        _logger.LogWarning(
            "PromptOwnership check failed: User {UserId} does not own prompt {PromptId} (owner user: {OwnerUserId})",
            userIdClaim ?? "none",
            promptId,
            prompt.Ownership.OwnerUserId ?? "none"
        );
        context.Fail();
    }
}
