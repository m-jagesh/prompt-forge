using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Activity feed endpoints for followed users.
/// FEATURE_026: Activity feed.
/// </summary>
[ApiController]
[Route("api/v2/feed")]
[Produces("application/json")]
[Authorize]
public class ActivityFeedController : ControllerBase
{
    private readonly IActivityFeedService _feedService;
    private readonly ILogger<ActivityFeedController> _logger;

    public ActivityFeedController(
        IActivityFeedService feedService,
        ILogger<ActivityFeedController> logger)
    {
        _feedService = feedService;
        _logger = logger;
    }

    /// <summary>
    /// Get activity feed from followed users
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 50)</param>
    /// <param name="activityType">Filter by activity type (optional)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet]
    [ProducesResponseType(typeof(ActivityFeedResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActivityFeedResult>> GetFeed(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] ActivityType? activityType = null,
        CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims",
                Instance = HttpContext.Request.Path
            });
        }

        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        try
        {
            var result = await _feedService.GetUserFeedAsync(
                userId,
                page,
                pageSize,
                activityType,
                cancellationToken);

            _logger.LogInformation(
                "User {UserId} fetched feed: {ItemCount} items, page {Page}",
                userId,
                result.Items.Count,
                page);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching feed for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to fetch activity feed",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get a user's activity history
    /// </summary>
    /// <param name="userId">User ID to get activity for</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20, max: 50)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ActivityFeedResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ActivityFeedResult>> GetUserActivity(
        string userId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        // Validate pagination parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 50) pageSize = 50;

        try
        {
            var result = await _feedService.GetUserActivityHistoryAsync(
                userId,
                page,
                pageSize,
                cancellationToken);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching activity for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to fetch user activity",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Mark activity feed as read
    /// FEATURE_026: Mark feed as read functionality.
    /// </summary>
    [HttpPost("mark-read")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> MarkAsRead(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims",
                Instance = HttpContext.Request.Path
            });
        }

        try
        {
            await _feedService.MarkFeedAsReadAsync(userId, cancellationToken);
            _logger.LogInformation("User {UserId} marked feed as read", userId);
            return Ok(new MessageResponse { Message = "Feed marked as read" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking feed as read for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to mark feed as read",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get unread activity count
    /// FEATURE_026: Unread count badge for navigation.
    /// </summary>
    [HttpGet("unread-count")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<int>> GetUnreadCount(CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims",
                Instance = HttpContext.Request.Path
            });
        }

        try
        {
            var count = await _feedService.GetUnreadCountAsync(userId, cancellationToken);
            return Ok(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting unread count for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to get unread count",
                Instance = HttpContext.Request.Path
            });
        }
    }
}
