using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PromptVault.Contracts.Moderation.Requests;
using PromptVault.Contracts.Moderation.Responses;
using PromptVault.Core.Interfaces.Services;
using System.Security.Claims;

namespace PromptVault.Api.Controllers;

/// <summary>
/// User-facing endpoints for flagging content for moderation
/// </summary>
[ApiController]
[Route("api/v2/flags")]
[Authorize]
public class FlagsController : ControllerBase
{
    private readonly IModerationService _moderationService;
    private readonly ILogger<FlagsController> _logger;

    public FlagsController(
        IModerationService moderationService,
        ILogger<FlagsController> logger)
    {
        _moderationService = moderationService;
        _logger = logger;
    }

    /// <summary>
    /// Flag a prompt for moderation review
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="request">Flag submission details</param>
    /// <returns>Created flag response</returns>
    /// <response code="201">Flag created successfully</response>
    /// <response code="400">Invalid request or validation error</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="404">Prompt not found</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("prompts/{promptId}")]
    [EnableRateLimiting("FlagSubmission")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<FlagResponse>> FlagPrompt(
        [FromRoute] Guid promptId,
        [FromBody] FlagSubmissionRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("Flag prompt attempted without valid user ID");
            return Unauthorized();
        }

        try
        {
            _logger.LogInformation(
                "User {UserId} flagging prompt {PromptId} for {Reason}",
                userId, promptId, request.Reason);

            var response = await _moderationService.FlagPromptAsync(promptId, userId, request);

            _logger.LogInformation(
                "Flag {FlagId} created successfully for prompt {PromptId}",
                response.Id, promptId);

            var locationUri = Url.Action(nameof(GetFlag), new { flagId = response.Id });
            return Created(locationUri, response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Flag submission failed for prompt {PromptId}: {Message}",
                promptId, ex.Message);

            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Prompt Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message,
                    Instance = HttpContext.Request.Path
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Flag Submission Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Flag a comment for moderation review
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="request">Flag submission details</param>
    /// <returns>Created flag response</returns>
    /// <response code="201">Flag created successfully</response>
    /// <response code="400">Invalid request or validation error</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="404">Comment not found</response>
    /// <response code="429">Rate limit exceeded</response>
    [HttpPost("comments/{commentId}")]
    [EnableRateLimiting("FlagSubmission")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<FlagResponse>> FlagComment(
        [FromRoute] Guid commentId,
        [FromBody] FlagSubmissionRequest request)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("Flag comment attempted without valid user ID");
            return Unauthorized();
        }

        try
        {
            _logger.LogInformation(
                "User {UserId} flagging comment {CommentId} for {Reason}",
                userId, commentId, request.Reason);

            var response = await _moderationService.FlagCommentAsync(commentId, userId, request);

            _logger.LogInformation(
                "Flag {FlagId} created successfully for comment {CommentId}",
                response.Id, commentId);

            var locationUri = Url.Action(nameof(GetFlag), new { flagId = response.Id });
            return Created(locationUri, response);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(
                ex,
                "Flag submission failed for comment {CommentId}: {Message}",
                commentId, ex.Message);

            if (ex.Message.Contains("not found"))
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Comment Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = ex.Message,
                    Instance = HttpContext.Request.Path
                });
            }

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Flag Submission Failed",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get a specific moderation flag by ID
    /// </summary>
    /// <param name="flagId">Flag identifier</param>
    /// <returns>Flag details</returns>
    /// <response code="200">Flag details returned</response>
    /// <response code="401">User not authenticated</response>
    /// <response code="403">User not authorized to view this flag</response>
    /// <response code="404">Flag not found</response>
    [HttpGet("{flagId}")]
    [ProducesResponseType(typeof(FlagResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FlagResponse>> GetFlag([FromRoute] string flagId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var isAdmin = User.IsInRole("Admin") || User.IsInRole("Moderator");

        _logger.LogDebug("User {UserId} requesting flag {FlagId}", userId, flagId);

        var flag = await _moderationService.GetFlagByIdAsync(flagId, userId, isAdmin);

        if (flag == null)
        {
            _logger.LogWarning("Flag {FlagId} not found or user {UserId} not authorized", flagId, userId);
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Flag Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Flag {flagId} not found or you are not authorized to view it",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(flag);
    }
}
