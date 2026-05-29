using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Admin endpoints for moderator analytics and management
/// </summary>
[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v2/admin/moderators")]
[ApiExplorerSettings(GroupName = "v2")]
[Produces("application/json")]
public class AdminModeratorsController : ControllerBase
{
    private readonly IModeratorAnalyticsService _analyticsService;
    private readonly ILogger<AdminModeratorsController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminModeratorsController"/> class
    /// </summary>
    /// <param name="analyticsService">The moderator analytics service</param>
    /// <param name="logger">The logger instance</param>
    public AdminModeratorsController(
        IModeratorAnalyticsService analyticsService,
        ILogger<AdminModeratorsController> logger)
    {
        _analyticsService = analyticsService;
        _logger = logger;
    }

    /// <summary>
    /// Get aggregate moderator statistics
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Dashboard statistics including total moderators, flags reviewed, response time, and top performer</returns>
    /// <response code="200">Returns the moderator statistics</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User is not an admin</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ModeratorDashboardStatsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ModeratorDashboardStatsResponse>> GetStats(CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Admin retrieving moderator statistics");
            var stats = await _analyticsService.GetModeratorStatsAsync(cancellationToken);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving moderator statistics");
            return Problem(
                title: "Error retrieving statistics",
                detail: "An error occurred while calculating moderator statistics",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }

    /// <summary>
    /// Get list of all moderators with activity metrics
    /// </summary>
    /// <param name="search">Optional search filter by name or email</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of moderators with their activity counts from the last 30 days</returns>
    /// <response code="200">Returns the list of moderators</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User is not an admin</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet]
    [ProducesResponseType(typeof(ModeratorListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ModeratorListResponse>> GetModerators(
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Admin retrieving moderator list with search term: {SearchTerm}", search ?? "none");
            var result = await _analyticsService.GetAllModeratorsAsync(search, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving moderator list");
            return Problem(
                title: "Error retrieving moderators",
                detail: "An error occurred while fetching the moderator list",
                statusCode: StatusCodes.Status500InternalServerError
            );
        }
    }
}
