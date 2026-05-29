using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Contracts.Moderation.Requests;
using PromptVault.Contracts.Moderation.Responses;
using PromptVault.Core.Interfaces.Services;
using System.Security.Claims;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin endpoints for managing moderation flags and content
/// </summary>
[ApiController]
[Route("api/v2/admin/moderation")]
[Authorize(Roles = "Admin,Moderator")]
public class AdminModerationController : ControllerBase
{
    private readonly IModerationService _moderationService;
    private readonly ILogger<AdminModerationController> _logger;

    public AdminModerationController(
        IModerationService moderationService,
        ILogger<AdminModerationController> logger)
    {
        _moderationService = moderationService;
        _logger = logger;
    }

    /// <summary>
    /// Get moderation queue with cursor pagination and filters
    /// </summary>
    /// <param name="status">Filter by status (required): pending, resolved, dismissed, content_deleted</param>
    /// <param name="reason">Optional filter by reason: Spam, OffensiveLanguage, CopyrightInfringement, MisleadingInformation, Other</param>
    /// <param name="contentType">Optional filter by content type: "prompt" or "comment"</param>
    /// <param name="cursor">Pagination cursor from previous response</param>
    /// <param name="limit">Number of items to return (default 20, max 100)</param>
    /// <response code="200">Queue items returned successfully</response>
    /// <response code="400">Invalid parameters</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User not authorized (requires Admin or Moderator role)</response>
    [HttpGet("queue")]
    [ProducesResponseType(typeof(ModerationQueueResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ModerationQueueResponse>> GetQueue(
        [FromQuery] string status = "pending",
        [FromQuery] string? reason = null,
        [FromQuery] string? contentType = null,
        [FromQuery] string? cursor = null,
        [FromQuery] int limit = 20)
    {
        if (limit < 1) limit = 20;
        if (limit > 100) limit = 100;

        try
        {
            _logger.LogInformation(
                "Admin queue request: Status={Status}, Reason={Reason}, ContentType={ContentType}, Limit={Limit}",
                status, reason, contentType, limit);

            var (items, nextCursor, hasMore) = await _moderationService.GetQueueAsync(
                status, reason, contentType, cursor, limit);

            var response = new ModerationQueueResponse
            {
                Items = items,
                NextCursor = nextCursor,
                HasMore = hasMore,
                Count = items.Count
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving moderation queue");
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/queue-error",
                Title = "Queue Retrieval Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Review a moderation flag (resolve, dismiss, or mark content as deleted)
    /// </summary>
    /// <param name="flagId">Flag identifier</param>
    /// <param name="newStatus">New status: resolved, dismissed, or content_deleted</param>
    /// <param name="request">Review details including resolution notes</param>
    /// <response code="200">Flag reviewed successfully</response>
    /// <response code="400">Invalid request or flag already reviewed</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User not authorized</response>
    /// <response code="404">Flag not found</response>
    /// <response code="409">Concurrent modification conflict</response>
    [HttpPut("flags/{flagId}/review")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FlagResponse>> ReviewFlag(
        [FromRoute] string flagId,
        [FromQuery] string newStatus,
        [FromBody] ReviewFlagRequest request)
    {
        var reviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(reviewerId))
        {
            return Unauthorized();
        }

        try
        {
            _logger.LogInformation(
                "Reviewer {ReviewerId} reviewing flag {FlagId} with status {Status}",
                reviewerId, flagId, newStatus);

            var response = await _moderationService.ReviewFlagAsync(flagId, reviewerId, newStatus, request);

            _logger.LogInformation(
                "Flag {FlagId} reviewed successfully by {ReviewerId}",
                flagId, reviewerId);

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Flag review failed for {FlagId}: {Message}",
                flagId, ex.Message);

            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Flag Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message,
                    Instance = HttpContext.Request.Path
                });
            }

            if (ex.Message.Contains("Concurrent") || ex.Message.Contains("modified"))
            {
                return Conflict(new ProblemDetails
                {
                    Type = "/errors/concurrency",
                    Title = "Concurrent Modification",
                    Status = StatusCodes.Status409Conflict,
                    Detail = ex.Message,
                    Instance = HttpContext.Request.Path
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Review Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Hide a prompt due to moderation
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="request">Hide details including moderation reason</param>
    /// <response code="200">Prompt hidden successfully</response>
    /// <response code="400">Invalid request or prompt already hidden</response>
    /// <response code="404">Prompt not found</response>
    [HttpPost("prompts/{promptId}/hide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HidePrompt(
        [FromRoute] Guid promptId,
        [FromBody] HideContentRequest request)
    {
        var moderatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized();
        }

        try
        {
            await _moderationService.HidePromptAsync(promptId, moderatorId, request);
            _logger.LogInformation("Prompt {PromptId} hidden by {ModeratorId}", promptId, moderatorId);
            return Ok(new { message = "Prompt hidden successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to hide prompt {PromptId}", promptId);
            
            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Prompt Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Hide Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Unhide a previously hidden prompt
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="request">Unhide details including notes</param>
    /// <response code="200">Prompt unhidden successfully</response>
    /// <response code="400">Invalid request or prompt not hidden</response>
    /// <response code="404">Prompt not found</response>
    [HttpPost("prompts/{promptId}/unhide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnhidePrompt(
        [FromRoute] Guid promptId,
        [FromBody] UnhideContentRequest request)
    {
        var moderatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized();
        }

        try
        {
            await _moderationService.UnhidePromptAsync(promptId, moderatorId, request);
            _logger.LogInformation("Prompt {PromptId} unhidden by {ModeratorId}", promptId, moderatorId);
            return Ok(new { message = "Prompt unhidden successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to unhide prompt {PromptId}", promptId);
            
            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Prompt Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Unhide Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Hide a comment due to moderation
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="request">Hide details including moderation reason</param>
    /// <response code="200">Comment hidden successfully</response>
    /// <response code="400">Invalid request or comment already hidden</response>
    /// <response code="404">Comment not found</response>
    [HttpPost("comments/{commentId}/hide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HideComment(
        [FromRoute] Guid commentId,
        [FromBody] HideContentRequest request)
    {
        var moderatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized();
        }

        try
        {
            await _moderationService.HideCommentAsync(commentId, moderatorId, request);
            _logger.LogInformation("Comment {CommentId} hidden by {ModeratorId}", commentId, moderatorId);
            return Ok(new { message = "Comment hidden successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to hide comment {CommentId}", commentId);
            
            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Comment Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Hide Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Unhide a previously hidden comment
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="request">Unhide details including notes</param>
    /// <response code="200">Comment unhidden successfully</response>
    /// <response code="400">Invalid request or comment not hidden</response>
    /// <response code="404">Comment not found</response>
    [HttpPost("comments/{commentId}/unhide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnhideComment(
        [FromRoute] Guid commentId,
        [FromBody] UnhideContentRequest request)
    {
        var moderatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized();
        }

        try
        {
            await _moderationService.UnhideCommentAsync(commentId, moderatorId, request);
            _logger.LogInformation("Comment {CommentId} unhidden by {ModeratorId}", commentId, moderatorId);
            return Ok(new { message = "Comment unhidden successfully" });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Failed to unhide comment {CommentId}", commentId);
            
            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Comment Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Unhide Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Get moderation analytics for a date range
    /// </summary>
    /// <param name="startDate">Start date for analytics period (UTC, default: 30 days ago)</param>
    /// <param name="endDate">End date for analytics period (UTC, default: now)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Analytics data including flag counts, trends, and moderator activity</returns>
    /// <response code="200">Analytics data returned successfully</response>
    /// <response code="400">Invalid date range parameters</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User not authorized (requires Admin or Moderator role)</response>
    [HttpGet("analytics")]
    [ProducesResponseType(typeof(ModerationAnalyticsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ModerationAnalyticsResponse>> GetAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken ct = default)
    {
        try
        {
            var moderatorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Default to last 30 days if not specified
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            // Validate date range
            if (start > end)
            {
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/invalid-date-range",
                    Title = "Invalid Date Range",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Start date must be before or equal to end date",
                    Instance = HttpContext.Request.Path
                });
            }

            // Prevent excessive date ranges (e.g., > 1 year)
            if ((end - start).TotalDays > 365)
            {
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/date-range-too-large",
                    Title = "Date Range Too Large",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Date range cannot exceed 365 days",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation(
                "Moderator {ModeratorId} requesting analytics for {StartDate} to {EndDate}",
                moderatorId,
                start,
                end);

            var analytics = await _moderationService.GetAnalyticsAsync(start, end);
            
            _logger.LogInformation(
                "Analytics retrieved successfully for moderator {ModeratorId}",
                moderatorId);

            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving moderation analytics");
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/analytics-error",
                Title = "Analytics Retrieval Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }
}
