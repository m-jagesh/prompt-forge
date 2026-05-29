using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PromptVault.Application.Commands;
using PromptVault.Application.DTOs;
using PromptVault.Application.Queries;
using PromptVault.Application.Services;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Contracts.Prompts.Requests;
using PromptVault.Contracts.Prompts.Responses;
using PromptVault.Contracts.Ratings.Responses;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;
using RatingRepository = PromptVault.Domain.Aggregates.Ratings.IRatingRepository;

namespace PromptVault.Api.Controllers;

/// <summary>
/// DDD-based controller for prompt operations (Phase 2 Migration).
/// Uses PromptApplicationService instead of legacy IPromptService.
/// </summary>
[ApiController]
[Route("api/v2/prompts")]
[ApiExplorerSettings(GroupName = "v2")]
public class PromptsV2Controller : ControllerBase
{
    private readonly PromptApplicationService _promptApplicationService;
    private readonly RatingRepository _ratingRepository;
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<PromptsV2Controller> _logger;
    private readonly IMemoryCache _cache;

    public PromptsV2Controller(
        PromptApplicationService promptApplicationService,
        RatingRepository ratingRepository,
        PromptVaultDbContext context,
        ILogger<PromptsV2Controller> logger,
        IMemoryCache cache)
    {
        _promptApplicationService = promptApplicationService ?? throw new ArgumentNullException(nameof(promptApplicationService));
        _ratingRepository = ratingRepository ?? throw new ArgumentNullException(nameof(ratingRepository));
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    /// <summary>
    /// Get a paginated list of prompts (DDD version)
    /// </summary>
    /// <param name="searchTerm">Optional search term to filter prompts by title, text, or description</param>
    /// <param name="type">Filter by prompt type</param>
    /// <param name="targetModels">Filter by target AI models (comma-separated)</param>
    /// <param name="languages">Filter by programming languages (comma-separated)</param>
    /// <param name="useCaseTags">Filter by use case tags (comma-separated)</param>
    /// <param name="authorSessionId">Filter by author session ID</param>
    /// <param name="ownerUserId">Filter by owner user ID (authenticated users)</param>
    /// <param name="tags">Filter by tags (use case tags)</param>
    /// <param name="sortBy">Sort order: newest (default), oldest, most-rated, best-rated, relevance (default with search), most-viewed, most-copied, or most-discussed</param>
    /// <param name="skip">Number of records to skip for pagination</param>
    /// <param name="take">Number of records to take (max 100)</param>
    /// <returns>Paginated list of prompts</returns>
    /// <response code="200">Returns the paginated list of prompts</response>
    /// <remarks>
    /// Example requests:
    /// - GET /api/v2/prompts?searchTerm=chatgpt&amp;sortBy=best-rated&amp;skip=0&amp;take=20
    /// - GET /api/v2/prompts?sortBy=newest
    /// - GET /api/v2/prompts?tags=coding&amp;tags=automation&amp;sortBy=most-rated
    /// - GET /api/v2/prompts?sortBy=most-viewed
    /// - GET /api/v2/prompts?sortBy=most-discussed
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(PromptListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PromptListResponse>> GetPrompts(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? type = null,
        [FromQuery] string? targetModels = null,
        [FromQuery] string? languages = null,
        [FromQuery] string? useCaseTags = null,
        [FromQuery] string? authorSessionId = null,
        [FromQuery] string? ownerUserId = null,
        [FromQuery] List<string>? tags = null,
        [FromQuery(Name = "sort")] string? sortBy = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20)
    {
        _logger.LogInformation(
            "Fetching prompts: SearchTerm={SearchTerm}, Type={Type}, TargetModels={TargetModels}, Languages={Languages}, UseCaseTags={UseCaseTags}, SortBy={SortBy}, Skip={Skip}, Take={Take}",
            searchTerm,
            type,
            targetModels,
            languages,
            useCaseTags,
            sortBy,
            skip,
            take);

        // Parse sortBy string to enum
        PromptSortBy? sortByEnum = null;
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            sortByEnum = sortBy.ToLowerInvariant() switch
            {
                "newest" => PromptSortBy.Newest,
                "oldest" => PromptSortBy.Oldest,
                "most-rated" => PromptSortBy.MostRated,
                "best-rated" => PromptSortBy.BestRated,
                "relevance" => PromptSortBy.Relevance,
                "most-viewed" => PromptSortBy.MostViewed,
                "most-copied" => PromptSortBy.MostCopied,
                "most-discussed" => PromptSortBy.MostDiscussed,
                _ => null // Invalid value, use default
            };
        }

        // Parse comma-separated filter parameters
        var targetModelsList = !string.IsNullOrWhiteSpace(targetModels)
            ? targetModels.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
            : null;

        var languagesList = !string.IsNullOrWhiteSpace(languages)
            ? languages.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
            : null;

        var useCaseTagsList = !string.IsNullOrWhiteSpace(useCaseTags)
            ? useCaseTags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
            : null;

        var query = new SearchPromptsQuery
        {
            SearchTerm = searchTerm,
            PromptType = type,
            TargetModels = targetModelsList,
            Languages = languagesList,
            UseCaseTags = useCaseTagsList,
            AuthorSessionId = authorSessionId,
            OwnerUserId = ownerUserId,
            Tags = tags,
            SortBy = sortByEnum,
            IncludeHidden = User.IsInRole("Admin"),
            Skip = skip,
            Take = Math.Min(take, 100) // Max 100 per page
        };

        var result = await _promptApplicationService.SearchPromptsAsync(query);

        _logger.LogInformation(
            "Retrieved {Count} prompts out of {Total}",
            result.items.Count,
            result.totalCount);

        var response = MapToListResponse(result);
        return Ok(response);
    }

    /// <summary>
    /// Get a single prompt by ID (DDD version)
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptDetailResponse>> GetPromptById(Guid id)
    {
        _logger.LogInformation("Fetching prompt by ID: {PromptId}", id);

        var query = new GetPromptByIdQuery
        {
            PromptId = id,
            IncludeHidden = User.IsInRole("Admin")
        };

        var prompt = await _promptApplicationService.GetPromptByIdAsync(query);

        if (prompt == null)
        {
            _logger.LogWarning("Prompt not found: {PromptId}", id);
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }

        _logger.LogInformation(
            "Successfully retrieved prompt: {PromptId}, Title={Title}",
            id,
            prompt.Title);

        var response = MapToDetailResponse(prompt);
        return Ok(response);
    }

    /// <summary>
    /// Create a new prompt (DDD version)
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "ContentCreationAllowed")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PromptDetailResponse>> CreatePrompt(
        [FromBody] CreatePromptRequest request)
    {
        _logger.LogInformation(
            "Creating new prompt: Title={Title}",
            request.Title);

        // Get session ID from HttpContext
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        if (!sessionId.HasValue)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/missing-session",
                Title = "Session ID Missing",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID is required to create a prompt",
                Instance = HttpContext.Request.Path
            });
        }

        // Get user info if authenticated
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        var command = new CreatePromptCommand
        {
            Title = request.Title,
            PromptText = request.PromptText,
            Description = request.Description,
            Metadata = request.PromptType != null || request.TargetModels?.Any() == true ||
                      request.Languages?.Any() == true || request.UseCaseTags?.Any() == true
                ? new PromptMetadataDto
                {
                    PromptType = request.PromptType,
                    TargetModels = request.TargetModels?.ToList(),
                    Languages = request.Languages?.ToList(),
                    UseCaseTags = request.UseCaseTags?.ToList()
                }
                : null,
            AuthorSessionId = sessionId.Value.ToString(),
            OwnerUserId = userId,
            OwnerName = userName,
            OwnerEmail = userEmail,
            ContentFormat = request.ContentFormat
        };

        try
        {
            var prompt = await _promptApplicationService.CreatePromptAsync(command);

            _logger.LogInformation(
                "Prompt created successfully: PromptId={PromptId}, Title={Title}",
                prompt.Id,
                prompt.Title);

            // Invalidate cache so new prompt appears immediately in list views
            // Wrapped in try/catch to prevent cache failures from breaking prompt creation
            try
            {
                Middleware.ResponseCachingMiddleware.InvalidatePromptCache(_cache, prompt.Id);
                _logger.LogDebug("Cache invalidated for prompt {PromptId}", prompt.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to invalidate cache for prompt {PromptId}. Cache will expire naturally.", prompt.Id);
                // Don't throw - cache will self-correct after expiration
            }

            var response = MapToDetailResponse(prompt);

            // Use Created with explicit URL to avoid anonymous type serialization issues
            var locationUri = Url.Action(nameof(GetPromptById), new { id = prompt.Id });
            return Created(locationUri, response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Validation failed for prompt creation");
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["Validation"] = new[] { ex.Message }
            }));
        }
    }

    /// <summary>
    /// Update an existing prompt (DDD version)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "ContentCreationAllowed")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptDetailResponse>> UpdatePrompt(
        Guid id,
        [FromBody] UpdatePromptRequest request)
    {
        _logger.LogInformation(
            "Updating prompt: PromptId={PromptId}, Title={Title}",
            id,
            request.Title);

        // Get session ID from HttpContext
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        var command = new UpdatePromptCommand
        {
            PromptId = id,
            Title = request.Title,
            PromptText = request.PromptText,
            Description = request.Description,
            Metadata = request.PromptType != null || request.TargetModels?.Any() == true ||
                      request.Languages?.Any() == true || request.UseCaseTags?.Any() == true
                ? new PromptMetadataDto
                {
                    PromptType = request.PromptType,
                    TargetModels = request.TargetModels?.ToList(),
                    Languages = request.Languages?.ToList(),
                    UseCaseTags = request.UseCaseTags?.ToList()
                }
                : null,
            IsMajorChange = true, // TODO: Determine from content diff
            RequestorSessionId = sessionId?.ToString(),
            RequestorUserId = userId,
            ContentFormat = request.ContentFormat
        };

        try
        {
            var prompt = await _promptApplicationService.UpdatePromptAsync(command);

            _logger.LogInformation(
                "Prompt updated successfully: PromptId={PromptId}",
                id);

            // Invalidate cache so updated prompt appears immediately in list views
            try
            {
                Middleware.ResponseCachingMiddleware.InvalidatePromptCache(_cache, id);
                _logger.LogDebug("Cache invalidated for updated prompt {PromptId}", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to invalidate cache for updated prompt {PromptId}. Cache will expire naturally.", id);
            }

            var response = MapToDetailResponse(prompt);
            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            _logger.LogWarning(ex, "Prompt not found for update: {PromptId}", id);
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized update attempt: {PromptId}", id);
            return StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Type = "/errors/forbidden",
                Title = "Forbidden",
                Status = StatusCodes.Status403Forbidden,
                Detail = "You are not authorized to update this prompt",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Delete a prompt by ID
    /// </summary>
    /// <param name="id">The prompt ID</param>
    /// <returns>NoContent on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Policy = "ContentCreationAllowed")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePrompt(Guid id)
    {
        _logger.LogInformation("Deleting prompt: PromptId={PromptId}", id);

        try
        {
            await _promptApplicationService.DeletePromptAsync(id);

            _logger.LogInformation("Prompt deleted successfully: PromptId={PromptId}", id);

            // Invalidate cache so deleted prompt is removed immediately from list views
            try
            {
                Middleware.ResponseCachingMiddleware.InvalidatePromptCache(_cache, id);
                _logger.LogDebug("Cache invalidated for deleted prompt {PromptId}", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to invalidate cache for deleted prompt {PromptId}. Cache will expire naturally.", id);
            }

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Prompt not found for deletion: {PromptId}", id);
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    // DEPRECATED: Legacy voting endpoints removed in favor of unified /api/v2/votes system
    // The endpoints /prompts/{id}/upvote and /prompts/{id}/downvote bypassed the Vote aggregate
    // and didn't create Vote entities or raise domain events, causing Votes and Prompts tables
    // to be out of sync.
    //
    // To vote on a prompt, use: POST /api/v2/votes with body:
    // {
    //   "targetType": "Prompt",
    //   "targetId": "guid",
    //   "voteType": "Upvote" or "Downvote"
    // }
    //
    // This ensures proper Vote entity creation, domain event dispatching, and table synchronization.

    /// <summary>
    /// Get current user's rating for a prompt
    /// </summary>
    [HttpGet("{id}/my-rating")]
    [ProducesResponseType(typeof(RatingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RatingResponse>> GetMyRating(Guid id)
    {
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        if (!sessionId.HasValue)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Rating Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "No session ID available",
                Instance = HttpContext.Request.Path
            });
        }

        // Get authenticated user ID if available
        var userId = User?.Identity?.IsAuthenticated == true
            ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            : null;

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Type = "/errors/unauthorized",
                Title = "Authentication Required",
                Status = StatusCodes.Status401Unauthorized,
                Detail = "You must be authenticated to view your rating"
            });
        }

        var promptId = PromptId.Create(id);
        var rating = await _ratingRepository.GetByPromptAndUserAsync(
            promptId,
            userId);

        if (rating == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Rating Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = "You have not rated this prompt yet",
                Instance = HttpContext.Request.Path
            });
        }

        var response = new RatingResponse
        {
            Id = rating.Id.Value,
            PromptId = rating.PromptId.Value,
            UserId = rating.UserId,
            RatingValue = rating.RatingValue,
            CreatedAt = rating.CreatedAt,
            UpdatedAt = rating.UpdatedAt ?? rating.CreatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Rate a prompt (DDD version)
    /// </summary>
    [HttpPost("{id}/rate")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PromptDetailResponse>> RatePrompt(
        Guid id,
        [FromBody] int ratingValue)
    {
        if (ratingValue < 1 || ratingValue > 5)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Invalid Rating",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Rating must be between 1 and 5",
                Instance = HttpContext.Request.Path
            });
        }

        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        if (!sessionId.HasValue)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/missing-session",
                Title = "Session ID Missing",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID is required to rate",
                Instance = HttpContext.Request.Path
            });
        }

        // Get authenticated user ID if available
        var userId = User?.Identity?.IsAuthenticated == true
            ? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            : null;

        var command = new RatePromptCommand
        {
            PromptId = id,
            RaterSessionId = sessionId.Value.ToString(),
            RaterUserId = userId,
            RatingValue = ratingValue
        };

        try
        {
            var prompt = await _promptApplicationService.RatePromptAsync(command);
            var response = MapToDetailResponse(prompt);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex) when (ex.Message.Contains("cannot rate your own"))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new ProblemDetails
            {
                Type = "/errors/forbidden",
                Title = "Self-Rating Not Allowed",
                Status = StatusCodes.Status403Forbidden,
                Detail = "You cannot rate your own prompt. Only other users can rate your prompts.",
                Instance = HttpContext.Request.Path
            });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Claim ownership of a prompt (DDD version)
    /// </summary>
    [HttpPost("{id}/claim")]
    [Authorize]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PromptDetailResponse>> ClaimOwnership(Guid id)
    {
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ?? "Unknown User";

        if (!sessionId.HasValue || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/invalid-request",
                Title = "Invalid Request",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID and user authentication required",
                Instance = HttpContext.Request.Path
            });
        }

        var command = new ClaimOwnershipCommand
        {
            PromptId = id,
            AuthorSessionId = sessionId.Value.ToString(),
            OwnerUserId = userId,
            OwnerName = userName
        };

        // Ownership claiming feature has been removed - prompts must be created by authenticated users
        return BadRequest(new ProblemDetails
        {
            Type = "/errors/feature-removed",
            Title = "Feature Removed",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Ownership claiming is no longer supported. Prompts must be created by authenticated users."
        });
    }

    /// <summary>
    /// Claims ownership of all prompts created in the current session (DEPRECATED - Feature Removed)
    /// </summary>
    [HttpPost("claim-all")]
    [Authorize]
    [ProducesResponseType(typeof(Contracts.Ownership.Responses.ClaimOwnershipResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<Contracts.Ownership.Responses.ClaimOwnershipResponse>> ClaimAllFromSession()
    {
        // Session-based ownership claiming has been removed
        return BadRequest(new ProblemDetails
        {
            Type = "/errors/feature-removed",
            Title = "Feature Removed",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Session-based ownership claiming is no longer supported. All prompts must be created by authenticated users."
        });
    }

    /// <summary>
    /// Hide a prompt (moderation, DDD version)
    /// </summary>
    [HttpPost("{id}/hide")]
    [Authorize(Roles = "Admin,Moderator")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PromptDetailResponse>> HidePrompt(
        Guid id,
        [FromBody] string reason)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var command = new HidePromptCommand
        {
            PromptId = id,
            Reason = reason,
            ModeratedByUserId = userId
        };

        try
        {
            var prompt = await _promptApplicationService.HidePromptAsync(command);
            var response = MapToDetailResponse(prompt);
            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Unhide a prompt (restore visibility, DDD version)
    /// </summary>
    [HttpPost("{id}/unhide")]
    [Authorize(Roles = "Admin,Moderator")]
    [ProducesResponseType(typeof(PromptDetailResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PromptDetailResponse>> UnhidePrompt(Guid id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var command = new UnhidePromptCommand
        {
            PromptId = id,
            ModeratedByUserId = userId
        };

        try
        {
            var prompt = await _promptApplicationService.UnhidePromptAsync(command);
            var response = MapToDetailResponse(prompt);
            return Ok(response);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Record a prompt view (DDD version)
    /// </summary>
    [HttpPost("{id}/views")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> RecordView(Guid id)
    {
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        if (!sessionId.HasValue)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/missing-session",
                Title = "Session ID Missing",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID is required to track views",
                Instance = HttpContext.Request.Path
            });
        }

        var command = new RecordPromptViewCommand
        {
            PromptId = id,
            ViewerSessionId = sessionId.Value.ToString()
        };

        try
        {
            await _promptApplicationService.RecordViewAsync(command);
            return Ok(new MessageResponse { Message = "View recorded successfully" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Record a prompt copy (DDD version)
    /// </summary>
    [HttpPost("{id}/copy")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> RecordCopy(Guid id)
    {
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        if (!sessionId.HasValue)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/missing-session",
                Title = "Session ID Missing",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID is required to track copies",
                Instance = HttpContext.Request.Path
            });
        }

        var command = new RecordPromptCopyCommand
        {
            PromptId = id,
            CopierSessionId = sessionId.Value.ToString()
        };

        try
        {
            await _promptApplicationService.RecordCopyAsync(command);
            return Ok(new MessageResponse { Message = "Copy recorded successfully" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("not found"))
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Claim ownership of all prompts from the current session
    /// </summary>
    [HttpPost("claim-from-session")]
    [Authorize]
    [ProducesResponseType(typeof(Contracts.Ownership.Responses.ClaimOwnershipResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Contracts.Ownership.Responses.ClaimOwnershipResponse>> ClaimOwnershipFromSession()
    {
        var sessionId = HttpContext.Items["SessionId"] as Guid?;
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var userName = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
            ?? User.Identity?.Name
            ?? "Unknown User";

        if (!sessionId.HasValue || string.IsNullOrEmpty(userId))
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/invalid-request",
                Title = "Invalid Request",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Session ID and user authentication required",
                Instance = HttpContext.Request.Path
            });
        }

        // Session-based ownership claiming has been removed
        return BadRequest(new ProblemDetails
        {
            Type = "/errors/feature-removed",
            Title = "Feature Removed",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Session-based ownership claiming is no longer supported. All prompts must be created by authenticated users."
        });
    }

    /// <summary>
    /// Get all versions of a prompt (DDD version)
    /// </summary>
    /// <param name="id">The prompt ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of prompt versions ordered by version number descending</returns>
    [HttpGet("{id}/versions")]
    [ProducesResponseType(typeof(IEnumerable<PromptVersionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<PromptVersionResponse>>> GetVersions(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching versions for prompt {PromptId}", id);

        // Verify prompt exists
        var promptExists = await _context.Prompts.AnyAsync(p => p.Id == id, cancellationToken);

        if (!promptExists)
        {
            _logger.LogWarning("Prompt {PromptId} not found", id);
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Prompt Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Prompt with ID {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }

        // Materialize the query first
        var versionEntities = await _context.PromptVersions
            .Where(v => v.PromptId == id)
            .OrderByDescending(v => v.VersionNumber)
            .ToListAsync(cancellationToken);

        // Parse JSON fields in memory
        var versions = versionEntities.Select(v => new PromptVersionResponse
        {
            Id = v.Id,
            PromptId = v.PromptId,
            VersionNumber = v.VersionNumber,
            Title = v.Title,
            Description = v.Description,
            PromptText = v.PromptText,
            ContentFormat = v.ContentFormat,
            TargetModels = ParseJsonArray(v.TargetModels),
            Languages = ParseJsonArray(v.Languages),
            UseCaseTags = ParseJsonArray(v.UseCaseTags),
            ChangedBySessionId = v.ChangedBySessionId,
            CreatedAt = v.CreatedAt.ToString("O")
        }).ToList();

        _logger.LogInformation(
            "Found {Count} versions for prompt {PromptId}",
            versions.Count,
            id);

        return Ok(versions);
    }

    /// <summary>
    /// Get a specific version of a prompt (DDD version)
    /// </summary>
    /// <param name="id">The prompt ID</param>
    /// <param name="versionNumber">The version number</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The prompt version</returns>
    [HttpGet("{id}/versions/{versionNumber:int}")]
    [ProducesResponseType(typeof(PromptVersionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptVersionResponse>> GetVersion(
        Guid id,
        int versionNumber,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Fetching version {VersionNumber} for prompt {PromptId}",
            versionNumber,
            id);

        // Materialize the query first
        var versionEntity = await _context.PromptVersions
            .Where(v => v.PromptId == id && v.VersionNumber == versionNumber)
            .FirstOrDefaultAsync(cancellationToken);

        if (versionEntity == null)
        {
            _logger.LogWarning(
                "Version {VersionNumber} for prompt {PromptId} not found",
                versionNumber,
                id);

            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Version Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Version {versionNumber} for prompt {id} was not found",
                Instance = HttpContext.Request.Path
            });
        }

        // Parse JSON fields in memory
        var version = new PromptVersionResponse
        {
            Id = versionEntity.Id,
            PromptId = versionEntity.PromptId,
            VersionNumber = versionEntity.VersionNumber,
            Title = versionEntity.Title,
            Description = versionEntity.Description,
            PromptText = versionEntity.PromptText,
            ContentFormat = versionEntity.ContentFormat,
            TargetModels = ParseJsonArray(versionEntity.TargetModels),
            Languages = ParseJsonArray(versionEntity.Languages),
            UseCaseTags = ParseJsonArray(versionEntity.UseCaseTags),
            ChangedBySessionId = versionEntity.ChangedBySessionId,
            CreatedAt = versionEntity.CreatedAt.ToString("O")
        };

        _logger.LogInformation(
            "Retrieved version {VersionNumber} for prompt {PromptId}",
            versionNumber,
            id);

        return Ok(version);
    }

    #region Helper Methods

    /// <summary>
    /// Parse JSON array string to string array, handling nulls and empty strings
    /// </summary>
    private static string[] ParseJsonArray(string? jsonString)
    {
        if (string.IsNullOrWhiteSpace(jsonString))
        {
            return Array.Empty<string>();
        }

        try
        {
            return JsonSerializer.Deserialize<string[]>(jsonString) ?? Array.Empty<string>();
        }
        catch (JsonException)
        {
            // If JSON parsing fails, return empty array
            return Array.Empty<string>();
        }
    }

    #endregion

    #region Mapping Methods

    /// <summary>
    /// Maps internal PromptDto to public PromptDetailResponse contract
    /// </summary>
    private static PromptDetailResponse MapToDetailResponse(PromptDto dto)
    {
        return new PromptDetailResponse
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            PromptText = dto.PromptText,
            ContentFormat = dto.ContentFormat,
            PromptType = dto.Metadata?.PromptType,
            TargetModels = dto.Metadata?.TargetModels?.ToArray() ?? Array.Empty<string>(),
            Languages = dto.Metadata?.Languages?.ToArray() ?? Array.Empty<string>(),
            UseCaseTags = dto.Metadata?.UseCaseTags?.ToArray() ?? Array.Empty<string>(),
            ViewCount = dto.ViewCount,
            AverageRating = dto.AverageRating,
            RatingCount = dto.RatingCount,
            CopyCount = dto.CopyCount,
            CommentCount = dto.CommentCount,
            OwnerUserId = dto.OwnerUserId,
            OwnerName = dto.OwnerName,
            OwnerEmail = dto.OwnerEmail,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            IsHidden = dto.IsHidden,
            ModerationReason = dto.ModerationReason,
            ModeratedByUserId = dto.ModeratedByUserId,
            ModeratedAt = dto.ModeratedAt
        };
    }

    /// <summary>
    /// Maps internal PromptListDto to public PromptListItemResponse contract
    /// </summary>
    private static PromptListItemResponse MapToListItemResponse(PromptListDto dto)
    {
        return new PromptListItemResponse
        {
            Id = dto.Id,
            Title = dto.Title,
            Description = dto.Description,
            ContentFormat = dto.ContentFormat,
            PromptType = null, // Not included in PromptListDto
            TargetModels = Array.Empty<string>(), // Not included in PromptListDto
            Languages = Array.Empty<string>(), // Not included in PromptListDto
            UseCaseTags = dto.UseCaseTags?.ToArray() ?? Array.Empty<string>(),
            ViewCount = dto.ViewCount,
            AverageRating = dto.AverageRating,
            RatingCount = dto.RatingCount,
            CommentCount = dto.CommentCount,
            CopyCount = dto.CopyCount,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt
        };
    }

    /// <summary>
    /// Maps internal PromptListResult to public PromptListResponse contract
    /// </summary>
    private static PromptListResponse MapToListResponse(PromptListResult result)
    {
        return new PromptListResponse
        {
            items = result.items.Select(MapToListItemResponse).ToList(),
            totalCount = result.totalCount,
            skip = result.skip,
            take = result.take
        };
    }

    #endregion
}
