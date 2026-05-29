using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for user profile operations
/// </summary>
[ApiController]
[Route("api/v2/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(
        IUserService userService,
        PromptVaultDbContext context,
        ILogger<ProfileController> logger
    )
    {
        _userService = userService;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get current user's profile statistics
    /// </summary>
    /// <returns>Profile statistics including prompts created, bookmarks, views, votes</returns>
    /// <response code="200">Returns the user's profile statistics</response>
    /// <response code="401">User is not authenticated</response>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ProfileStatsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ProfileStatsResponse>> GetProfileStats()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            _logger.LogWarning("GetProfileStats called without valid user ID in claims");
            return Unauthorized();
        }

        var user = await _userService.GetByIdAsync(userId);
        if (user == null)
        {
            _logger.LogWarning("GetProfileStats: User {UserId} not found", userId);
            return Unauthorized();
        }

        // Get prompt statistics
        var promptStats = await _context
            .Prompts.Where(p => p.Ownership.OwnerUserId == userId)
            .Select(p => new
            {
                p.ViewCount,
                p.AverageRating,
            })
            .ToListAsync();

        var promptsCreated = promptStats.Count;
        var totalViews = promptStats.Sum(p => p.ViewCount);

        // Calculate average rating across all prompts (weighted by prompt count)
        var ratingsWithValues = promptStats.Where(p => p.AverageRating.HasValue).ToList();
        var averageRating = ratingsWithValues.Any()
            ? (decimal?)ratingsWithValues.Average(p => (decimal)p.AverageRating!.Value)
            : null;

        // Get bookmark count
        var bookmarkCount = await _context.Bookmarks.Where(b => b.UserId == userId).CountAsync();

        // Extract username from UserName (which is email) - take part before @
        var username = user.UserName;
        if (!string.IsNullOrEmpty(username) && username.Contains('@'))
        {
            username = username.Split('@')[0];
        }

        var response = new ProfileStatsResponse
        {
            Username = username,
            DisplayName = user.DisplayName,
            Email = user.Email!,
            EmailVerifiedAt = null, // Auth0 handles email verification
            LastLoginAt = user.LastLoginAt,
            PromptsCreated = promptsCreated,
            BookmarkCount = bookmarkCount,
            TotalViews = totalViews,
            AverageRating = averageRating,
        };

        _logger.LogInformation(
            "GetProfileStats: User {UserId} - {PromptsCount} prompts, {BookmarkCount} bookmarks, {TotalViews} views",
            userId,
            promptsCreated,
            bookmarkCount,
            totalViews
        );

        return Ok(response);
    }

    /// <summary>
    /// Get recent comments on the current user's prompts (paginated)
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Items per page (default 10, max 50)</param>
    /// <param name="sortBy">Sort order: newest (default) or oldest</param>
    /// <returns>Paginated recent comments response</returns>
    /// <response code="200">Returns the recent comments</response>
    /// <response code="400">Invalid sortBy parameter</response>
    /// <response code="401">User is not authenticated</response>
    [HttpGet("recent-comments")]
    [ProducesResponseType(typeof(ProfileRecentCommentsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ProfileRecentCommentsResponse>> GetRecentComments(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string? sortBy = null)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
        {
            _logger.LogWarning("GetRecentComments called without valid user ID in claims");
            return Unauthorized();
        }

        // Validate sortBy parameter (CS-41245 FR-5)
        var normalizedSort = string.IsNullOrWhiteSpace(sortBy) ? "newest" : sortBy.ToLowerInvariant();
        if (normalizedSort != "newest" && normalizedSort != "oldest")
        {
            _logger.LogWarning("GetRecentComments: Invalid sortBy parameter '{SortBy}'", sortBy);
            return BadRequest(new { message = "Invalid sortBy parameter. Allowed values: newest, oldest" });
        }

        // Sanitize pagination params
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        // Prevent integer overflow on skip calculation
        const int maxPage = 10000; // Reasonable upper bound (500k comments at pageSize=50)
        if (page > maxPage)
        {
            _logger.LogWarning("GetRecentComments: Page {Page} exceeds maximum {MaxPage}", page, maxPage);
            return BadRequest(new { message = $"Page number cannot exceed {maxPage}" });
        }

        // Base query: comments on prompts owned by current user, excluding author's own comments,
        // hidden/deleted comments, and hidden prompts
        var baseQuery = _context.Comments
            .AsNoTracking()
            .Join(
                _context.Prompts.AsNoTracking(),
                c => c.PromptId,
                p => p.Id,
                (c, p) => new { c, p }
            )
            .Where(x => x.p.Ownership.OwnerUserId == userId
                        && !x.c.IsDeleted
                        && !x.c.IsHidden
                        && !x.p.ModerationInfo.IsHidden
                        && x.c.AuthorUserId != userId);

        // Apply sorting based on sortBy parameter (CS-41245 FR-2, FR-3)
        var query = normalizedSort == "oldest"
            ? baseQuery.OrderBy(x => x.c.CreatedAt).ThenBy(x => x.c.Id)
            : baseQuery.OrderByDescending(x => x.c.CreatedAt).ThenByDescending(x => x.c.Id);

        var totalCount = await query.CountAsync();
        
        // Validate page is within bounds
        var maxValidPage = totalCount > 0 ? (int)Math.Ceiling((double)totalCount / pageSize) : 1;
        if (page > maxValidPage)
        {
            _logger.LogInformation("GetRecentComments: Page {Page} exceeds max valid page {MaxValidPage} for {TotalCount} comments", 
                page, maxValidPage, totalCount);
            // Return empty page with correct pagination state
            return Ok(new ProfileRecentCommentsResponse
            {
                Items = new List<ProfileRecentCommentItem>(),
                Page = page,
                PageSize = pageSize,
                HasPrev = page > 1,
                HasNext = false,
            });
        }

        var skip = (page - 1) * pageSize;
        var itemsData = await query.Skip(skip).Take(pageSize).ToListAsync();

        // Preload authors to resolve username/display info
        var authorIds = itemsData.Select(x => x.c.AuthorUserId).Distinct().ToList();
        var authors = await _context.Auth0Users
            .Where(u => authorIds.Contains(u.Id))
            .Select(u => new { u.Id, u.DisplayName, u.UserName, u.AvatarUrl })
            .ToDictionaryAsync(u => u.Id, u => u);

        // Map to response items
        var items = new List<ProfileRecentCommentItem>(itemsData.Count);
        foreach (var x in itemsData)
        {
            var author = authors.TryGetValue(x.c.AuthorUserId, out var a) ? a : null;
            var authorUsername = author?.UserName ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(authorUsername) && authorUsername.Contains('@'))
            {
                authorUsername = authorUsername.Split('@')[0];
            }
            if (string.IsNullOrWhiteSpace(authorUsername))
            {
                authorUsername = "Anonymous";
            }

            // Defensive null check on CommentText
            var content = x.c.CommentText ?? string.Empty;
            if (content.Length > 200)
            {
                content = content.Substring(0, 200);
            }

            items.Add(new ProfileRecentCommentItem
            {
                Id = x.c.Id.Value,
                PromptId = x.p.Id.Value,
                PromptTitle = x.p.Title?.Value ?? "Untitled", // Defensive null check
                Content = content,
                // Normalize to UTC to ensure correct timezone in JSON (Z suffix)
                CreatedAt = DateTime.SpecifyKind(x.c.CreatedAt, DateTimeKind.Utc),
                AuthorUsername = authorUsername,
                AuthorDisplayName = author?.DisplayName,
                AuthorAvatarUrl = author?.AvatarUrl,
            });
        }

        var response = new ProfileRecentCommentsResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            HasPrev = page > 1,
            HasNext = (page * pageSize) < totalCount,
        };

        return Ok(response);
    }
}
