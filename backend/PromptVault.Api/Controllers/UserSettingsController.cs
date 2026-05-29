using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;
using System.Security.Claims;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API endpoints for user settings management.
/// FEATURE_026: Public user profiles - User settings.
/// </summary>
[ApiController]
[Route("api/v2/users/me/settings")]
[Authorize]
[Produces("application/json")]
public class UserSettingsController : ControllerBase
{
    private readonly IUserSettingsService _settingsService;
    private readonly ILogger<UserSettingsController> _logger;

    public UserSettingsController(
        IUserSettingsService settingsService,
        ILogger<UserSettingsController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current user's settings.
    /// Creates default settings if they don't exist.
    /// </summary>
    /// <response code="200">Returns the user's settings</response>
    /// <response code="401">User is not authenticated</response>
    [HttpGet]
    [ProducesResponseType(typeof(UserSettingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserSettingsResponse>> GetSettings(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("User ID not found in claims");
            return Unauthorized();
        }

        var settings = await _settingsService.GetSettingsAsync(userId, cancellationToken);
        return Ok(settings);
    }

    /// <summary>
    /// Updates the current user's settings.
    /// Only updates fields that are provided (non-null).
    /// </summary>
    /// <param name="request">Settings to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <response code="204">Settings updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="401">User is not authenticated</response>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> UpdateSettings(
        [FromBody] UpdateUserSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            _logger.LogWarning("User ID not found in claims");
            return Unauthorized();
        }

        // Validate theme if provided
        if (request.Display?.Theme != null)
        {
            var validThemes = new[] { "system", "light", "dark" };
            if (!validThemes.Contains(request.Display.Theme.ToLowerInvariant()))
            {
                ModelState.AddModelError(nameof(request.Display.Theme), 
                    "Theme must be one of: system, light, dark");
                return BadRequest(ModelState);
            }
        }

        await _settingsService.UpdateSettingsAsync(userId, request, cancellationToken);
        
        _logger.LogInformation("Settings updated for user {UserId}", userId);
        return NoContent();
    }
}
