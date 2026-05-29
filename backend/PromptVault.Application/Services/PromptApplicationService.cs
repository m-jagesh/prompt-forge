using PromptVault.Application.Commands;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Queries;
using PromptVault.Domain.Aggregates.Prompts;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;
using DomainRating = PromptVault.Domain.Aggregates.Ratings.Rating;
using RatingRepository = PromptVault.Domain.Aggregates.Ratings.IRatingRepository;

namespace PromptVault.Application.Services;

/// <summary>
/// Application service for Prompt aggregate operations.
/// Orchestrates domain logic and coordinates with repositories.
/// Implements CQRS-lite pattern (command/query separation).
/// </summary>
public class PromptApplicationService
{
    private readonly IPromptRepository _promptRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly RatingRepository _ratingRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IXssProtectionService _xssProtection;

    public PromptApplicationService(
        IPromptRepository promptRepository,
        ICommentRepository commentRepository,
        RatingRepository ratingRepository,
        IUnitOfWork unitOfWork,
        IXssProtectionService xssProtection)
    {
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _commentRepository = commentRepository ?? throw new ArgumentNullException(nameof(commentRepository));
        _ratingRepository = ratingRepository ?? throw new ArgumentNullException(nameof(ratingRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _xssProtection = xssProtection ?? throw new ArgumentNullException(nameof(xssProtection));
    }

    #region Commands

    /// <summary>
    /// Creates a new prompt (authenticated users only).
    /// </summary>
    public async Task<PromptDto> CreatePromptAsync(CreatePromptCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.OwnerUserId))
            throw new InvalidOperationException("User must be authenticated to create prompts");

        // Parse ContentFormat (default to PlainText if not provided or invalid)
        var contentFormat = Domain.Enums.ContentFormat.PlainText;
        if (!string.IsNullOrWhiteSpace(command.ContentFormat) &&
            Enum.TryParse<Domain.Enums.ContentFormat>(command.ContentFormat, ignoreCase: true, out var parsedFormat))
        {
            contentFormat = parsedFormat;
        }

        // SPEC-029: Format-aware sanitization
        // Plain text: Strip all HTML tags
        // Markdown: Preserve markdown syntax, only check for malicious patterns
        var sanitizedTitle = _xssProtection.Sanitize(command.Title);
        var sanitizedPromptText = contentFormat == Domain.Enums.ContentFormat.Markdown
            ? SanitizeMarkdownInput(command.PromptText)
            : _xssProtection.Sanitize(command.PromptText);
        var sanitizedDescription = string.IsNullOrWhiteSpace(command.Description)
            ? null
            : _xssProtection.Sanitize(command.Description);

        // Create domain value objects
        var title = Title.Create(sanitizedTitle);
        var promptText = PromptText.Create(sanitizedPromptText);
        var description = sanitizedDescription != null
            ? Description.Create(sanitizedDescription)
            : null;

        var metadata = command.Metadata != null
            ? PromptMetadata.Create(
                command.Metadata.PromptType,
                command.Metadata.TargetModels,
                command.Metadata.Languages,
                command.Metadata.UseCaseTags)
            : PromptMetadata.Empty();

        // Create aggregate using factory method
        var prompt = Prompt.CreateByUser(
            title,
            promptText,
            description ?? Description.Create(""), // Provide empty description if null
            metadata,
            command.OwnerUserId,
            command.OwnerName,
            command.OwnerEmail,
            contentFormat);

        // Persist
        await _promptRepository.AddAsync(prompt, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prompt);
    }

