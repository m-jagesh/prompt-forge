using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Application.Services; // Phase 3: Changed from Core.Interfaces.Services
using PromptVault.Contracts.Bookmarks.Requests;
using PromptVault.Contracts.Bookmarks.Responses;
using PromptVault.Domain.Aggregates.Bookmarks; // Phase 3: Use Domain bookmark repository interface
using PromptVault.Domain.Repositories;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for bookmark operations.
/// </summary>
[ApiController]
[Route("api/v2/[controller]")]
[Authorize]
public class BookmarksController : ControllerBase
{
    private readonly IBookmarkRepository _bookmarkRepository;
    private readonly PromptApplicationService _promptService; // Phase 3: Changed from IPromptService
    private readonly IAuditLogger _auditLogger;
    private readonly ILogger<BookmarksController> _logger;
    private readonly IUnitOfWork _unitOfWork;

    public BookmarksController(
        IBookmarkRepository bookmarkRepository,
        PromptApplicationService promptService, // Phase 3: Changed from IPromptService
        IAuditLogger auditLogger,
        ILogger<BookmarksController> logger,
        IUnitOfWork unitOfWork
    )
    {
        _bookmarkRepository = bookmarkRepository;
        _promptService = promptService;
        _auditLogger = auditLogger;
        _logger = logger;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Add a bookmark for the current user.
    /// </summary>
    /// <param name="request">The bookmark request containing prompt ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created bookmark or conflict if already exists.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(BookmarkResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddBookmark(
        [FromBody] AddBookmarkRequest request,
        CancellationToken cancellationToken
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
                Detail = "User ID not found in claims.",
                Instance = HttpContext.Request.Path
            });
        }

        // Verify prompt exists - Phase 3: Using Application layer
        var prompt = await _promptService.GetPromptByIdAsync(
            new PromptVault.Application.Queries.GetPromptByIdQuery { PromptId = request.PromptId },
            cancellationToken);
        if (prompt == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID '{request.PromptId}' not found.",
                Instance = HttpContext.Request.Path
            });
        }

        // Check if already bookmarked
        var promptId = PromptVault.Domain.ValueObjects.PromptId.Create(request.PromptId);
        var exists = await _bookmarkRepository.ExistsAsync(
            userId,
            promptId,
            cancellationToken
        );
        if (exists)
        {
            _logger.LogInformation(
                "User {UserId} attempted to bookmark prompt {PromptId} which is already bookmarked",
                userId,
                request.PromptId
            );

            return Conflict(new ProblemDetails
            {
                Type = "/errors/conflict",
                Title = "Already Bookmarked",
                Status = StatusCodes.Status409Conflict,
                Detail = "This prompt is already bookmarked.",
                Instance = HttpContext.Request.Path
            });
        }

        // Add bookmark using DDD aggregate factory method
        var bookmark = PromptVault.Domain.Aggregates.Bookmarks.Bookmark.Add(promptId, userId, notes: null);
        await _bookmarkRepository.AddAsync(bookmark, cancellationToken);
        if (bookmark == null)
        {
            // Race condition - another request added it
            return Conflict(new ProblemDetails
            {
                Type = "/errors/conflict",
                Title = "Already Bookmarked",
                Status = StatusCodes.Status409Conflict,
                Detail = "This prompt is already bookmarked.",
                Instance = HttpContext.Request.Path
            });
        }

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "bookmark.added",
            userId: userId,
            sessionId: null,
            promptId: request.PromptId,
            metadata: new Dictionary<string, string>
            {
                ["bookmarkId"] = bookmark.Id.ToString(),
                ["promptTitle"] = prompt.Title,
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation(
            "User {UserId} bookmarked prompt {PromptId}",
            userId,
            request.PromptId
        );

        var response = new BookmarkResponse
        {
            Id = bookmark.Id.Value,
            PromptId = bookmark.PromptId.Value,
            UserId = bookmark.UserId,
            CreatedAt = bookmark.CreatedAt,
            PromptTitle = prompt.Title,
            PromptDescription = prompt.Description,
        };

        var locationUri = Url.Action(nameof(GetBookmarks));
        return Created(locationUri, response);
    }

    /// <summary>
    /// Get all bookmarks for the current user.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of user's bookmarks with prompt details.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<BookmarkResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetBookmarks(CancellationToken cancellationToken)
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

        var bookmarks = await _bookmarkRepository.GetByUserIdAsync(
            userId,
            skip: 0,
            take: 1000,
            cancellationToken
        );

        // Load prompt details for each bookmark
        var response = new List<BookmarkResponse>();
        foreach (var b in bookmarks)
        {
            var query = new PromptVault.Application.Queries.GetPromptByIdQuery
            {
                PromptId = b.PromptId.Value,
                IncludeHidden = false
            };
            var prompt = await _promptService.GetPromptByIdAsync(query, cancellationToken);
            response.Add(new BookmarkResponse
            {
                Id = b.Id.Value,
                PromptId = b.PromptId.Value,
                UserId = b.UserId,
                CreatedAt = b.CreatedAt,
                PromptTitle = prompt?.Title,
                PromptDescription = prompt?.Description,
            });
        }

        return Ok(response);
    }

    /// <summary>
    /// Check if a specific prompt is bookmarked by the current user.
    /// Optimized endpoint that only returns bookmark status without fetching all bookmarks.
    /// </summary>
    /// <param name="promptId">The ID of the prompt to check.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Bookmark status indicating if bookmarked and the bookmark ID if it exists.</returns>
    [HttpGet("check/{promptId}")]
    [ProducesResponseType(typeof(BookmarkCheckResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CheckBookmark(Guid promptId, CancellationToken cancellationToken)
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

        var promptIdValue = PromptVault.Domain.ValueObjects.PromptId.Create(promptId);
        var bookmark = await _bookmarkRepository.GetByUserAndPromptAsync(
            userId,
            promptIdValue,
            cancellationToken
        );

        var response = new BookmarkCheckResponse
        {
            IsBookmarked = bookmark != null,
            BookmarkId = bookmark?.Id.Value
        };

        return Ok(response);
    }

    /// <summary>
    /// Remove a bookmark by ID.
    /// </summary>
    /// <param name="id">The bookmark ID to remove.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>No content if successful, not found if bookmark doesn't exist.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveBookmark(Guid id, CancellationToken cancellationToken)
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

        // Get bookmark for audit logging and authorization check
        var bookmarkId = PromptVault.Domain.ValueObjects.BookmarkId.Create(id);
        var bookmark = await _bookmarkRepository.GetByIdAsync(bookmarkId, cancellationToken);
        if (bookmark == null || !bookmark.BelongsTo(userId))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Bookmark Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "Bookmark not found or you don't have permission to remove it.",
                Instance = HttpContext.Request.Path
            });
        }

        // Remove the bookmark
        _bookmarkRepository.Delete(bookmark);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "bookmark.removed",
            userId: userId,
            sessionId: null,
            promptId: bookmark.PromptId,
            metadata: new Dictionary<string, string> { ["bookmarkId"] = id.ToString() },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation(
            "User {UserId} removed bookmark {BookmarkId} for prompt {PromptId}",
            userId,
            id,
            bookmark.PromptId
        );

        return NoContent();
    }
}
