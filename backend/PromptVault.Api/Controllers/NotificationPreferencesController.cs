using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Notifications;
using PromptVault.Domain.Entities;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API endpoints for managing user notification preferences.
/// Allows authenticated users to view and configure their email notification settings.
/// </summary>
/// <remarks>
/// Notification preferences control when and how users receive emails for various events:
/// - Comments: Notifications for new comments on their prompts
/// - Votes: Notifications for votes on their prompts
/// - Moderation: Critical moderation actions (always enabled/immediate)
/// - Digests: Periodic summaries of activity
/// - System: Important system announcements
/// 
/// Frequency options: Immediate, Daily, Weekly, Disabled (except moderation which is always Immediate)
/// </remarks>
[ApiController]
[Route("api/v2/users/me/notification-preferences")]
[Authorize]
[ApiExplorerSettings(GroupName = "v2")]
public class NotificationPreferencesController : ControllerBase
{
    private readonly INotificationPreferencesService _preferencesService;
    private readonly ILogger<NotificationPreferencesController> _logger;

    public NotificationPreferencesController(
        INotificationPreferencesService preferencesService,
        ILogger<NotificationPreferencesController> logger)
    {
        _preferencesService = preferencesService;
        _logger = logger;
    }

    /// <summary>
    /// Get the current user's notification preferences
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for the operation</param>
    /// <returns>The user's notification preferences with current settings</returns>
    /// <remarks>
    /// If the user has never configured preferences, default preferences are automatically created:
    /// - All notifications enabled except digests
    /// - Comment/vote notifications: Immediate
    /// - Moderation: Enabled + Immediate (cannot be changed)
    /// - Digests: Disabled
    /// - System notifications: Enabled
    /// 
    /// Sample response:
    /// ```json
    /// {
    ///   "userId": "user-guid",
    ///   "commentsEnabled": true,
    ///   "commentsFrequency": "Immediate",
    ///   "votesEnabled": true,
    ///   "votesFrequency": "Immediate",
    ///   "moderationEnabled": true,
    ///   "moderationFrequency": "Immediate",
    ///   "digestsEnabled": false,
    ///   "digestsFrequency": "Weekly",
    ///   "systemEnabled": true,
    ///   "unsubscribedAll": false,
    ///   "version": 1,
    ///   "updatedAt": "2025-11-09T10:30:00Z"
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Returns the user's notification preferences</response>
    /// <response code="401">User is not authenticated</response>
    [HttpGet]
    [ProducesResponseType(typeof(NotificationPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<NotificationPreferencesResponse>> GetPreferences(
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims.",
                Instance = HttpContext.Request.Path
            });
        }

        var preferences = await _preferencesService.GetUserPreferencesAsync(userId, cancellationToken);

        var response = MapToResponse(preferences);
        return Ok(response);
    }

    /// <summary>
    /// Update the current user's notification preferences
    /// </summary>
    /// <param name="request">The updated preference settings</param>
    /// <param name="cancellationToken">Cancellation token for the operation</param>
    /// <returns>The updated notification preferences</returns>
    /// <remarks>
    /// Updates the user's email notification settings. The `version` field in the request
    /// is used for optimistic concurrency control - if preferences were modified by another
    /// request, a 409 Conflict is returned.
    /// 
    /// **Business Rules:**
    /// - Moderation notifications cannot be disabled (always true/Immediate)
    /// - Valid frequencies: "Immediate", "Daily", "Weekly", "Disabled"
    /// - Digest frequencies: "Daily" or "Weekly" only
    /// - Setting `unsubscribedAll` to true disables all notifications
    /// 
    /// **Validation:**
    /// - `commentsFrequency`, `votesFrequency`: Must match ^(Immediate|Daily|Weekly|Disabled)$
    /// - `digestsFrequency`: Must match ^(Daily|Weekly)$
    /// - `version`: Required for concurrency control
    /// 
    /// Sample request:
    /// ```json
    /// {
    ///   "commentsEnabled": true,
    ///   "commentsFrequency": "Daily",
    ///   "votesEnabled": false,
    ///   "votesFrequency": "Disabled",
    ///   "digestsEnabled": true,
    ///   "digestsFrequency": "Weekly",
    ///   "systemEnabled": true,
    ///   "unsubscribedAll": false,
    ///   "version": 1
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Preferences successfully updated</response>
    /// <response code="400">Invalid request data or validation error</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="409">Preferences were modified by another request (concurrency conflict)</response>
    [HttpPut]
    [ProducesResponseType(typeof(NotificationPreferencesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<NotificationPreferencesResponse>> UpdatePreferences(
        [FromBody] UpdateNotificationPreferencesRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "User ID not found in claims.",
                Instance = HttpContext.Request.Path
            });
        }

        try
        {
            // Map request to domain entity
            var preferences = new NotificationPreferences
            {
                UserId = userId,
                CommentsEnabled = request.CommentsEnabled,
                CommentsFrequency = request.CommentsFrequency,
                VotesEnabled = request.VotesEnabled,
                VotesFrequency = request.VotesFrequency,
                ModerationEnabled = true, // Always true - enforced by service
                ModerationFrequency = "Immediate", // Always immediate - enforced by service
                DigestsEnabled = request.DigestsEnabled,
                DigestsFrequency = request.DigestsFrequency,
                SystemEnabled = request.SystemEnabled,
                UnsubscribedAll = request.UnsubscribedAll,
                Version = request.Version,
                UpdatedAt = DateTime.UtcNow
            };

            var updated = await _preferencesService.UpdateUserPreferencesAsync(
                userId,
                preferences,
                cancellationToken);

            _logger.LogInformation(
                "User {UserId} updated notification preferences",
                userId);

            var response = MapToResponse(updated);
            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("modified by another request"))
        {
            _logger.LogWarning(
                "Optimistic concurrency conflict for user {UserId}: {Message}",
                userId,
                ex.Message);

            return Conflict(new ProblemDetails
            {
                Type = "/errors/conflict",
                Title = "Conflict",
                Status = StatusCodes.Status409Conflict,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(
                ex,
                "Error updating preferences for user {UserId}",
                userId);

            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Maps domain entity to response DTO.
    /// </summary>
    private static NotificationPreferencesResponse MapToResponse(NotificationPreferences preferences)
    {
        return new NotificationPreferencesResponse
        {
            UserId = preferences.UserId,
            CommentsEnabled = preferences.CommentsEnabled,
            CommentsFrequency = preferences.CommentsFrequency,
            VotesEnabled = preferences.VotesEnabled,
            VotesFrequency = preferences.VotesFrequency,
            ModerationEnabled = preferences.ModerationEnabled,
            ModerationFrequency = preferences.ModerationFrequency,
            DigestsEnabled = preferences.DigestsEnabled,
            DigestsFrequency = preferences.DigestsFrequency,
            SystemEnabled = preferences.SystemEnabled,
            UnsubscribedAll = preferences.UnsubscribedAll,
            Version = preferences.Version,
            UpdatedAt = preferences.UpdatedAt
        };
    }
}
