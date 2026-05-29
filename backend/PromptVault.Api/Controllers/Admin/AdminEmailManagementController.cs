using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Domain.Entities;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin API endpoints for email management (manual operations).
/// </summary>
[ApiController]
[Route("api/v2/admin/emails")]
[Authorize(Roles = "Admin")]
[ApiExplorerSettings(GroupName = "v2")]
public class AdminEmailManagementController : ControllerBase
{
    private readonly PromptVaultDbContext _context;
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly ILogger<AdminEmailManagementController> _logger;

    public AdminEmailManagementController(
        PromptVaultDbContext context,
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        ILogger<AdminEmailManagementController> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Manually queue a welcome email for a user
    /// </summary>
    /// <param name="userId">User ID to send welcome email to</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    /// <remarks>
    /// Use this endpoint to manually send a welcome email to a user.
    /// This is useful if the automatic welcome email failed during registration.
    /// 
    /// **Use Cases:**
    /// - Resend welcome email after registration failure
    /// - Send welcome email to users migrated from another system
    /// 
    /// Sample request:
    /// ```
    /// POST /api/v2/admin/emails/send-welcome/8a81a7e2-4f3e-4995-9d67-4706c4dd5183
    /// ```
    /// </remarks>
    /// <response code="200">Email queued successfully</response>
    /// <response code="404">User not found</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have Admin role</response>
    [HttpPost("send-welcome/{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult> SendWelcomeEmail(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Admin requesting to send welcome email to user {UserId}", userId);

        // Find the user
        var user = await _context.Auth0Users
            .Where(u => u.Id == userId.ToString())
            .Select(u => new { u.Id, u.Email, u.UserName, u.DisplayName })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "User not found",
                Detail = $"User with ID {userId} does not exist",
                Status = StatusCodes.Status404NotFound
            });
        }

        if (string.IsNullOrEmpty(user.Email))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "User has no email",
                Detail = "Cannot send email to user without email address",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Prepare template model
        var model = new WelcomeEmailModel
        {
            UserName = user.DisplayName ?? user.UserName ?? "User",
            ExploreUrl = "https://promptvault.com/prompts",
            HelpUrl = "https://promptvault.com/help"
        };

        // Render email template
        var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
            "Welcome",
            model,
            cancellationToken);

        // Queue email
        var message = new EmailMessage
        {
            To = user.Email,
            Subject = "Welcome to PromptVault! 🎉",
            BodyHtml = htmlBody,
            BodyText = textBody,
            TemplateName = "Welcome",
            IsHighPriority = true
        };

        var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

        if (queueId == null)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Email not queued",
                Detail = "Email was not queued (duplicate or rate limit exceeded)",
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation(
            "Welcome email queued successfully for user {UserId} ({Email}) with queue ID {QueueId}",
            userId,
            user.Email,
            queueId);

        return Ok(new
        {
            message = "Welcome email queued successfully",
            userId = userId,
            email = user.Email,
            emailId = queueId
        });
    }

    /// <summary>
    /// Retry a failed email
    /// </summary>
    /// <param name="emailId">Email ID to retry</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success response</returns>
    /// <remarks>
    /// Resets a failed email back to Pending status so it will be retried by the processor.
    /// </remarks>
    /// <response code="200">Email reset to pending</response>
    /// <response code="404">Email not found</response>
    /// <response code="400">Email is not in failed status</response>
    [HttpPost("retry/{emailId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> RetryEmail(
        string emailId,
        CancellationToken cancellationToken = default)
    {
        var email = await _context.EmailQueue.FindAsync(new object[] { emailId }, cancellationToken);

        if (email == null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Email not found",
                Detail = $"Email with ID {emailId} does not exist",
                Status = StatusCodes.Status404NotFound
            });
        }

        if (email.Status != EmailQueueStatus.Failed)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Email is not in failed status",
                Detail = $"Email status is '{email.Status}'. Only failed emails can be retried.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Reset to pending using raw SQL
        await _context.Database.ExecuteSqlRawAsync(@"
            UPDATE EmailQueue
            SET Status = 0, ScheduledFor = {0}
            WHERE Id = {1}",
            DateTime.UtcNow,
            emailId
        );

        _logger.LogInformation("Email {EmailId} reset to pending for retry", emailId);

        return Ok(new
        {
            message = "Email reset to pending status",
            emailId = emailId
        });
    }
}
