using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Admin analytics and dashboard statistics endpoints.
/// Provides aggregated metrics for admin dashboard, platform analytics, and user activity.
/// </summary>
[ApiController]
[Route("api/v2/admin/analytics")]
[Authorize(Roles = "Admin,Moderator")]
[ApiExplorerSettings(GroupName = "v2")]
public class AdminAnalyticsController : ControllerBase
{
    private readonly IAdminAnalyticsService _analyticsService;
    private readonly ILogger<AdminAnalyticsController> _logger;

    public AdminAnalyticsController(
        IAdminAnalyticsService analyticsService,
        ILogger<AdminAnalyticsController> logger)
    {
        _analyticsService = analyticsService ?? throw new ArgumentNullException(nameof(analyticsService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get complete dashboard statistics for admin overview.
    /// Returns user, content, moderation, and activity metrics.
    /// </summary>
    /// <remarks>
    /// Sample response includes:
    /// - User stats: total, new (today/week/month), active, by role
    /// - Content stats: prompts, comments, votes (total, visible, hidden, new)
    /// - Moderation stats: flags (pending/resolved/dismissed), hidden content, recent actions
    /// - Activity feed: recent users, recent prompts
    /// 
    /// Response is cached for 5 minutes to improve performance.
    /// </remarks>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Dashboard statistics</returns>
    /// <response code="200">Dashboard statistics retrieved successfully</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User does not have Admin or Moderator role</response>
    [HttpGet("dashboard")]
    [ResponseCache(Duration = 300)] // Cache for 5 minutes
    [ProducesResponseType(typeof(AdminDashboardStatsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminDashboardStatsResponse>> GetDashboardStats(CancellationToken ct = default)
    {
        try
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            _logger.LogInformation("Admin/Moderator {UserId} requesting dashboard stats", userId);

            var stats = await _analyticsService.GetDashboardStatsAsync(ct);

            _logger.LogInformation(
                "Dashboard stats generated: {UserCount} users, {PromptCount} prompts, {CommentCount} comments",
                stats.Users.Total,
                stats.Content.Prompts.Total,
                stats.Content.Comments.Total);

            var response = MapToDashboardResponse(stats);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving dashboard stats");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error Retrieving Dashboard Stats",
                Detail = "An unexpected error occurred while retrieving dashboard statistics.",
                Status = StatusCodes.Status500InternalServerError,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get platform analytics with growth trends and engagement metrics.
    /// Supports date range filtering and different granularities.
    /// </summary>
    /// <remarks>
    /// Sample response includes:
    /// - Growth trends: users, prompts, comments over time
    /// - Engagement metrics: DAU, average votes/comments per prompt, views trend
    /// - Quality metrics: average rating, rating distribution, most copied prompts
    /// 
    /// Default date range is last 30 days if not specified.
    /// </remarks>
    /// <param name="startDate">Start date for analytics period (UTC, optional, default: 30 days ago)</param>
    /// <param name="endDate">End date for analytics period (UTC, optional, default: now)</param>
    /// <param name="granularity">Data granularity: day, week, or month (default: day)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Platform analytics</returns>
    /// <response code="200">Platform analytics retrieved successfully</response>
    /// <response code="400">Invalid date range or granularity</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User does not have Admin or Moderator role</response>
    [HttpGet("platform")]
    [ProducesResponseType(typeof(PlatformAnalyticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PlatformAnalyticsDto>> GetPlatformAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string granularity = "day",
        CancellationToken ct = default)
    {
        try
        {
            // Default to last 30 days if not specified
            var start = startDate ?? DateTime.UtcNow.AddDays(-30);
            var end = endDate ?? DateTime.UtcNow;

            // Validate date range
            if (start > end)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Date Range",
                    Detail = "Start date must be before end date.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext.Request.Path
                });
            }

            // Validate granularity
            if (granularity != "day" && granularity != "week" && granularity != "month")
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Granularity",
                    Detail = "Granularity must be 'day', 'week', or 'month'.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext.Request.Path
                });
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            _logger.LogInformation(
                "Admin/Moderator {UserId} requesting platform analytics: {StartDate} to {EndDate} ({Granularity})",
                userId, start, end, granularity);

            var analytics = await _analyticsService.GetPlatformAnalyticsAsync(start, end, granularity, ct);

            _logger.LogInformation(
                "Platform analytics generated: {UserDataPoints} user data points, {PromptDataPoints} prompt data points",
                analytics.Growth.Users.Count,
                analytics.Growth.Prompts.Count);

            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving platform analytics");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error Retrieving Platform Analytics",
                Detail = "An unexpected error occurred while retrieving platform analytics.",
                Status = StatusCodes.Status500InternalServerError,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get user activity analytics showing top contributors and retention metrics.
    /// </summary>
    /// <remarks>
    /// Sample response includes:
    /// - Top contributors: users with most prompts, comments, votes
    /// - Contributor stats: activity counts, average rating, total views
    /// - Retention metrics: WAU, MAU, churn rate
    /// 
    /// Results are sorted by total activity by default.
    /// </remarks>
    /// <param name="period">Time period: 7d, 30d, 90d, or all (default: 30d)</param>
    /// <param name="sortBy">Sort contributors by: activity, prompts, comments, or votes (default: activity)</param>
    /// <param name="limit">Maximum number of contributors to return (default: 50, max: 500)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>User activity analytics</returns>
    /// <response code="200">User activity analytics retrieved successfully</response>
    /// <response code="400">Invalid period, sortBy, or limit</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User does not have Admin or Moderator role</response>
    [HttpGet("users")]
    [ProducesResponseType(typeof(UserActivityAnalyticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UserActivityAnalyticsDto>> GetUserActivityAnalytics(
        [FromQuery] string period = "30d",
        [FromQuery] string sortBy = "activity",
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        try
        {
            // Validate period
            if (period != "7d" && period != "30d" && period != "90d" && period != "all")
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Period",
                    Detail = "Period must be '7d', '30d', '90d', or 'all'.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext.Request.Path
                });
            }

            // Validate sortBy
            if (sortBy != "activity" && sortBy != "prompts" && sortBy != "comments" && sortBy != "votes")
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Sort Parameter",
                    Detail = "sortBy must be 'activity', 'prompts', 'comments', or 'votes'.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext.Request.Path
                });
            }

            // Validate limit
            if (limit < 1 || limit > 500)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Limit",
                    Detail = "Limit must be between 1 and 500.",
                    Status = StatusCodes.Status400BadRequest,
                    Instance = HttpContext.Request.Path
                });
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            _logger.LogInformation(
                "Admin/Moderator {UserId} requesting user activity analytics: period={Period}, sortBy={SortBy}, limit={Limit}",
                userId, period, sortBy, limit);

            var analytics = await _analyticsService.GetUserActivityAnalyticsAsync(period, sortBy, limit, ct);

            _logger.LogInformation(
                "User activity analytics generated: {ContributorCount} contributors, WAU={Wau}, MAU={Mau}",
                analytics.TopContributors.Count,
                analytics.UserRetention.Wau,
                analytics.UserRetention.Mau);

            return Ok(analytics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user activity analytics");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error Retrieving User Activity Analytics",
                Detail = "An unexpected error occurred while retrieving user activity analytics.",
                Status = StatusCodes.Status500InternalServerError,
                Instance = HttpContext.Request.Path
            });
        }
    }

    #region Mapping Methods

    /// <summary>
    /// Maps internal DashboardStatsDto to public AdminDashboardStatsResponse contract
    /// </summary>
    private static AdminDashboardStatsResponse MapToDashboardResponse(DashboardStatsDto dto)
    {
        return new AdminDashboardStatsResponse
        {
            TotalUsers = dto.Users.Total,
            ActiveUsers = dto.Users.Total - 0, // Note: ActiveUsers calculation would need suspension count
            SuspendedUsers = 0, // TODO: Add suspended users count to DashboardStatsDto if needed
            TotalPrompts = dto.Content.Prompts.Total,
            PublicPrompts = dto.Content.Prompts.Visible,
            HiddenPrompts = dto.Content.Prompts.Hidden,
            TotalComments = dto.Content.Comments.Total,
            PendingFlags = dto.Moderation.Flags.Pending,
            ResolvedFlags = dto.Moderation.Flags.Resolved,
            TotalFlags = dto.Moderation.Flags.Total,
            NewUsersToday = dto.Users.New.Today,
            NewPromptsToday = dto.Content.Prompts.New.Today
        };
    }

    #endregion
}
