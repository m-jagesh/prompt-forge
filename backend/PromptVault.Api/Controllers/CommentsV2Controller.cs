using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PromptVault.Api.Configuration;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Application.Commands;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Queries;
using PromptVault.Application.Services;
using PromptVault.Contracts.Comments.Requests;
using PromptVault.Contracts.Comments.Responses;
using PromptVault.Core.Interfaces.Services;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Api.Controllers;

/// <summary>
/// API Controller for comment operations (v2 - DDD-based implementation)
/// </summary>
[ApiController]
[Route("api/v2/comments")]
public class CommentsV2Controller : ControllerBase
{
    private readonly CommentApplicationService _commentService;
    private readonly IAuditLogger _auditLogger;
    private readonly ILogger<CommentsV2Controller> _logger;
    private readonly IRateLimitService _rateLimitService;
    private readonly RateLimitingOptions _rateLimitOptions;
    private readonly IUserService _userService;

    public CommentsV2Controller(
        CommentApplicationService commentService,
        IAuditLogger auditLogger,
        ILogger<CommentsV2Controller> logger,
        IRateLimitService rateLimitService,
        IOptions<RateLimitingOptions> rateLimitOptions,
        IUserService userService
    )
    {
        _commentService = commentService;
        _auditLogger = auditLogger;
        _logger = logger;
        _rateLimitService = rateLimitService;
        _rateLimitOptions = rateLimitOptions.Value;
        _userService = userService;
    }

    /// <summary>
    /// Get all comments for a prompt with pagination and filtering
    /// </summary>
    /// <param name="promptId">The prompt ID</param>
    /// <param name="sortBy">Sort order: newest, oldest, score, most-helpful, controversial, user-first (default: newest)</param>
    /// <param name="skip">Number of comments to skip for pagination (default: 0)</param>
    /// <param name="take">Number of comments to take (default: 50, max: 100)</param>
    /// <param name="includeHidden">Include hidden comments (moderator only, default: false)</param>
    /// <param name="includeDeleted">Include deleted comments (moderator only, default: false)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of comments</returns>
    [HttpGet("prompt/{promptId}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentListResult
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCommentsByPrompt(
        Guid promptId,
        [FromQuery] string sortBy = "newest",
        [FromQuery] int skip = 0,
        [FromQuery] int take = 50,
        [FromQuery] bool includeHidden = false,
        [FromQuery] bool includeDeleted = false,
        CancellationToken cancellationToken = default
    )
    {
        // Validate pagination
        if (skip < 0)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Skip must be >= 0",
                Instance = HttpContext.Request.Path
            });
        }

