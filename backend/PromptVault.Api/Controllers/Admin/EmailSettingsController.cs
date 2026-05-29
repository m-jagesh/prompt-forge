using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.EmailSettings;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin controller for managing email configuration
/// </summary>
[ApiController]
[Route("api/v2/admin/settings/email")]
[Authorize(Roles = "Admin")]
[Produces("application/json")]
public class EmailSettingsController : ControllerBase
{
    private readonly IEmailConfigurationService _configService;
    private readonly ILogger<EmailSettingsController> _logger;

    public EmailSettingsController(
        IEmailConfigurationService configService,
        ILogger<EmailSettingsController> logger)
    {
        _configService = configService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current email configuration
    /// </summary>
    /// <returns>Email configuration (password masked)</returns>
    [HttpGet]
    [ProducesResponseType(typeof(EmailConfigurationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmailConfigurationResponse>> GetConfiguration(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Admin retrieving email configuration");

        var config = await _configService.GetConfigurationAsync(cancellationToken);

        if (config == null)
        {
            return NotFound(new { message = "Email configuration not found" });
        }

        return Ok(config);
    }

    /// <summary>
    /// Updates the email configuration
    /// </summary>
    /// <param name="request">Updated email configuration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated configuration</returns>
    [HttpPut]
    [ProducesResponseType(typeof(EmailConfigurationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EmailConfigurationResponse>> UpdateConfiguration(
        [FromBody] UpdateEmailConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(new { message = "User not authenticated" });
        }

        _logger.LogInformation("Admin {UserId} updating email configuration", userId);

        try
        {
            var updated = await _configService.UpdateConfigurationAsync(request, userId, cancellationToken);

            _logger.LogInformation("Email configuration updated successfully by {UserId}", userId);

            return Ok(updated);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update email configuration");
            return BadRequest(new { message = "Failed to update email configuration", error = ex.Message });
        }
    }

    /// <summary>
    /// Tests email configuration by sending a test email
    /// </summary>
    /// <param name="request">Test email request with recipient address</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    [HttpPost("test")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> TestConfiguration(
        [FromBody] TestEmailRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Testing email configuration to {Email}", request.TestEmailAddress);

        try
        {
            var success = await _configService.TestConfigurationAsync(request.TestEmailAddress, cancellationToken);

            if (success)
            {
                _logger.LogInformation("Test email sent successfully to {Email}", request.TestEmailAddress);
                return Ok(new { message = $"Test email sent successfully to {request.TestEmailAddress}" });
            }
            else
            {
                _logger.LogWarning("Failed to send test email to {Email}", request.TestEmailAddress);
                return StatusCode(500, new { message = "Failed to send test email. Please check your configuration." });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error testing email configuration");
            return StatusCode(500, new { message = "Error testing email configuration", error = ex.Message });
        }
    }
}
