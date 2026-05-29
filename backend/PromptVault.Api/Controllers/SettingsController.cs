using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Infrastructure.Services;
using static PromptVault.Infrastructure.Services.SettingsService;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for managing site settings and feature flags (Admin only)
/// </summary>
[ApiController]
[Route("api/v2/admin/settings")]
[Authorize(Roles = "Admin")]
public class SettingsController : ControllerBase
{
    private readonly SettingsService _settingsService;
    private readonly ILogger<SettingsController> _logger;

    public SettingsController(
        SettingsService settingsService,
        ILogger<SettingsController> logger)
    {
        _settingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region Site Settings

    /// <summary>
    /// Get all site settings, optionally filtered by category
    /// </summary>
    /// <param name="category">Optional category filter (general, email, maintenance, content_policy)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>All settings matching the filter</returns>
    [HttpGet]
    [ProducesResponseType(typeof(SiteSettingsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<SiteSettingsResponse>> GetAllSettings(
        [FromQuery] string? category = null,
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation(
            "Admin {AdminId} retrieving settings (category={Category})",
            adminId,
            category ?? "all");

        var response = await _settingsService.GetAllSettingsAsync(category, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Get a specific setting by key
    /// </summary>
    /// <param name="key">Setting key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Setting details</returns>
    [HttpGet("{key}")]
    [ProducesResponseType(typeof(SiteSettingResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SiteSettingResponse>> GetSetting(
        string key,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _settingsService.GetSettingByKeyAsync(key, cancellationToken);
            return Ok(response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Update a setting value
    /// </summary>
    /// <param name="key">Setting key to update</param>
    /// <param name="request">New value</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated setting</returns>
    [HttpPut("{key}")]
    [ProducesResponseType(typeof(SiteSettingResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<SiteSettingResponse>> UpdateSetting(
        string key,
        [FromBody] UpdateSiteSettingRequest request,
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminId))
        {
            return Unauthorized();
        }

        try
        {
            var response = await _settingsService.UpdateSettingAsync(key, request, adminId, cancellationToken);
            return Ok(response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (ValidationException ex)
        {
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
    /// Create a new setting
    /// </summary>
    /// <param name="request">Setting details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created setting</returns>
    [HttpPost]
    [ProducesResponseType(typeof(SiteSettingResponse), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<SiteSettingResponse>> CreateSetting(
        [FromBody] CreateSiteSettingRequest request,
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminId))
        {
            return Unauthorized();
        }

        try
        {
            var response = await _settingsService.CreateSettingAsync(request, adminId, cancellationToken);
            var locationUri = Url.Action(nameof(GetSetting), new { key = response.Key });
            return Created(locationUri, response);
        }
        catch (ValidationException ex)
        {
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
    /// Delete a setting by key
    /// </summary>
    /// <param name="key">Setting key to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    [HttpDelete("{key}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeleteSetting(
        string key,
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("Admin {AdminId} deleting setting {Key}", adminId, key);

        try
        {
            await _settingsService.DeleteSettingAsync(key, cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    #endregion

    #region Feature Flags

    /// <summary>
    /// Get all feature flags
    /// </summary>
    /// <returns>All feature flags</returns>
    [HttpGet("~/api/v2/admin/feature-flags")]
    [ProducesResponseType(typeof(FeatureFlagsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<FeatureFlagsResponse>> GetAllFeatureFlags(
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation("Admin {AdminId} retrieving feature flags", adminId);

        var response = await _settingsService.GetAllFeatureFlagsAsync(cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Get a specific feature flag by key
    /// </summary>
    /// <param name="key">Feature flag key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Feature flag details</returns>
    [HttpGet("~/api/v2/admin/feature-flags/{key}")]
    [ProducesResponseType(typeof(FeatureFlagResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<FeatureFlagResponse>> GetFeatureFlag(
        string key,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _settingsService.GetFeatureFlagByKeyAsync(key, cancellationToken);
            return Ok(response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Toggle a feature flag
    /// </summary>
    /// <param name="key">Feature flag key</param>
    /// <param name="request">New enabled state</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated feature flag</returns>
    [HttpPut("~/api/v2/admin/feature-flags/{key}")]
    [ProducesResponseType(typeof(FeatureFlagResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<FeatureFlagResponse>> UpdateFeatureFlag(
        string key,
        [FromBody] UpdateFeatureFlagRequest request,
        CancellationToken cancellationToken = default)
    {
        var adminId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(adminId))
        {
            return Unauthorized();
        }

        try
        {
            var response = await _settingsService.UpdateFeatureFlagAsync(key, request, adminId, cancellationToken);
            return Ok(response);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    #endregion
}