        if (take < 1 || take > 100)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Take must be between 1 and 100",
                Instance = HttpContext.Request.Path
            });
        }

        // Check if user is moderator for visibility filtering
        var isModerator = User.IsInRole("Moderator") || User.IsInRole("Admin");
        if ((includeHidden || includeDeleted) && !isModerator)
        {
            includeHidden = false;
            includeDeleted = false;
        }

        try
        {
            // Get user ID if authenticated
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get or create session ID
            var sessionIdHeader = Request.Headers["X-Session-Id"].FirstOrDefault();
            Guid? sessionId = null;
            if (!string.IsNullOrEmpty(sessionIdHeader) && Guid.TryParse(sessionIdHeader, out var parsedSessionId))
            {
                sessionId = parsedSessionId;
            }

            var query = new GetCommentsByPromptQuery
            {
                PromptId = promptId,
                IncludeHidden = includeHidden,
                IncludeDeleted = includeDeleted,
                SortBy = sortBy,
                Skip = skip,
                Take = take,
                SessionId = sessionId,
                UserId = userId
            };

            var result = await _commentService.GetCommentsByPromptAsync(query, cancellationToken);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error retrieving comments for prompt {PromptId}",
                promptId
            );
            return StatusCode(
                500,
                new ProblemDetails
                {
                    Type = "/errors/internal-server-error",
                    Title = "Internal Server Error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "An error occurred while retrieving comments",
                    Instance = HttpContext.Request.Path
                }
            );
        }
    }

    /// <summary>
    /// Get a single comment by ID
    /// </summary>
    /// <param name="commentId">The comment ID</param>
    /// <param name="includeHidden">Include if hidden (moderator only)</param>
    /// <param name="includeDeleted">Include if deleted (moderator only)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The comment details or 404 if not found</returns>
    [HttpGet("{commentId}")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCommentById(
        Guid commentId,
        [FromQuery] bool includeHidden = false,
        [FromQuery] bool includeDeleted = false,
        CancellationToken cancellationToken = default
    )
    {
        // Check if user is moderator
        var isModerator = User.IsInRole("Moderator") || User.IsInRole("Admin");
        if ((includeHidden || includeDeleted) && !isModerator)
        {
            includeHidden = false;
            includeDeleted = false;
        }

        try
        {
            // Get user ID if authenticated
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Get or create session ID
            var sessionIdHeader = Request.Headers["X-Session-Id"].FirstOrDefault();
            Guid? sessionId = null;
            if (!string.IsNullOrEmpty(sessionIdHeader) && Guid.TryParse(sessionIdHeader, out var parsedSessionId))
            {
                sessionId = parsedSessionId;
            }

            var query = new GetCommentByIdQuery
            {
                CommentId = commentId,
                IncludeHidden = includeHidden,
                IncludeDeleted = includeDeleted,
                SessionId = sessionId,
                UserId = userId
            };

            var comment = await _commentService.GetCommentByIdAsync(query, cancellationToken);

            if (comment == null)
            {
                return NotFound(new ProblemDetails
                {
                    Type = "/errors/not-found",
                    Title = "Comment Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = $"Comment with ID '{commentId}' not found",
                    Instance = HttpContext.Request.Path
                });
            }

            return Ok(comment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while retrieving the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Create a new comment (top-level only, no nested replies)
    /// </summary>
    /// <param name="promptId">The prompt ID to comment on</param>
    /// <param name="request">The comment creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created comment</returns>
    [HttpPost("prompt/{promptId}")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status201Created)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateComment(
        Guid promptId,
        [FromBody] CreateCommentRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Get user ID if authenticated, null otherwise
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Get or create session ID (from header or generate new one)
        var sessionIdHeader = Request.Headers["X-Session-Id"].FirstOrDefault();
        Guid sessionId;
        if (!string.IsNullOrEmpty(sessionIdHeader) && Guid.TryParse(sessionIdHeader, out var parsedSessionId))
        {
            sessionId = parsedSessionId;
        }
        else
        {
            sessionId = Guid.NewGuid();
        }

        // Apply rate limiting if enabled
        if (_rateLimitOptions.Enabled)
        {
            var rateLimitKey = $"comment_create_{(userId ?? sessionId.ToString())}";
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            // Check per-minute limit
            var minuteAllowed = await _rateLimitService.IsRequestAllowedAsync(
                $"{rateLimitKey}_minute",
                _rateLimitOptions.CommentCreation.MaxRequestsPerMinute,
                60
            );

            if (!minuteAllowed)
            {
                var secondsUntilReset = await _rateLimitService.GetSecondsUntilResetAsync($"{rateLimitKey}_minute");

                Response.Headers.Append("X-RateLimit-Limit", _rateLimitOptions.CommentCreation.MaxRequestsPerMinute.ToString());
                Response.Headers.Append("X-RateLimit-Remaining", "0");
                Response.Headers.Append("Retry-After", secondsUntilReset.ToString());

                _logger.LogWarning(
                    "Rate limit exceeded for comment creation: User={UserId}, Session={SessionId}, IP={IpAddress}",
                    userId ?? "anonymous", sessionId, ipAddress
                );

                return StatusCode(
                    StatusCodes.Status429TooManyRequests,
                    new ProblemDetails
                    {
                        Type = "/errors/rate-limit",
                        Title = "Rate Limit Exceeded",
                        Status = StatusCodes.Status429TooManyRequests,
                        Detail = $"Too many comment creation requests. Please try again in {secondsUntilReset} seconds.",
                        Instance = HttpContext.Request.Path
                    }
                );
            }

            // Check per-hour limit
            var hourAllowed = await _rateLimitService.IsRequestAllowedAsync(
                $"{rateLimitKey}_hour",
                _rateLimitOptions.CommentCreation.MaxRequestsPerHour,
                3600
            );

            if (!hourAllowed)
            {
                var secondsUntilReset = await _rateLimitService.GetSecondsUntilResetAsync($"{rateLimitKey}_hour");

                Response.Headers.Append("X-RateLimit-Limit", _rateLimitOptions.CommentCreation.MaxRequestsPerHour.ToString());
                Response.Headers.Append("X-RateLimit-Remaining", "0");
                Response.Headers.Append("Retry-After", secondsUntilReset.ToString());

                _logger.LogWarning(
                    "Hourly rate limit exceeded for comment creation: User={UserId}, Session={SessionId}, IP={IpAddress}",
                    userId ?? "anonymous", sessionId, ipAddress
                );

                return StatusCode(
                    StatusCodes.Status429TooManyRequests,
                    new ProblemDetails
                    {
                        Type = "/errors/rate-limit",
                        Title = "Rate Limit Exceeded",
                        Status = StatusCodes.Status429TooManyRequests,
                        Detail = $"Too many comment creation requests in the last hour. Please try again in {secondsUntilReset / 60} minutes.",
                        Instance = HttpContext.Request.Path
                    }
                );
            }

            // Add rate limit headers for successful requests
            var remaining = await _rateLimitService.GetRemainingRequestsAsync(
                $"{rateLimitKey}_minute",
                _rateLimitOptions.CommentCreation.MaxRequestsPerMinute,
                60
            );
            Response.Headers.Append("X-RateLimit-Limit", _rateLimitOptions.CommentCreation.MaxRequestsPerMinute.ToString());
            Response.Headers.Append("X-RateLimit-Remaining", remaining.ToString());
        }

        try
        {
            // Validate user is authenticated (guaranteed by [Authorize])
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new ProblemDetails
                {
                    Type = "/errors/unauthorized",
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "User must be authenticated to create comments",
                    Instance = HttpContext.Request.Path
                });
            }

            // Fetch authenticated user's information from Auth0Users table
            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized(new ProblemDetails
                {
                    Type = "/errors/unauthorized",
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = "User not found",
                    Instance = HttpContext.Request.Path
                });
            }

            // Use authenticated user's information
            var authorName = user.DisplayName ?? "User";
            var authorEmail = user.Email ?? $"{userId}@promptvault.local";

            _logger.LogDebug(
                "Creating comment for authenticated user: userId={UserId}, name={AuthorName}",
                userId, authorName
            );

            var command = new CreateCommentCommand
            {
                PromptId = promptId,
                CommentText = request.CommentText,
                AuthorSessionId = sessionId,
                AuthorUserId = userId,
                AuthorName = authorName,
                AuthorEmail = authorEmail,
            };

            var commentDto = await _commentService.CreateCommentAsync(command, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "comment.created",
                userId: userId,
                sessionId: sessionId,
                promptId: commentDto.PromptId,
                metadata: new Dictionary<string, string>
                {
                    ["commentId"] = commentDto.Id.ToString(),
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation(
                "Comment {CommentId} created for prompt {PromptId} by session {SessionId}",
                commentDto.Id,
                promptId,
                sessionId
            );

            var locationUri = Url.Action(nameof(GetCommentById), new { commentId = commentDto.Id });
            return Created(locationUri, commentDto);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation creating comment for prompt {PromptId}", promptId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating comment for prompt {PromptId}", promptId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while creating the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Edit a comment
    /// </summary>
    /// <param name="commentId">The comment ID to edit</param>
    /// <param name="request">The edit request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated comment</returns>
    [HttpPut("{commentId}")]
    [Authorize]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> EditComment(
        Guid commentId,
        [FromBody] EditCommentRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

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

        // Apply rate limiting (editing requires authentication, so we always have userId)
        var rateLimitResult = await CheckRateLimitAsync("comment_edit", userId, Guid.Empty, _rateLimitOptions.CommentEditing);
        if (rateLimitResult != null)
            return rateLimitResult;

        try
        {
            var command = new EditCommentCommand
            {
                CommentId = commentId,
                CommentText = request.CommentText,
                EditorUserId = userId,
            };

            var commentDto = await _commentService.EditCommentAsync(command, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "comment.edited",
                userId: userId,
                sessionId: null,
                promptId: commentDto.PromptId,
                metadata: new Dictionary<string, string>
                {
                    ["commentId"] = commentId.ToString(),
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation(
                "Comment {CommentId} edited by user {UserId}",
                commentId,
                userId
            );

            return Ok(commentDto);
        }
        catch (KeyNotFoundException ex)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation editing comment {CommentId}", commentId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ProblemDetails
            {
                Type = "/errors/forbidden",
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error editing comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while editing the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Delete a comment (soft delete)
    /// </summary>
    /// <param name="commentId">The comment ID to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{commentId}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteComment(
        Guid commentId,
        CancellationToken cancellationToken = default
    )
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
            var command = new DeleteCommentCommand
            {
                CommentId = commentId,
                DeleterUserId = userId,
            };

            await _commentService.DeleteCommentAsync(command, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "comment.deleted",
                userId: userId,
                sessionId: null,
                promptId: null,
                metadata: new Dictionary<string, string>
                {
                    ["commentId"] = commentId.ToString(),
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation(
                "Comment {CommentId} deleted by user {UserId}",
                commentId,
                userId
            );

            return NoContent();
        }
        catch (KeyNotFoundException ex)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation deleting comment {CommentId}", commentId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new ProblemDetails
            {
                Type = "/errors/forbidden",
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while deleting the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Hide a comment (moderator only)
    /// </summary>
    /// <param name="commentId">The comment ID to hide</param>
    /// <param name="request">The hide request with reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated comment</returns>
    [HttpPost("{commentId}/hide")]
    [Authorize(Roles = "Moderator,Admin")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> HideComment(
        Guid commentId,
        [FromBody] HideCommentRequest request,
        CancellationToken cancellationToken = default
    )
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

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
            var command = new HideCommentCommand
            {
                CommentId = commentId,
                Reason = request.Reason,
                ModeratorUserId = userId!,
            };

            var commentDto = await _commentService.HideCommentAsync(command, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "comment.hidden",
                userId: userId,
                sessionId: null,
                promptId: commentDto.PromptId,
                metadata: new Dictionary<string, string>
                {
                    ["commentId"] = commentId.ToString(),
                    ["reason"] = request.Reason,
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation(
                "Comment {CommentId} hidden by moderator {UserId} with reason: {Reason}",
                commentId,
                userId,
                request.Reason
            );

            return Ok(commentDto);
        }
        catch (KeyNotFoundException ex)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation hiding comment {CommentId}", commentId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error hiding comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while hiding the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Unhide a comment (moderator only)
    /// </summary>
    /// <param name="commentId">The comment ID to unhide</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated comment</returns>
    [HttpPost("{commentId}/unhide")]
    [Authorize(Roles = "Moderator,Admin")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UnhideComment(
        Guid commentId,
        CancellationToken cancellationToken = default
    )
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
            var command = new UnhideCommentCommand
            {
                CommentId = commentId,
                ModeratorUserId = userId!,
            };

            var commentDto = await _commentService.UnhideCommentAsync(command, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "comment.unhidden",
                userId: userId,
                sessionId: null,
                promptId: commentDto.PromptId,
                metadata: new Dictionary<string, string>
                {
                    ["commentId"] = commentId.ToString(),
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation(
                "Comment {CommentId} unhidden by moderator {UserId}",
                commentId,
                userId
            );

            return Ok(commentDto);
        }
        catch (KeyNotFoundException ex)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unhiding comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while unhiding the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Add or change a reaction on a comment
    /// </summary>
    /// <param name="commentId">The comment ID to react to</param>
    /// <param name="request">The reaction request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated comment</returns>
    [HttpPost("{commentId}/react")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReactToComment(
        Guid commentId,
        [FromBody] PromptVault.Contracts.Comments.Requests.ReactToCommentRequest request,
        CancellationToken cancellationToken = default
    )
    {
        // Get user ID if authenticated
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Get or create session ID
        var sessionIdHeader = Request.Headers["X-Session-Id"].FirstOrDefault();
        Guid sessionId;
        if (!string.IsNullOrEmpty(sessionIdHeader) && Guid.TryParse(sessionIdHeader, out var parsedSessionId))
        {
            sessionId = parsedSessionId;
        }
        else
        {
            sessionId = Guid.NewGuid();
        }

        // Apply rate limiting (same as voting)
        var rateLimitResult = await CheckRateLimitAsync("comment_react", userId, sessionId, _rateLimitOptions.CommentVoting);
        if (rateLimitResult != null)
            return rateLimitResult;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Authentication Required",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "You must be authenticated to react to comments"
            });
        }

        try
        {
            var reactionType = (PromptVault.Domain.ValueObjects.ReactionType)request.ReactionType;

            var commentDto = await _commentService.ReactToCommentAsync(
                commentId,
                reactionType,
                userId,
                cancellationToken);

            _logger.LogInformation(
                "Comment {CommentId} reaction {ReactionType} by user {UserId}",
                commentId,
                reactionType,
                sessionId
            );

            return Ok(commentDto);
        }
        catch (KeyNotFoundException ex)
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
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid operation reacting to comment {CommentId}", commentId);
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Operation",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reacting to comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while reacting to the comment",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Remove reaction from a comment
    /// </summary>
    /// <param name="commentId">The comment ID to remove reaction from</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated comment</returns>
    [HttpDelete("{commentId}/react")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)] // CommentDto
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveReaction(
        Guid commentId,
        CancellationToken cancellationToken = default
    )
    {
        // Get user ID if authenticated
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Get or create session ID
        var sessionIdHeader = Request.Headers["X-Session-Id"].FirstOrDefault();
        Guid sessionId;
        if (!string.IsNullOrEmpty(sessionIdHeader) && Guid.TryParse(sessionIdHeader, out var parsedSessionId))
        {
            sessionId = parsedSessionId;
        }
        else
        {
            sessionId = Guid.NewGuid();
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Authentication Required",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "You must be authenticated to remove reactions"
            });
        }

        try
        {
            var commentDto = await _commentService.RemoveReactionAsync(
                commentId,
                userId,
                cancellationToken);

            _logger.LogInformation(
                "Comment {CommentId} reaction removed by user {UserId}",
                commentId,
                sessionId
            );

            return Ok(commentDto);
        }
        catch (KeyNotFoundException ex)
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
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing reaction from comment {CommentId}", commentId);
            return StatusCode(500, new ProblemDetails
            {
                Type = "/errors/internal-server-error",
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Detail = "An error occurred while removing the reaction",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Helper method to check rate limits for operations
    /// </summary>
    private async Task<IActionResult?> CheckRateLimitAsync(string operationType, string? userId, Guid sessionId, RateLimitConfig config)
    {
        if (!_rateLimitOptions.Enabled)
            return null;

        var rateLimitKey = $"{operationType}_{(userId ?? sessionId.ToString())}";
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Check per-minute limit
        var minuteAllowed = await _rateLimitService.IsRequestAllowedAsync(
            $"{rateLimitKey}_minute",
            config.MaxRequestsPerMinute,
            60
        );

        if (!minuteAllowed)
        {
            var secondsUntilReset = await _rateLimitService.GetSecondsUntilResetAsync($"{rateLimitKey}_minute");

            Response.Headers.Append("X-RateLimit-Limit", config.MaxRequestsPerMinute.ToString());
            Response.Headers.Append("X-RateLimit-Remaining", "0");
            Response.Headers.Append("Retry-After", secondsUntilReset.ToString());

            _logger.LogWarning(
                "Rate limit exceeded for {OperationType}: User={UserId}, Session={SessionId}, IP={IpAddress}",
                operationType, userId ?? "anonymous", sessionId, ipAddress
            );

            return StatusCode(
                StatusCodes.Status429TooManyRequests,
                new ProblemDetails
                {
                    Type = "/errors/rate-limit",
                    Title = "Rate Limit Exceeded",
                    Status = StatusCodes.Status429TooManyRequests,
                    Detail = $"Too many {operationType} requests. Please try again in {secondsUntilReset} seconds.",
                    Instance = HttpContext.Request.Path
                }
            );
        }

        // Check per-hour limit
        var hourAllowed = await _rateLimitService.IsRequestAllowedAsync(
            $"{rateLimitKey}_hour",
            config.MaxRequestsPerHour,
            3600
        );

        if (!hourAllowed)
        {
            var secondsUntilReset = await _rateLimitService.GetSecondsUntilResetAsync($"{rateLimitKey}_hour");

            Response.Headers.Append("X-RateLimit-Limit", config.MaxRequestsPerHour.ToString());
            Response.Headers.Append("X-RateLimit-Remaining", "0");
            Response.Headers.Append("Retry-After", secondsUntilReset.ToString());

            _logger.LogWarning(
                "Hourly rate limit exceeded for {OperationType}: User={UserId}, Session={SessionId}, IP={IpAddress}",
                operationType, userId ?? "anonymous", sessionId, ipAddress
            );

            return StatusCode(
                StatusCodes.Status429TooManyRequests,
                new ProblemDetails
                {
                    Type = "/errors/rate-limit",
                    Title = "Rate Limit Exceeded",
                    Status = StatusCodes.Status429TooManyRequests,
                    Detail = $"Too many {operationType} requests in the last hour. Please try again in {secondsUntilReset / 60} minutes.",
                    Instance = HttpContext.Request.Path
                }
            );
        }

        // Add rate limit headers for successful requests
        var remaining = await _rateLimitService.GetRemainingRequestsAsync(
            $"{rateLimitKey}_minute",
            config.MaxRequestsPerMinute,
            60
        );
        Response.Headers.Append("X-RateLimit-Limit", config.MaxRequestsPerMinute.ToString());
        Response.Headers.Append("X-RateLimit-Remaining", remaining.ToString());

        return null; // Rate limit passed
    }
}
