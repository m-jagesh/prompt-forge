using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.Admin.Requests;
using PromptVault.Contracts.Admin.Responses;
using PromptVault.Core.Interfaces.Services;
using PromptVault.Infrastructure.Persistence;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;

namespace PromptVault.Api.Controllers;


/// <summary>
/// Controller for moderation operations (Admin and Moderator access)
/// Legacy v2 controller - being phased out in favor of AdminModerationController
/// </summary>
[ApiController]
[Route("api/v2/admin/moderation-legacy")]
[Authorize(Roles = "Admin,Moderator")]
public class ModerationController : ControllerBase
{
    private readonly PromptVaultDbContext _context;
    private readonly IModerationService _moderationService;
    private readonly IModerationEnhancementService _moderationEnhancement;
    private readonly ILogger<ModerationController> _logger;

    public ModerationController(
        PromptVaultDbContext context, 
        IModerationService moderationService,
        IModerationEnhancementService moderationEnhancement,
        ILogger<ModerationController> logger)
    {
        _context = context;
        _moderationService = moderationService;
        _moderationEnhancement = moderationEnhancement;
        _logger = logger;
    }

    /// <summary>
    /// Get moderation queue with filtering and pagination
    /// </summary>
    /// <param name="status">Filter by status: All, Visible, Hidden (default: All)</param>
    /// <param name="search">Search in title and content</param>
    /// <param name="page">Page number (1-based, default: 1)</param>
    /// <param name="pageSize">Items per page (default: 20, max: 100)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of prompts in moderation queue</returns>
    [HttpGet("queue")]
    [ProducesResponseType(typeof(List<AdminPromptQueueItemResponse>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<List<AdminPromptQueueItemResponse>>> GetModerationQueue(
        [FromQuery] string status = "All",
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default
    )
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        _logger.LogInformation(
            "Moderator {ModeratorId} accessing moderation queue with status={Status}, search={Search}, page={Page}, pageSize={PageSize}",
            moderatorId,
            status,
            search,
            page,
            pageSize
        );

        // Validate and normalize parameters
        if (page < 1)
            page = 1;
        if (pageSize < 1)
            pageSize = 20;
        if (pageSize > 100)
            pageSize = 100;

        var query = _context.Prompts.AsNoTracking();

        // Apply status filter
        if (status.Equals("Hidden", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => p.ModerationInfo.IsHidden);
        }
        else if (status.Equals("Visible", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(p => !p.ModerationInfo.IsHidden);
        }
        // "All" shows everything

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p =>
                p.Title.Value.ToLower().Contains(searchLower)
                || p.PromptText.Value.ToLower().Contains(searchLower)
            );
        }

        // Order by most recent first
        query = query.OrderByDescending(p => p.CreatedAt);

        // Apply pagination
        var prompts = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new AdminPromptQueueItemResponse
            {
                PromptId = p.Id.Value,
                Title = p.Title.Value,
                ContentPreview =
                    p.PromptText.Value.Length > 200
                        ? p.PromptText.Value.Substring(0, 200) + "..."
                        : p.PromptText.Value,
                Status = p.ModerationInfo.IsHidden ? "Hidden" : "Visible",
                FlagCount = 0, // Placeholder for future flagging system
                AuthorName = p.Ownership.OwnerName ?? "Anonymous",
                Upvotes = 0, // Vote counts need to be calculated separately
                Downvotes = 0, // Vote counts need to be calculated separately
                ViewCount = p.ViewCount,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                HideReason = p.ModerationInfo.ModerationReason,
                HiddenBy = p.ModerationInfo.ModeratedByUserId,
                HiddenAt = p.ModerationInfo.ModeratedAt,
            })
            .ToListAsync(cancellationToken);

        _logger.LogInformation(
            "Returned {Count} prompts for moderation queue page {Page}",
            prompts.Count,
            page
        );

        return Ok(prompts);
    }

