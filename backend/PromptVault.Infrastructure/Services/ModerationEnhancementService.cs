using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;
using System.Diagnostics;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Implementation of enhanced moderation service for admin dashboard v2.
/// Provides unified feed and bulk operations with transaction support.
/// Phase 3: Updated to use Infrastructure.Persistence.PromptVaultDbContext
/// </summary>
public class ModerationEnhancementService : IModerationEnhancementService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<ModerationEnhancementService> _logger;

    public ModerationEnhancementService(
        PromptVaultDbContext context,
        ILogger<ModerationEnhancementService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get unified moderation feed combining flags, hidden content, and recent actions.
    /// </summary>
    public async Task<UnifiedModerationFeedDto> GetUnifiedFeedAsync(
        UnifiedModerationFeedQuery query,
        CancellationToken ct = default)
    {
        var items = new List<ModerationFeedItemDto>();

        // Get flags if requested
        if (query.Type == "all" || query.Type == "flag")
        {
            var flags = await GetFlagsAsync(query, ct);
            items.AddRange(flags);
        }

        // Get hidden content if requested
        if (query.Type == "all" || query.Type == "hidden_content")
        {
            var hiddenContent = await GetHiddenContentAsync(query, ct);
            items.AddRange(hiddenContent);
        }

        // Get recent actions if requested
        if (query.Type == "all" || query.Type == "action")
        {
            var actions = await GetRecentActionsAsync(query, ct);
            items.AddRange(actions);
        }

        // Sort items
        items = query.SortBy == "priority"
            ? items.OrderByDescending(i => i.Priority).ThenByDescending(i => i.CreatedAt).ToList()
            : items.OrderByDescending(i => i.CreatedAt).ToList();

        // Apply pagination
        var totalCount = items.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);
        var pagedItems = items
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        // Get summary
        var summary = await GetSummaryAsync(ct);

        return new UnifiedModerationFeedDto
        {
            Items = pagedItems,
            Pagination = new PaginationDto
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNext = query.Page < totalPages,
                HasPrevious = query.Page > 1
            },
            Summary = summary
        };
    }

    /// <summary>
    /// Perform bulk moderation action on multiple flags.
    /// Uses transaction to ensure atomicity.
    /// </summary>
    public async Task<BulkModerationResultDto> BulkModerateAsync(
        BulkModerationCommand command,
        string moderatorId,
        CancellationToken ct = default)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new BulkModerationResultDto
        {
            ModeratorId = moderatorId
        };

        if (command.FlagIds.Count == 0)
        {
            throw new InvalidOperationException("No flag IDs provided");
        }

        if (command.FlagIds.Count > 100)
        {
            throw new InvalidOperationException("Cannot process more than 100 flags at once");
        }

        // Use transaction for atomicity
        using var transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            foreach (var flagId in command.FlagIds)
            {
                try
                {
                    await ProcessSingleFlagAsync(flagId, command.Action, command.Reason, moderatorId, ct);
                    result.SuccessfulIds.Add(flagId);
                    result.SuccessCount++;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to process flag {FlagId}", flagId);
                    result.Errors.Add(new BulkModerationErrorDto
                    {
                        FlagId = flagId,
                        Error = ex.Message
                    });
                    result.FailedCount++;
                }
            }

            // Commit transaction only if all succeeded
            if (result.FailedCount == 0)
            {
                await transaction.CommitAsync(ct);
                _logger.LogInformation(
                    "Bulk moderation completed successfully: {SuccessCount} flags processed by {ModeratorId}",
                    result.SuccessCount, moderatorId);
            }
            else
            {
                await transaction.RollbackAsync(ct);
                _logger.LogWarning(
                    "Bulk moderation rolled back: {SuccessCount} succeeded, {FailedCount} failed",
                    result.SuccessCount, result.FailedCount);
                
                // Clear success list since transaction was rolled back
                result.SuccessfulIds.Clear();
                result.SuccessCount = 0;
            }
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            _logger.LogError(ex, "Bulk moderation transaction failed");
            throw;
        }

        stopwatch.Stop();
        result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;
        result.CompletedAt = DateTime.UtcNow;

        return result;
    }

    #region Private Helper Methods

    private async Task<List<ModerationFeedItemDto>> GetFlagsAsync(
        UnifiedModerationFeedQuery query,
        CancellationToken ct)
    {
        var flagsQuery = _context.ModerationFlags.AsNoTracking();

        // Apply status filter
        if (query.Status != "all")
        {
            var statusEnum = Enum.Parse<Domain.Aggregates.Moderation.FlagStatus>(query.Status, ignoreCase: true);
            flagsQuery = flagsQuery.Where(f => f.Status == statusEnum);
        }

        // Apply content type filter
        if (query.ContentType != "all")
        {
            if (query.ContentType == "prompt")
            {
                flagsQuery = flagsQuery.Where(f => f.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt);
            }
            else if (query.ContentType == "comment")
            {
                flagsQuery = flagsQuery.Where(f => f.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Comment);
            }
        }

        // Apply date filters
        if (query.StartDate.HasValue)
        {
            flagsQuery = flagsQuery.Where(f => f.CreatedAt >= query.StartDate.Value);
        }
        if (query.EndDate.HasValue)
        {
            flagsQuery = flagsQuery.Where(f => f.CreatedAt <= query.EndDate.Value);
        }

        var flags = await flagsQuery.ToListAsync(ct);

        return flags.Select(f => new ModerationFeedItemDto
        {
            Type = "flag",
            Id = f.Id.Value.ToString(),
            ContentType = f.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt ? "prompt" : "comment",
            ContentId = f.TargetId,
            ContentTitle = f.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt 
                ? _context.Prompts.FirstOrDefault(p => p.Id.Value == f.TargetId)?.Title.Value 
                : "Comment",
            Status = f.Status.ToString(),
            Reason = f.Reason.ToString(),
            SubmittedByUserId = f.ReportedByUserId,
            ModeratorId = f.ReviewedByUserId,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.ReviewedAt,
            Priority = CalculateFlagPriority(f),
            Notes = f.ResolutionNotes
        }).ToList();
    }

    private async Task<List<ModerationFeedItemDto>> GetHiddenContentAsync(
        UnifiedModerationFeedQuery query,
        CancellationToken ct)
    {
        var items = new List<ModerationFeedItemDto>();

        // Get hidden prompts
        if (query.ContentType == "all" || query.ContentType == "prompt")
        {
            var promptsQuery = _context.Prompts
                .AsNoTracking()
                .Where(p => p.ModerationInfo.IsHidden);

            if (query.StartDate.HasValue)
            {
                promptsQuery = promptsQuery.Where(p => p.CreatedAt >= query.StartDate.Value);
            }
            if (query.EndDate.HasValue)
            {
                promptsQuery = promptsQuery.Where(p => p.CreatedAt <= query.EndDate.Value);
            }

            var prompts = await promptsQuery.ToListAsync(ct);
            items.AddRange(prompts.Select(p => new ModerationFeedItemDto
            {
                Type = "hidden_content",
                Id = p.Id.Value.ToString(),
                ContentType = "prompt",
                ContentId = p.Id.Value,
                ContentTitle = p.Title.Value,
                Status = "hidden",
                Reason = p.ModerationInfo.ModerationReason, // Property name is ModerationReason not HiddenReason
                ModeratorId = p.ModerationInfo.ModeratedByUserId,
                CreatedAt = p.CreatedAt,
                Priority = 5, // Medium priority for hidden content
                Notes = null
            }));
        }

        // Get hidden comments
        if (query.ContentType == "all" || query.ContentType == "comment")
        {
            var commentsQuery = _context.Comments
                .AsNoTracking()
                .Where(c => c.IsHidden);

            if (query.StartDate.HasValue)
            {
                commentsQuery = commentsQuery.Where(c => c.CreatedAt >= query.StartDate.Value);
            }
            if (query.EndDate.HasValue)
            {
                commentsQuery = commentsQuery.Where(c => c.CreatedAt <= query.EndDate.Value);
            }

            var comments = await commentsQuery.ToListAsync(ct);
            items.AddRange(comments.Select(c => new ModerationFeedItemDto
            {
                Type = "hidden_content",
                Id = c.Id.ToString(),
                ContentType = "comment",
                ContentId = c.Id,
                ContentTitle = "Comment", // Comments don't have titles
                Status = "hidden",
                Reason = null, // Hidden metadata not yet implemented in Phase 3
                ModeratorId = null,
                CreatedAt = c.CreatedAt,
                Priority = 5,
                Notes = null
            }));
        }

        return items;
    }

    private async Task<List<ModerationFeedItemDto>> GetRecentActionsAsync(
        UnifiedModerationFeedQuery query,
        CancellationToken ct)
    {
        var actionsQuery = _context.ModerationActions
            .AsNoTracking()
            .OrderByDescending(a => a.PerformedAt)
            .Take(100); // Limit recent actions

        if (query.StartDate.HasValue)
        {
            actionsQuery = (IOrderedQueryable<ModerationAction>)actionsQuery.Where(a => a.PerformedAt >= query.StartDate.Value);
        }
        if (query.EndDate.HasValue)
        {
            actionsQuery = (IOrderedQueryable<ModerationAction>)actionsQuery.Where(a => a.PerformedAt <= query.EndDate.Value);
        }

        var actions = await actionsQuery.ToListAsync(ct);

        return actions.Select(a => new ModerationFeedItemDto
        {
            Type = "action",
            Id = a.Id.ToString(),
            ContentType = a.TargetType,
            ContentId = Guid.TryParse(a.TargetId, out var tid) ? tid : null,
            ContentTitle = a.TargetTitle,
            Status = a.ActionType.ToLower().Contains("hide") ? "hidden" : "resolved",
            Reason = a.Reason,
            ModeratorId = a.PerformedByUserId,
            CreatedAt = a.PerformedAt,
            Priority = 3, // Low priority for completed actions
            Notes = null
        }).ToList();
    }

    private async Task<ModerationFeedSummaryDto> GetSummaryAsync(CancellationToken ct)
    {
        var pendingFlags = await _context.ModerationFlags
            .CountAsync(f => f.Status == Domain.Aggregates.Moderation.FlagStatus.Pending, ct);

        var hiddenPrompts = await _context.Prompts
            .CountAsync(p => p.ModerationInfo.IsHidden, ct);

        var hiddenComments = await _context.Comments
            .CountAsync(c => c.IsHidden, ct);

        var today = DateTime.UtcNow.Date;
        var actionsToday = await _context.ModerationActions
            .CountAsync(a => a.PerformedAt >= today, ct);

        // Calculate average response time for resolved flags
        var resolvedFlags = await _context.ModerationFlags
            .Where(f => f.Status == Domain.Aggregates.Moderation.FlagStatus.Actioned && f.ReviewedAt.HasValue)
            .Select(f => new { f.CreatedAt, f.ReviewedAt })
            .ToListAsync(ct);

        var avgResponseTimeHours = resolvedFlags.Any()
            ? resolvedFlags.Average(f => (f.ReviewedAt!.Value - f.CreatedAt).TotalHours)
            : 0;

        return new ModerationFeedSummaryDto
        {
            PendingFlags = pendingFlags,
            HiddenContent = hiddenPrompts + hiddenComments,
            ActionsToday = actionsToday,
            AverageResponseTimeHours = Math.Round(avgResponseTimeHours, 2)
        };
    }

    private int CalculateFlagPriority(Domain.Aggregates.Moderation.ModerationFlag flag)
    {
        // Priority scoring:
        // - Pending: 10 (highest)
        // - Multiple reports on same content: +2
        // - Age > 7 days: +3
        // - Offensive/Spam: +2
        // - Resolved/Dismissed: 1 (lowest)

        // Flag.Status is now enum, not string
        if (flag.Status == Domain.Aggregates.Moderation.FlagStatus.Actioned ||
            flag.Status == Domain.Aggregates.Moderation.FlagStatus.Dismissed)
        {
            return 1;
        }

        var priority = 10; // Start with high priority for pending

        var age = (DateTime.UtcNow - flag.CreatedAt).TotalDays;
        if (age > 7)
        {
            priority += 3;
        }

        // Flag.Reason is now enum, not string - check specific values
        if (flag.Reason == Domain.Aggregates.Moderation.FlagReason.Offensive ||
            flag.Reason == Domain.Aggregates.Moderation.FlagReason.Spam)
        {
            priority += 2;
        }

        return priority;
    }

    private async Task ProcessSingleFlagAsync(
        string flagId,
        string action,
        string? reason,
        string moderatorId,
        CancellationToken ct)
    {
        var flagIdGuid = Guid.Parse(flagId);
        var flag = await _context.ModerationFlags
            .FirstOrDefaultAsync(f => f.Id.Value == flagIdGuid, ct);
        
        if (flag == null)
        {
            throw new InvalidOperationException($"Flag {flagId} not found");
        }

        if (flag.Status != Domain.Aggregates.Moderation.FlagStatus.Pending)
        {
            throw new InvalidOperationException($"Flag {flagId} is not pending (status: {flag.Status})");
        }

        switch (action.ToLower())
        {
            case "resolve":
                flag.MarkAsActioned(moderatorId, reason ?? "Resolved via bulk moderation");
                break;

            case "dismiss":
                flag.Dismiss(moderatorId, reason ?? "Dismissed via bulk moderation");
                break;

            case "hide_content":
                // Hide the content and mark flag as resolved
                await HideContentForFlagAsync(flag, moderatorId, reason, ct);
                flag.MarkAsActioned(moderatorId, "Content hidden via bulk moderation");
                break;

            default:
                throw new InvalidOperationException($"Unknown action: {action}");
        }

        // Create moderation action audit
        var contentType = flag.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt ? "prompt" : "comment";
        var contentId = flag.TargetId.ToString();
        var contentTitle = flag.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt 
            ? _context.Prompts.FirstOrDefault(p => p.Id.Value == flag.TargetId)?.Title.Value
            : "Comment";

        var moderationAction = new ModerationAction
        {
            ActionType = action,
            TargetType = contentType,
            TargetId = contentId,
            TargetTitle = contentTitle ?? "Unknown",
            Reason = reason ?? $"Bulk moderation: {action}",
            PerformedByUserId = moderatorId,
            PerformedAt = DateTime.UtcNow
        };
        _context.ModerationActions.Add(moderationAction);

        await _context.SaveChangesAsync(ct);
    }

    private async Task HideContentForFlagAsync(
        Domain.Aggregates.Moderation.ModerationFlag flag,
        string moderatorId,
        string? reason,
        CancellationToken ct)
    {
        if (flag.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Prompt)
        {
            var prompt = await _context.Prompts
                .FirstOrDefaultAsync(p => p.Id.Value == flag.TargetId, ct);
            if (prompt != null && !prompt.ModerationInfo.IsHidden)
            {
                prompt.Hide(moderatorId, reason ?? "Flagged content");
            }
        }
        else if (flag.TargetType == Domain.Aggregates.Moderation.FlagTargetType.Comment)
        {
            var comment = await _context.Comments
                .FirstOrDefaultAsync(c => c.Id.Value == flag.TargetId, ct);
            if (comment != null && !comment.IsHidden)
            {
                comment.Hide(reason ?? "Flagged content", moderatorId);
            }
        }
    }

    #endregion
}
