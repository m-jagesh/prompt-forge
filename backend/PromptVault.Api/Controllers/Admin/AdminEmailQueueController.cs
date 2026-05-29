using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Notifications;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin API endpoints for email queue monitoring, history, and statistics.
/// </summary>
/// <remarks>
/// Provides comprehensive email system monitoring:
/// - Real-time queue status (pending/processing counts)
/// - Email history with filtering and pagination
/// - Delivery statistics and success/failure rates
/// - Email type tracking and patterns
/// 
/// All endpoints require Admin role.
/// </remarks>
[ApiController]
[Route("api/v2/admin/emails")]
[Authorize(Roles = "Admin")]
[ApiExplorerSettings(GroupName = "v2")]
public class AdminEmailQueueController : ControllerBase
{
    private readonly IEmailHistoryService _emailHistoryService;
    private readonly ILogger<AdminEmailQueueController> _logger;

    public AdminEmailQueueController(
        IEmailHistoryService emailHistoryService,
        ILogger<AdminEmailQueueController> logger)
    {
        _emailHistoryService = emailHistoryService ?? throw new ArgumentNullException(nameof(emailHistoryService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get current email queue status
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Real-time queue status information</returns>
    /// <remarks>
    /// Returns current state of the email queue including:
    /// - Number of pending emails waiting to be sent
    /// - Number of emails currently being processed
    /// - Number of emails scheduled for retry
    /// - Oldest pending email timestamp (indicates backlog)
    /// - Most recent email sent timestamp
    /// - Background processor running status
    /// - Breakdown by priority (Critical, High, Normal, Low)
    /// - Breakdown by email type
    /// 
    /// **Use Cases:**
    /// - Monitor queue health and detect backlogs
    /// - Verify background processor is running
    /// - Identify email types causing queue buildup
    /// - Check for stuck or delayed emails
    /// 
    /// Sample response:
    /// ```json
    /// {
    ///   "pendingCount": 45,
    ///   "processingCount": 2,
    ///   "retryCount": 8,
    ///   "oldestPendingAt": "2025-11-09T09:30:00Z",
    ///   "lastSentAt": "2025-11-09T10:15:00Z",
    ///   "processorRunning": true,
    ///   "lastProcessorRunAt": "2025-11-09T10:15:00Z",
    ///   "countsByPriority": {
    ///     "Critical": 3,
    ///     "High": 10,
    ///     "Normal": 30,
    ///     "Low": 2
    ///   },
    ///   "countsByType": {
    ///     "CommentNotification": 25,
    ///     "VoteMilestone": 15,
    ///     "WeeklyDigest": 5
    ///   }
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Returns queue status</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have Admin role</response>
    [HttpGet("queue")]
    [ProducesResponseType(typeof(EmailQueueStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EmailQueueStatusResponse>> GetQueueStatus(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Admin requesting email queue status");

        var status = await _emailHistoryService.GetQueueStatusAsync(cancellationToken);

        return Ok(status);
    }

    /// <summary>
    /// Get paginated email history with filtering
    /// </summary>
    /// <param name="status">Filter by status (Pending, Sent, Failed)</param>
    /// <param name="emailType">Filter by email template name</param>
    /// <param name="userId">Filter by recipient user ID</param>
    /// <param name="fromDate">Filter emails queued after this date (ISO 8601 format)</param>
    /// <param name="toDate">Filter emails queued before this date (ISO 8601 format)</param>
    /// <param name="skip">Number of records to skip (default: 0)</param>
    /// <param name="take">Number of records to return (default: 50, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of email history records</returns>
    /// <remarks>
    /// Returns a paginated list of all emails in the system with comprehensive filtering options.
    /// 
    /// **Filter Options:**
    /// - `status`: Pending, Sent, Failed
    /// - `emailType`: CommentNotification, WelcomeEmail, PasswordReset, etc.
    /// - `userId`: Filter by specific recipient
    /// - `fromDate`, `toDate`: Date range filter
    /// 
    /// Sample response:
    /// ```json
    /// {
    ///   "items": [
    ///     {
    ///       "id": 123,
    ///       "userId": "user-guid",
    ///       "recipientEmail": "user@example.com",
    ///       "subject": "New Comment on Your Prompt",
    ///       "emailType": "CommentNotification",
    ///       "status": "Sent",
    ///       "priority": "Normal",
    ///       "attempts": 1,
    ///       "queuedAt": "2025-11-09T10:00:00Z",
    ///       "sentAt": "2025-11-09T10:01:00Z"
    ///     }
    ///   ],
    ///   "totalCount": 1250
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Returns paginated email history</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have Admin role</response>
    [HttpGet("history")]
    [ProducesResponseType(typeof(EmailHistoryListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EmailHistoryListResponse>> GetEmailHistory(
        [FromQuery] string? status = null,
        [FromQuery] string? emailType = null,
        [FromQuery] string? userId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Admin requesting email history: Status={Status}, Type={EmailType}, Skip={Skip}, Take={Take}",
            status, emailType, skip, take);

        var (items, totalCount) = await _emailHistoryService.GetEmailHistoryAsync(
            status, emailType, userId, fromDate, toDate, skip, take, cancellationToken);

        var response = new EmailHistoryListResponse
        {
            Items = items,
            TotalCount = totalCount,
            Skip = skip,
            Take = take
        };

        return Ok(response);
    }

    /// <summary>
    /// Get email delivery statistics
    /// </summary>
    /// <param name="fromDate">Start of date range (null = all time)</param>
    /// <param name="toDate">End of date range (null = now)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Email statistics with success/failure rates</returns>
    /// <remarks>
    /// Returns comprehensive statistics about email delivery including:
    /// - Total emails queued, sent, failed, pending
    /// - Success and failure rates
    /// - Breakdown by email type
    /// - Breakdown by status
    /// - Average number of send attempts
    /// 
    /// Sample response:
    /// ```json
    /// {
    ///   "totalQueued": 10000,
    ///   "totalSent": 9500,
    ///   "totalFailed": 300,
    ///   "totalPending": 200,
    ///   "successRate": 95.00,
    ///   "failureRate": 3.00,
    ///   "countsByType": {
    ///     "CommentNotification": 5000,
    ///     "WelcomeEmail": 2000,
    ///     "PasswordReset": 1500
    ///   },
    ///   "countsByStatus": {
    ///     "Sent": 9500,
    ///     "Failed": 300,
    ///     "Pending": 200
    ///   },
    ///   "averageAttempts": 1.15
    /// }
    /// ```
    /// </remarks>
    /// <response code="200">Returns email statistics</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have Admin role</response>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(EmailStatsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<EmailStatsResponse>> GetEmailStats(
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Admin requesting email stats: FromDate={FromDate}, ToDate={ToDate}",
            fromDate, toDate);

        var stats = await _emailHistoryService.GetEmailStatsAsync(fromDate, toDate, cancellationToken);

        return Ok(stats);
    }
}

/// <summary>
/// Response wrapper for paginated email history.
/// </summary>
public record EmailHistoryListResponse
{
    /// <summary>
    /// Gets or initializes the list of email history records.
    /// </summary>
    public required List<EmailHistoryResponse> Items { get; init; }

    /// <summary>
    /// Gets or initializes the total count of records (for pagination).
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// Gets or initializes the number of records skipped.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Gets or initializes the number of records returned.
    /// </summary>
    public int Take { get; init; }
}