    /// <summary>
    /// Updates an existing prompt (authenticated users only).
    /// </summary>
    public async Task<PromptDto> UpdatePromptAsync(UpdatePromptCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.RequestorUserId))
            throw new InvalidOperationException("User must be authenticated to update prompts");

        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        // Parse ContentFormat (only if provided, otherwise use existing format)
        Domain.Enums.ContentFormat? contentFormat = null;
        if (!string.IsNullOrWhiteSpace(command.ContentFormat) &&
            Enum.TryParse<Domain.Enums.ContentFormat>(command.ContentFormat, ignoreCase: true, out var parsedFormat))
        {
            contentFormat = parsedFormat;
        }

        // Determine the format to use for sanitization (new format if provided, otherwise existing)
        var effectiveFormat = contentFormat ?? prompt.ContentFormat;

        // SPEC-029: Format-aware sanitization
        var sanitizedTitle = _xssProtection.Sanitize(command.Title);
        var sanitizedPromptText = effectiveFormat == Domain.Enums.ContentFormat.Markdown
            ? SanitizeMarkdownInput(command.PromptText)
            : _xssProtection.Sanitize(command.PromptText);
        var sanitizedDescription = string.IsNullOrWhiteSpace(command.Description)
            ? null
            : _xssProtection.Sanitize(command.Description);

        // Create new domain value objects
        var title = Title.Create(sanitizedTitle);
        var promptText = PromptText.Create(sanitizedPromptText);
        var description = sanitizedDescription != null
            ? Description.Create(sanitizedDescription)
            : null;

        var metadata = command.Metadata != null
            ? PromptMetadata.Create(
                command.Metadata.PromptType,
                command.Metadata.TargetModels,
                command.Metadata.Languages,
                command.Metadata.UseCaseTags)
            : PromptMetadata.Empty();

        // Update through aggregate method (enforces ownership rules)
        prompt.Update(
            title,
            promptText,
            description,
            metadata,
            command.RequestorUserId,
            contentFormat);

        _promptRepository.Update(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prompt);
    }

    /// <summary>
    /// Rates a prompt (authenticated users only).
    /// </summary>
    public async Task<PromptDto> RatePromptAsync(RatePromptCommand command, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.RaterUserId))
            throw new InvalidOperationException("User must be authenticated to rate prompts");

        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        // Prevent authors from rating their own prompts
        if (!string.IsNullOrWhiteSpace(prompt.Ownership.OwnerUserId) &&
            prompt.Ownership.OwnerUserId == command.RaterUserId)
        {
            throw new UnauthorizedAccessException("You cannot rate your own prompt");
        }

        // Check if user has already rated this prompt
        var existingRating = await _ratingRepository.GetByPromptAndUserAsync(
            promptId,
            command.RaterUserId,
            cancellationToken);

        var isNewRating = existingRating == null;

        // Create or update the rating
        if (existingRating == null)
        {
            // Create new rating
            var newRating = DomainRating.Submit(promptId, command.RatingValue, command.RaterUserId);
            await _ratingRepository.AddAsync(newRating, cancellationToken);
        }
        else
        {
            // Update existing rating
            existingRating.Update(command.RatingValue);
            _ratingRepository.Update(existingRating);
        }

        var rating = Rating.Create(command.RatingValue);
        prompt.Rate(rating, isNewRating);

        _promptRepository.Update(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Recalculate average rating from the repository
        var (count, average) = await _ratingRepository.GetStatisticsAsync(promptId, cancellationToken);

        if (count > 0)
        {
            prompt.UpdateAverageRating(average, count);
            _promptRepository.Update(prompt);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return MapToDto(prompt);
    }

    /// <summary>
    /// Hides a prompt (moderation).
    /// </summary>
    public async Task<PromptDto> HidePromptAsync(HidePromptCommand command, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        prompt.Hide(command.Reason, command.ModeratedByUserId);

        _promptRepository.Update(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prompt);
    }

    /// <summary>
    /// Unhides a prompt (restores visibility).
    /// </summary>
    public async Task<PromptDto> UnhidePromptAsync(UnhidePromptCommand command, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        prompt.Unhide(command.ModeratedByUserId);

        _promptRepository.Update(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(prompt);
    }

    /// <summary>
    /// Records a prompt view.
    /// </summary>
    public async Task RecordViewAsync(RecordPromptViewCommand command, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        var viewerSessionId = Guid.Parse(command.ViewerSessionId);

        // Check if this session has already viewed this prompt
        var hasViewed = await _promptRepository.HasViewedAsync(promptId, viewerSessionId, cancellationToken);

        if (!hasViewed)
        {
            prompt.RecordView(viewerSessionId);
            // No need to call Update() - entity is already tracked by EF Core from GetByIdAsync
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Records a prompt copy (authenticated users only).
    /// </summary>
    public async Task RecordCopyAsync(RecordPromptCopyCommand command, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(command.PromptId);
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken)
            ?? throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        prompt.RecordCopy();

        // No need to call Update() - entity is already tracked by EF Core from GetByIdAsync
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Deletes a prompt.
    /// </summary>
    public async Task DeletePromptAsync(Guid promptId, CancellationToken cancellationToken = default)
    {
        var prompt = await _promptRepository.GetByIdAsync(PromptId.Create(promptId), cancellationToken);
        if (prompt == null)
        {
            throw new KeyNotFoundException($"Prompt with ID {promptId} not found.");
        }

        _promptRepository.Delete(prompt);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Queries

    /// <summary>
    /// Gets a single prompt by ID.
    /// </summary>
    public async Task<PromptDto?> GetPromptByIdAsync(GetPromptByIdQuery query, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(query.PromptId);
        var prompt = await _promptRepository.GetByIdNoTrackingAsync(promptId, cancellationToken);

        if (prompt == null)
            return null;

        // Filter hidden prompts unless explicitly included
        if (!query.IncludeHidden && !prompt.IsVisible())
            return null;

        var dto = MapToDto(prompt);

        // Override stored count with actual visible comment count for accuracy
        dto.CommentCount = await _commentRepository.GetCommentCountAsync(
            prompt.Id,
            includeHidden: false,
            includeDeleted: false,
            cancellationToken);

        return dto;
    }

    /// <summary>
    /// Searches prompts with various filters.
    /// </summary>
    public async Task<PromptListResult> SearchPromptsAsync(SearchPromptsQuery query, CancellationToken cancellationToken = default)
    {
        List<Prompt> prompts;
        int totalCount;

        // Determine sort order (default to Relevance for search, Newest otherwise)
        var sortBy = query.SortBy ?? (string.IsNullOrWhiteSpace(query.SearchTerm) ? PromptSortBy.Newest : PromptSortBy.Relevance);

        // Apply filters based on query
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var searchResults = await _promptRepository.SearchAsync(query.SearchTerm, query.Skip, query.Take, sortBy, cancellationToken);
            prompts = searchResults.ToList();
            totalCount = await _promptRepository.GetCountAsync(cancellationToken); // Simplified - ideally count should match search
        }
        else if (query.Tags?.Any() == true)
        {
            var tagResults = await _promptRepository.GetByTagsAsync(query.Tags, query.Skip, query.Take, sortBy, cancellationToken);
            prompts = tagResults.ToList();
            totalCount = await _promptRepository.GetCountAsync(cancellationToken); // Simplified
        }
        else if (!string.IsNullOrWhiteSpace(query.OwnerUserId))
        {
            var userResults = await _promptRepository.GetByOwnerUserIdAsync(query.OwnerUserId, query.Skip, query.Take, sortBy, cancellationToken);
            prompts = userResults.ToList();
            // Use dedicated count method instead of fetching all records
            totalCount = await _promptRepository.GetCountByOwnerUserIdAsync(query.OwnerUserId, cancellationToken);
        }
        else
        {
            // Get all prompts (visible only by default)
            if (query.IncludeHidden)
            {
                var allResults = await _promptRepository.GetAllAsync(query.Skip, query.Take, sortBy, cancellationToken);
                prompts = allResults.ToList();
                totalCount = await _promptRepository.GetCountAsync(cancellationToken);
            }
            else
            {
                var visibleResults = await _promptRepository.GetVisiblePromptsAsync(query.Skip, query.Take, sortBy, cancellationToken);
                prompts = visibleResults.ToList();
                totalCount = await _promptRepository.GetVisibleCountAsync(cancellationToken);
            }
        }

        // Filter hidden prompts if needed
        if (!query.IncludeHidden)
        {
            prompts = prompts.Where(p => p.IsVisible()).ToList();
        }

        // Apply metadata filters (PromptType, TargetModels, Languages, UseCaseTags)
        prompts = ApplyMetadataFilters(prompts, query);

        // Batch query for comment counts to avoid N+1 query
        var promptIds = prompts.Select(p => p.Id).ToList();
        var commentCounts = await _commentRepository.GetCommentCountsByPromptIdsAsync(
            promptIds,
            includeHidden: false,
            includeDeleted: false,
            cancellationToken);

        // Map to DTOs with batched comment counts
        var items = prompts.Select(prompt =>
        {
            var dto = MapToListDto(prompt);
            // Use batched comment count lookup
            dto.CommentCount = commentCounts.TryGetValue(prompt.Id, out var count) ? count : 0;
            return dto;
        }).ToList();

        return new PromptListResult
        {
            items = items,
            totalCount = totalCount,
            skip = query.Skip,
            take = query.Take
        };
    }

    /// <summary>
    /// Apply metadata-based filters (PromptType, TargetModels, Languages, UseCaseTags)
    /// </summary>
    private static List<Prompt> ApplyMetadataFilters(List<Prompt> prompts, SearchPromptsQuery query)
    {
        // Filter by PromptType
        if (!string.IsNullOrWhiteSpace(query.PromptType))
        {
            prompts = prompts.Where(p =>
                p.Metadata.PromptType?.Equals(query.PromptType, StringComparison.OrdinalIgnoreCase) == true
            ).ToList();
        }

        // Filter by TargetModels
        if (query.TargetModels?.Any() == true)
        {
            prompts = prompts.Where(p =>
                p.Metadata.TargetModels != null &&
                query.TargetModels.Any(model =>
                    p.Metadata.TargetModels.Contains(model, StringComparer.OrdinalIgnoreCase)
                )
            ).ToList();
        }

        // Filter by Languages
        if (query.Languages?.Any() == true)
        {
            prompts = prompts.Where(p =>
                p.Metadata.Languages != null &&
                query.Languages.Any(lang =>
                    p.Metadata.Languages.Contains(lang, StringComparer.OrdinalIgnoreCase)
                )
            ).ToList();
        }

        // Filter by UseCaseTags
        if (query.UseCaseTags?.Any() == true)
        {
            prompts = prompts.Where(p =>
                p.Metadata.UseCaseTags != null &&
                query.UseCaseTags.Any(tag =>
                    p.Metadata.UseCaseTags.Contains(tag, StringComparer.OrdinalIgnoreCase)
                )
            ).ToList();
        }

        return prompts;
    }

    #endregion

    #region Mapping

    private static PromptDto MapToDto(Prompt prompt)
    {
        return new PromptDto
        {
            Id = prompt.Id.Value,
            Title = prompt.Title.Value,
            PromptText = prompt.PromptText.Value,
            Description = prompt.Description?.Value,
            ContentFormat = prompt.ContentFormat.ToString(),

            Metadata = !prompt.Metadata.IsEmpty()
                ? new PromptMetadataDto
                {
                    PromptType = prompt.Metadata.PromptType,
                    TargetModels = prompt.Metadata.TargetModels.ToList(),
                    Languages = prompt.Metadata.Languages.ToList(),
                    UseCaseTags = prompt.Metadata.UseCaseTags.ToList()
                }
                : null,

            OwnerUserId = prompt.Ownership.OwnerUserId,
            OwnerName = prompt.Ownership.OwnerName,
            OwnerEmail = prompt.OwnerEmail,
            IsClaimed = prompt.Ownership.IsClaimed,
            IsAnonymous = prompt.Ownership.IsAnonymous,

            ViewCount = prompt.ViewCount,
            CopyCount = prompt.CopyCount,
            CommentCount = prompt.CommentCount,
            AverageRating = prompt.AverageRating,
            RatingCount = prompt.RatingCount,

            IsHidden = prompt.ModerationInfo.IsHidden,
            ModerationReason = prompt.ModerationInfo.ModerationReason,
            ModeratedByUserId = prompt.ModerationInfo.ModeratedByUserId,
            ModeratedAt = prompt.ModerationInfo.ModeratedAt,

            CreatedAt = prompt.CreatedAt,
            UpdatedAt = prompt.UpdatedAt
        };
    }

    private static PromptListDto MapToListDto(Prompt prompt)
    {
        return new PromptListDto
        {
            Id = prompt.Id.Value,
            Title = prompt.Title.Value,
            Description = prompt.Description?.Value,
            ContentFormat = prompt.ContentFormat.ToString(),

            ViewCount = prompt.ViewCount,
            CopyCount = prompt.CopyCount,
            CommentCount = prompt.CommentCount,
            AverageRating = prompt.AverageRating,
            RatingCount = prompt.RatingCount,

            OwnerName = prompt.Ownership.OwnerName,
            IsAnonymous = prompt.Ownership.IsAnonymous,

            UseCaseTags = prompt.Metadata.UseCaseTags.ToList(),

            CreatedAt = prompt.CreatedAt,
            UpdatedAt = prompt.UpdatedAt
        };
    }

    /// <summary>
    /// Sanitize markdown input text while preserving markdown syntax.
    /// SPEC-029: Rich Text & Markdown Support.
    /// Markdown text is stored as-is (to preserve syntax), but we check for
    /// obvious malicious patterns and reject if detected.
    /// </summary>
    private string SanitizeMarkdownInput(string markdownText)
    {
        if (string.IsNullOrWhiteSpace(markdownText))
        {
            return markdownText;
        }

        // Check for malicious patterns
        if (_xssProtection.IsPotentiallyMalicious(markdownText))
        {
            // For markdown, we're more permissive since users need to write code examples
            // Only reject if there are HTML script tags or event handlers
            var dangerousPatterns = new[]
            {
                "<script", "javascript:", "onerror=", "onload=", "onclick=",
                "<iframe", "<object", "<embed"
            };

            var lowerText = markdownText.ToLowerInvariant();
            foreach (var pattern in dangerousPatterns)
            {
                if (lowerText.Contains(pattern))
                {
                    throw new ArgumentException(
                        $"Markdown content contains potentially malicious pattern: {pattern}. " +
                        "Please remove script tags and event handlers.");
                }
            }
        }

        // Return markdown as-is (rendering and sanitization happen client-side)
        // The rendered HTML will be sanitized by the client using the markdown sanitizer
        return markdownText;
    }
    #endregion
}