    /// <summary>
    /// Hide a prompt with a reason
    /// </summary>
    /// <param name="promptId">ID of the prompt to hide</param>
    /// <param name="request">Hide request with reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Moderation action response</returns>
    [HttpPost("/api/v2/admin/prompts/{promptId:guid}/hide")]
    [ProducesResponseType(typeof(ModerationActionResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ModerationActionResponse>> HidePrompt(
        Guid promptId,
        [FromBody] HidePromptRequest request,
        CancellationToken cancellationToken = default
    )
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(moderatorId))
        {
            _logger.LogWarning("HidePrompt called without valid user ID in claims");
            return Unauthorized(
                new ProblemDetails
                {
                    Title = "Unauthorized",
                    Detail = "User ID not found in authentication token",
                    Status = 401,
                }
            );
        }

        _logger.LogInformation(
            "Moderator {ModeratorId} attempting to hide prompt {PromptId} with reason: {Reason}",
            moderatorId,
            promptId,
            request.Reason
        );

        // Find the prompt
        var promptIdValue = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
        var prompt = await _context.Prompts.FindAsync(promptIdValue);
        if (prompt == null)
        {
            _logger.LogWarning("Prompt {PromptId} not found for hiding", promptId);
            return NotFound(
                new ProblemDetails
                {
                    Title = "Prompt Not Found",
                    Detail = $"Prompt with ID {promptId} does not exist",
                    Status = 404,
                }
            );
        }

        // Check if already hidden
        if (prompt.ModerationInfo.IsHidden)
        {
            _logger.LogInformation("Prompt {PromptId} is already hidden", promptId);
            return BadRequest(
                new ProblemDetails
                {
                    Title = "Prompt Already Hidden",
                    Detail = "This prompt is already hidden",
                    Status = 400,
                }
            );
        }

        // Hide the prompt using DDD aggregate method
        prompt.Hide(moderatorId, request.Reason);

        await _context.SaveChangesAsync();

        // Create audit event
        var auditEvent = new AuditEvent
        {
            EventType = "PromptHidden",
            UserId = moderatorId,
            OccurredAt = DateTime.UtcNow,
            Metadata = System.Text.Json.JsonSerializer.Serialize( // Phase 3: Fixed property name
                new
                {
                    PromptId = promptId,
                    Reason = request.Reason,
                    PromptTitle = prompt.Title.Value,
                }
            ),
        };
        _context.AuditEvents.Add(auditEvent);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Prompt {PromptId} hidden by moderator {ModeratorId}",
            promptId,
            moderatorId
        );

        var response = new ModerationActionResponse
        {
            Success = true,
            PromptId = promptId,
            Action = "Hide",
            ModeratorId = moderatorId,
            Timestamp = DateTime.UtcNow,
            Reason = request.Reason,
        };

        return Ok(response);
    }

    /// <summary>
    /// Unhide a prompt
    /// </summary>
    /// <param name="promptId">ID of the prompt to unhide</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Moderation action response</returns>
    [HttpPost("/api/v2/admin/prompts/{promptId:guid}/unhide")]
    [ProducesResponseType(typeof(ModerationActionResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ModerationActionResponse>> UnhidePrompt(
        Guid promptId,
        CancellationToken cancellationToken = default)
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(moderatorId))
        {
            _logger.LogWarning("UnhidePrompt called without valid user ID in claims");
            return Unauthorized(
                new ProblemDetails
                {
                    Title = "Unauthorized",
                    Detail = "User ID not found in authentication token",
                    Status = 401,
                }
            );
        }

        _logger.LogInformation(
            "Moderator {ModeratorId} attempting to unhide prompt {PromptId}",
            moderatorId,
            promptId
        );

        // Find the prompt
        var promptIdValue = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
        var prompt = await _context.Prompts.FindAsync(promptIdValue);
        if (prompt == null)
        {
            _logger.LogWarning("Prompt {PromptId} not found for unhiding", promptId);
            return NotFound(
                new ProblemDetails
                {
                    Title = "Prompt Not Found",
                    Detail = $"Prompt with ID {promptId} does not exist",
                    Status = 404,
                }
            );
        }

        // Check if already visible
        if (!prompt.ModerationInfo.IsHidden)
        {
            _logger.LogInformation("Prompt {PromptId} is already visible", promptId);
            return BadRequest(
                new ProblemDetails
                {
                    Title = "Prompt Already Visible",
                    Detail = "This prompt is already visible (not hidden)",
                    Status = 400,
                }
            );
        }

        // Store previous reason for audit log
        var previousReason = prompt.ModerationInfo.ModerationReason;

        // Unhide the prompt using DDD aggregate method
        prompt.Unhide(moderatorId);

        await _context.SaveChangesAsync();

        // Create audit event
        var auditEvent = new AuditEvent
        {
            EventType = "PromptUnhidden",
            UserId = moderatorId,
            OccurredAt = DateTime.UtcNow,
            Metadata = System.Text.Json.JsonSerializer.Serialize( // Phase 3: Fixed property name
                new
                {
                    PromptId = promptId,
                    PreviousReason = previousReason,
                    PromptTitle = prompt.Title.Value,
                }
            ),
        };
        _context.AuditEvents.Add(auditEvent);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Prompt {PromptId} unhidden by moderator {ModeratorId}",
            promptId,
            moderatorId
        );

        var response = new ModerationActionResponse
        {
            Success = true,
            PromptId = promptId,
            Action = "Unhide",
            ModeratorId = moderatorId,
            Timestamp = DateTime.UtcNow,
            Reason = null,
        };

        return Ok(response);
    }

