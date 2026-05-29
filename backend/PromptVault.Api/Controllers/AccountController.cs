using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Account.Requests;
using PromptVault.Contracts.Account.Responses;
using PromptVault.Contracts.Common.Responses;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Account management endpoints
/// FEATURE_026: Account deletion workflow
/// </summary>
[ApiController]
[Route("api/v2/account")]
[Produces("application/json")]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly IAccountDeletionService _accountDeletionService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        IAccountDeletionService accountDeletionService,
        ILogger<AccountController> logger)
    {
        _accountDeletionService = accountDeletionService;
        _logger = logger;
    }

    /// <summary>
    /// Delete user account (soft delete with 30-day grace period)
    /// AUTH_MIGRATION: Password no longer required for Auth0 users
    /// </summary>
    /// <param name="request">Deletion request with optional reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpPost("delete")]
    [ProducesResponseType(typeof(AccountDeletionStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDeletionStatusResponse>> DeleteAccount(
        [FromBody] DeleteAccountRequest request,
        CancellationToken cancellationToken = default)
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
            var success = await _accountDeletionService.DeleteAccountAsync(
                userId,
                request.Reason,
                cancellationToken);

            if (!success)
            {
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/validation",
                    Title = "Invalid Operation",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Account not found or already deleted",
                    Instance = HttpContext.Request.Path
                });
            }

            var daysRemaining = await _accountDeletionService.GetDaysUntilPermanentDeletionAsync(userId, cancellationToken);

            _logger.LogInformation("User {UserId} successfully marked account for deletion", userId);

            return Ok(new AccountDeletionStatusResponse
            {
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow,
                DaysRemaining = daysRemaining,
                Message = $"Your account has been scheduled for deletion. You have {daysRemaining} days to restore it."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting account for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to delete account",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Restore a deleted account (within 30-day grace period)
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpPost("restore")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RestoreAccount(CancellationToken cancellationToken = default)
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
            var success = await _accountDeletionService.RestoreAccountAsync(userId, cancellationToken);

            if (!success)
            {
                return BadRequest(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Account Not Found",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Account not found, not deleted, or outside 30-day grace period",
                    Instance = HttpContext.Request.Path
                });
            }

            _logger.LogInformation("User {UserId} successfully restored account", userId);

            return Ok(new MessageResponse { Message = "Your account has been successfully restored" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring account for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to restore account",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Get account deletion status
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    [HttpGet("deletion-status")]
    [ProducesResponseType(typeof(AccountDeletionStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AccountDeletionStatusResponse>> GetDeletionStatus(
        CancellationToken cancellationToken = default)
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
            var daysRemaining = await _accountDeletionService.GetDaysUntilPermanentDeletionAsync(userId, cancellationToken);

            var response = new AccountDeletionStatusResponse
            {
                IsDeleted = daysRemaining.HasValue,
                DaysRemaining = daysRemaining
            };

            if (daysRemaining.HasValue)
            {
                response.Message = $"Your account is scheduled for deletion. {daysRemaining} days remaining to restore.";
            }
            else
            {
                response.Message = "Account is active";
            }

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting deletion status for user {UserId}", userId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "Failed to get deletion status",
                Instance = HttpContext.Request.Path
            });
        }
    }
}
