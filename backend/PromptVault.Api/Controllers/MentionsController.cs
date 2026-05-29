using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PromptVault.Application.Interfaces;

namespace PromptVault.Api.Controllers;

/// <summary>
/// User mention endpoints for autocomplete and mention detection.
/// FEATURE_026: User mentions in comments.
/// </summary>
[ApiController]
[Route("api/v2/mentions")]
[Produces("application/json")]
public class MentionsController : ControllerBase
{
    private readonly IUserMentionService _mentionService;
    private readonly ILogger<MentionsController> _logger;

    public MentionsController(
        IUserMentionService mentionService,
        ILogger<MentionsController> logger)
    {
        _mentionService = mentionService;
        _logger = logger;
    }

    /// <summary>
    /// Search for usernames (autocomplete for @mentions)
    /// </summary>
    /// <param name="query">Search query (min 2 characters)</param>
    /// <param name="limit">Maximum results to return (default 10, max 20)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("search")]
    [AllowAnonymous]
    [EnableRateLimiting("fixed")]
    [ProducesResponseType(typeof(UsernameSearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsernameSearchResponse>> SearchUsernames(
        [FromQuery] string query,
        [FromQuery] int limit = 10,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Query must be at least 2 characters",
                Instance = HttpContext.Request.Path
            });
        }

        if (limit < 1 || limit > 20)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Limit must be between 1 and 20",
                Instance = HttpContext.Request.Path
            });
        }

        var usernames = await _mentionService.SearchUsernamesAsync(query, limit, cancellationToken);

        return Ok(new UsernameSearchResponse
        {
            Query = query,
            Usernames = usernames,
            Count = usernames.Count
        });
    }
}

/// <summary>
/// Response for username search
/// </summary>
public class UsernameSearchResponse
{
    public string Query { get; set; } = string.Empty;
    public List<string> Usernames { get; set; } = new();
    public int Count { get; set; }
}
