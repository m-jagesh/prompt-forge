using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API endpoints for user follow system.
/// FEATURE_026: Public user profiles - Follow/unfollow operations.
/// </summary>
[ApiController]
[Route("api/v2/users")]
[Authorize]
[Produces("application/json")]
public class FollowController : ControllerBase
{
    private readonly IFollowService _followService;
    private readonly ILogger<FollowController> _logger;

    public FollowController(
        IFollowService followService,
        ILogger<FollowController> logger)
    {
        _followService = followService;
        _logger = logger;
    }

    /// <summary>
    /// Follow a user.
    /// Creates a follow relationship and updates follower counts.
    /// </summary>
    /// <param name="userId">ID of the user to follow</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <response code="204">Successfully followed the user</response>
    /// <response code="400">Invalid request (e.g., trying to follow yourself, already following)</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="404">User to follow does not exist</response>
    /// <response code="429">Rate limit exceeded (max 10 follows per minute)</response>
    [HttpPost("{userId}/follow")]
    [EnableRateLimiting("follow")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> FollowUser(
        string userId,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            _logger.LogWarning("User ID not found in claims");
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
            await _followService.FollowUserAsync(currentUserId, userId, cancellationToken);
            _logger.LogInformation("User {CurrentUserId} followed {UserId}", currentUserId, userId);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid follow operation for user {CurrentUserId} -> {UserId}",
                currentUserId, userId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error following user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while following the user",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Unfollow a user.
    /// Removes the follow relationship and updates follower counts.
    /// </summary>
    /// <param name="userId">ID of the user to unfollow</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <response code="204">Successfully unfollowed the user</response>
    /// <response code="400">Not currently following this user</response>
    /// <response code="401">User is not authenticated</response>
    [HttpDelete("{userId}/follow")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UnfollowUser(
        string userId,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            _logger.LogWarning("User ID not found in claims");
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
            await _followService.UnfollowUserAsync(currentUserId, userId, cancellationToken);
            _logger.LogInformation("User {CurrentUserId} unfollowed {UserId}", currentUserId, userId);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid unfollow operation for user {CurrentUserId} -> {UserId}",
                currentUserId, userId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unfollowing user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while unfollowing the user",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Check if the current user is following another user.
    /// </summary>
    /// <param name="userId">ID of the user to check</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <response code="200">Returns follow status</response>
    /// <response code="401">User is not authenticated</response>
    [HttpGet("{userId}/follow/status")]
    [ProducesResponseType(typeof(FollowStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<FollowStatusResponse>> GetFollowStatus(
        string userId,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(currentUserId))
        {
            _logger.LogWarning("User ID not found in claims");
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims",
                Instance = HttpContext.Request.Path
            });
        }

        var isFollowing = await _followService.IsFollowingAsync(currentUserId, userId, cancellationToken);
        return Ok(new FollowStatusResponse { IsFollowing = isFollowing });
    }
}

/// <summary>
/// Response for follow status check.
/// </summary>
public class FollowStatusResponse
{
    /// <summary>
    /// Whether the current user is following the target user.
    /// </summary>
    public bool IsFollowing { get; set; }
}
