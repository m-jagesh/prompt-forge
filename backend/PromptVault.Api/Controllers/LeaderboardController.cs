using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.Insights;
using PromptVault.Contracts.Insights.Responses;
using PromptVault.Infrastructure.Persistence;
using PromptVault.Infrastructure.Services;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Public controller for power user leaderboard
/// </summary>
[ApiController]
[Route("api/v2/power-users")]
[AllowAnonymous]
[Produces("application/json")]
public class LeaderboardController : ControllerBase
{
    private readonly PowerUserService _powerUserService;
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<LeaderboardController> _logger;

    public LeaderboardController(
        PowerUserService powerUserService,
        PromptVaultDbContext context,
        ILogger<LeaderboardController> logger)
    {
        _powerUserService = powerUserService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get public leaderboard of top contributors
    /// </summary>
    /// <param name="count">Number of top users to return (default: 100, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("leaderboard")]
    [ProducesResponseType(typeof(LeaderboardResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<LeaderboardResponse>> GetLeaderboard(
        [FromQuery] int count = 100,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting public leaderboard with top {Count} users", count);

        // Cap at 100 to prevent abuse
        count = Math.Min(count, 100);

        var powerUsers = await _powerUserService.GetLeaderboardAsync(count, cancellationToken);

        // Get user details for display names (email not exposed in public API)
        var userIds = powerUsers.Select(p => p.UserId).ToList();
        var users = await _context.Auth0Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.UserName })
            .ToListAsync(cancellationToken);

        var userDict = users.ToDictionary(u => u.Id, u => u.UserName);

        var entries = powerUsers.Select((pu, index) =>
        {
            var badges = string.IsNullOrEmpty(pu.Badges)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(pu.Badges) ?? new List<string>();

            return new LeaderboardEntry
            {
                Rank = index + 1,
                UserName = userDict.TryGetValue(pu.UserId, out var userName)
                    ? userName ?? "Anonymous"
                    : "Anonymous",
                Tier = pu.Tier.ToString(),
                ContributionScore = pu.ContributionScore,
                PromptsCreated = pu.PromptsCreated,
                VotesReceived = pu.VotesReceived,
                Badges = badges
            };
        }).ToList();

        var totalPowerUsers = await _context.PowerUsers.CountAsync(cancellationToken);

        var response = new LeaderboardResponse
        {
            Entries = entries,
            TotalPowerUsers = totalPowerUsers,
            GeneratedAt = DateTime.UtcNow
        };

        return Ok(response);
    }
}