    /// <summary>
    /// Get moderation analytics for a date range
    /// </summary>
    /// <param name="startDate">Start date for analytics period (UTC, default: 30 days ago)</param>
    /// <param name="endDate">End date for analytics period (UTC, default: now)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Analytics data including flag counts, trends, and moderator activity</returns>
    [HttpGet("analytics")]
    [ProducesResponseType(typeof(Contracts.Moderation.Responses.ModerationAnalyticsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<Contracts.Moderation.Responses.ModerationAnalyticsResponse>> GetAnalytics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        // Default to last 30 days if not specified
        var start = startDate ?? DateTime.UtcNow.AddDays(-30);
        var end = endDate ?? DateTime.UtcNow;

        _logger.LogInformation(
            "Moderator {ModeratorId} requesting analytics for {StartDate} to {EndDate}",
            moderatorId,
            start,
            end);

        var analytics = await _moderationService.GetAnalyticsAsync(start, end);
        
        return Ok(analytics);
    }

    /// <summary>
    /// Get unified moderation feed combining flags, hidden content, and recent actions (Admin Dashboard v2)
    /// </summary>
    /// <param name="query">Filter and pagination parameters</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Unified feed with items, pagination, and summary</returns>
    /// <response code="200">Returns unified moderation feed</response>
    /// <response code="400">Invalid query parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin/moderator role</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpGet("feed")]
    [ProducesResponseType(typeof(UnifiedModerationFeedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UnifiedModerationFeedDto>> GetUnifiedFeed(
        [FromQuery] UnifiedModerationFeedQuery query,
        CancellationToken ct = default)
    {
        try
        {
            // Validate query
            if (query.Page < 1)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page number",
                    Detail = "Page must be greater than 0",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (query.PageSize < 1 || query.PageSize > 200)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page size",
                    Detail = "Page size must be between 1 and 200",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            _logger.LogInformation(
                "Moderator {ModeratorId} accessing unified feed: type={Type}, status={Status}, contentType={ContentType}",
                moderatorId, query.Type, query.Status, query.ContentType);

            var result = await _moderationEnhancement.GetUnifiedFeedAsync(query, ct);

            _logger.LogInformation(
                "Unified feed returned {Count} items for moderator {ModeratorId}",
                result.Items.Count, moderatorId);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting unified moderation feed");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error getting unified feed",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Perform bulk moderation action on multiple flags (Admin Dashboard v2)
    /// </summary>
    /// <param name="command">Bulk operation command with flag IDs and action</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result with success/failure counts and details</returns>
    /// <response code="200">Bulk operation completed (check result for individual failures)</response>
    /// <response code="400">Invalid command parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin/moderator role</response>
    /// <response code="500">Internal server error occurred</response>
    [HttpPost("bulk")]
    [ProducesResponseType(typeof(BulkModerationResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BulkModerationResultDto>> BulkModerate(
        [FromBody] BulkModerationCommand command,
        CancellationToken ct = default)
    {
        try
        {
            // Validate command
            if (command.FlagIds == null || command.FlagIds.Count == 0)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid command",
                    Detail = "Flag IDs are required",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (command.FlagIds.Count > 100)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Too many flags",
                    Detail = "Cannot process more than 100 flags at once",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (string.IsNullOrWhiteSpace(command.Action))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid action",
                    Detail = "Action is required (resolve, dismiss, hide_content)",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var validActions = new[] { "resolve", "dismiss", "hide_content" };
            if (!validActions.Contains(command.Action.ToLower()))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid action",
                    Detail = $"Action must be one of: {string.Join(", ", validActions)}",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown";
            _logger.LogInformation(
                "Moderator {ModeratorId} initiating bulk moderation: action={Action}, count={Count}",
                moderatorId, command.Action, command.FlagIds.Count);

            var result = await _moderationEnhancement.BulkModerateAsync(command, moderatorId, ct);

            _logger.LogInformation(
                "Bulk moderation completed: {SuccessCount} succeeded, {FailedCount} failed in {ProcessingTimeMs}ms",
                result.SuccessCount, result.FailedCount, result.ProcessingTimeMs);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error performing bulk moderation");
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "Error performing bulk moderation",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }

    /// <summary>
    /// Bulk hide multiple prompts (Admin/Moderator access)
    /// </summary>
    /// <param name="request">Bulk hide request with prompt IDs and reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bulk operation result</returns>
    /// <response code="200">Bulk hide operation completed</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin/moderator role</response>
    [HttpPost("/api/v2/admin/prompts/bulk-hide")]
    [ProducesResponseType(typeof(BulkPromptOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BulkPromptOperationResponse>> BulkHidePrompts(
        [FromBody] BulkHidePromptsRequest request,
        CancellationToken cancellationToken = default)
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Unauthorized",
                Detail = "User ID not found in authentication token",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        // Validate request
        if (request.PromptIds == null || request.PromptIds.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "Prompt IDs are required",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (request.PromptIds.Count > 100)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Too many prompts",
                Detail = "Cannot hide more than 100 prompts at once",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Reason required",
                Detail = "A reason must be provided for hiding prompts",
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation(
            "Moderator {ModeratorId} initiating bulk hide for {Count} prompts with reason: {Reason}",
            moderatorId, request.PromptIds.Count, request.Reason);

        var stopwatch = Stopwatch.StartNew();
        var successfulIds = new List<Guid>();
        var errors = new List<BulkOperationError>();

        foreach (var promptId in request.PromptIds)
        {
            try
            {
                var promptIdValue = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
                var prompt = await _context.Prompts.FindAsync(promptIdValue);

                if (prompt == null)
                {
                    errors.Add(new BulkOperationError
                    {
                        PromptId = promptId,
                        Error = "Prompt not found"
                    });
                    continue;
                }

                if (prompt.ModerationInfo.IsHidden)
                {
                    errors.Add(new BulkOperationError
                    {
                        PromptId = promptId,
                        Error = "Prompt is already hidden"
                    });
                    continue;
                }

                // Hide the prompt
                prompt.Hide(moderatorId, request.Reason);
                await _context.SaveChangesAsync();

                // Create audit event
                var auditEvent = new AuditEvent
                {
                    EventType = "PromptBulkHidden",
                    UserId = moderatorId,
                    OccurredAt = DateTime.UtcNow,
                    Metadata = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        PromptId = promptId,
                        Reason = request.Reason,
                        PromptTitle = prompt.Title.Value,
                        BulkOperation = true
                    })
                };
                _context.AuditEvents.Add(auditEvent);
                await _context.SaveChangesAsync();

                successfulIds.Add(promptId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error hiding prompt {PromptId} in bulk operation", promptId);
                errors.Add(new BulkOperationError
                {
                    PromptId = promptId,
                    Error = $"Error: {ex.Message}"
                });
            }
        }

        stopwatch.Stop();

        var response = new BulkPromptOperationResponse
        {
            SuccessCount = successfulIds.Count,
            FailedCount = errors.Count,
            TotalRequested = request.PromptIds.Count,
            SuccessfulIds = successfulIds,
            Errors = errors,
            ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
            ModeratorId = moderatorId,
            Action = "Hide",
            CompletedAt = DateTime.UtcNow
        };

        _logger.LogInformation(
            "Bulk hide completed: {SuccessCount} succeeded, {FailedCount} failed in {ProcessingTimeMs}ms",
            response.SuccessCount, response.FailedCount, response.ProcessingTimeMs);

        return Ok(response);
    }

    /// <summary>
    /// Bulk unhide multiple prompts (Admin/Moderator access)
    /// </summary>
    /// <param name="request">Bulk unhide request with prompt IDs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Bulk operation result</returns>
    /// <response code="200">Bulk unhide operation completed</response>
    /// <response code="400">Invalid request parameters</response>
    /// <response code="401">User is not authenticated</response>
    /// <response code="403">User does not have admin/moderator role</response>
    [HttpPost("/api/v2/admin/prompts/bulk-unhide")]
    [ProducesResponseType(typeof(BulkPromptOperationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BulkPromptOperationResponse>> BulkUnhidePrompts(
        [FromBody] BulkUnhidePromptsRequest request,
        CancellationToken cancellationToken = default)
    {
        var moderatorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(moderatorId))
        {
            return Unauthorized(new ProblemDetails
            {
                Title = "Unauthorized",
                Detail = "User ID not found in authentication token",
                Status = StatusCodes.Status401Unauthorized
            });
        }

        // Validate request
        if (request.PromptIds == null || request.PromptIds.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid request",
                Detail = "Prompt IDs are required",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (request.PromptIds.Count > 100)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Too many prompts",
                Detail = "Cannot unhide more than 100 prompts at once",
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation(
            "Moderator {ModeratorId} initiating bulk unhide for {Count} prompts",
            moderatorId, request.PromptIds.Count);

        var stopwatch = Stopwatch.StartNew();
        var successfulIds = new List<Guid>();
        var errors = new List<BulkOperationError>();

        foreach (var promptId in request.PromptIds)
        {
            try
            {
                var promptIdValue = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
                var prompt = await _context.Prompts.FindAsync(promptIdValue);

                if (prompt == null)
                {
                    errors.Add(new BulkOperationError
                    {
                        PromptId = promptId,
                        Error = "Prompt not found"
                    });
                    continue;
                }

                if (!prompt.ModerationInfo.IsHidden)
                {
                    errors.Add(new BulkOperationError
                    {
                        PromptId = promptId,
                        Error = "Prompt is not hidden"
                    });
                    continue;
                }

                var previousReason = prompt.ModerationInfo.ModerationReason;

                // Unhide the prompt
                prompt.Unhide(moderatorId);
                await _context.SaveChangesAsync();

                // Create audit event
                var auditEvent = new AuditEvent
                {
                    EventType = "PromptBulkUnhidden",
                    UserId = moderatorId,
                    OccurredAt = DateTime.UtcNow,
                    Metadata = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        PromptId = promptId,
                        PreviousReason = previousReason,
                        PromptTitle = prompt.Title.Value,
                        BulkOperation = true
                    })
                };
                _context.AuditEvents.Add(auditEvent);
                await _context.SaveChangesAsync();

                successfulIds.Add(promptId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error unhiding prompt {PromptId} in bulk operation", promptId);
                errors.Add(new BulkOperationError
                {
                    PromptId = promptId,
                    Error = $"Error: {ex.Message}"
                });
            }
        }

        stopwatch.Stop();

        var response = new BulkPromptOperationResponse
        {
            SuccessCount = successfulIds.Count,
            FailedCount = errors.Count,
            TotalRequested = request.PromptIds.Count,
            SuccessfulIds = successfulIds,
            Errors = errors,
            ProcessingTimeMs = stopwatch.ElapsedMilliseconds,
            ModeratorId = moderatorId,
            Action = "Unhide",
            CompletedAt = DateTime.UtcNow
        };

        _logger.LogInformation(
            "Bulk unhide completed: {SuccessCount} succeeded, {FailedCount} failed in {ProcessingTimeMs}ms",
            response.SuccessCount, response.FailedCount, response.ProcessingTimeMs);

        return Ok(response);
    }
}
