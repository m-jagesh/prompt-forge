using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API endpoints for reputation leaderboard and tiers.
/// FEATURE_026: Reputation tiers and leaderboard.
/// </summary>
[ApiController]
[Route("api/v2/reputation")]
[Produces("application/json")]
public class ReputationController : ControllerBase
{
    private readonly ILeaderboardService _leaderboardService;
    private readonly ILogger<ReputationController> _logger;

    public ReputationController(
        ILeaderboardService leaderboardService,
        ILogger<ReputationController> logger)
    {
        _leaderboardService = leaderboardService;
        _logger = logger;
    }

    /// <summary>
    /// Get the leaderboard with optional filtering
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 50, max: 100)</param>
    /// <param name="tier">Filter by reputation tier (optional)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("leaderboard")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LeaderboardResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<LeaderboardResponse>> GetLeaderboard(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? tier = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var leaderboard = await _leaderboardService.GetLeaderboardAsync(
                page,
                pageSize,
                tier,
                currentUserId,
                cancellationToken);

            _logger.LogInformation(
                "Leaderboard fetched: {Count} leaders, page {Page}, tier filter: {Tier}",
                leaderboard.Leaders.Count,
                page,
                tier ?? "none");

            return Ok(leaderboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching leaderboard");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to fetch leaderboard",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get reputation tier statistics
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("tiers")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ReputationTiersResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ReputationTiersResponse>> GetTierStatistics(
        CancellationToken cancellationToken = default)
    {
        try
        {
            var tiers = await _leaderboardService.GetTierStatisticsAsync(cancellationToken);

            _logger.LogInformation(
                "Tier statistics fetched: {TotalUsers} total users across {TierCount} tiers",
                tiers.TotalUsers,
                tiers.Tiers.Count);

            return Ok(tiers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching tier statistics");
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to fetch tier statistics",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get current user's rank on the leaderboard
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("my-rank")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> GetMyRank(CancellationToken cancellationToken = default)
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
            var rank = await _leaderboardService.GetUserRankAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} rank: {Rank}", userId, rank);

            return Ok(new { rank, userId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user rank for {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to fetch user rank",
                Instance = HttpContext.Request.Path
            });
        }
    }
}
