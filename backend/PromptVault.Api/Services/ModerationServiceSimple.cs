using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.Moderation.Requests;
using PromptVault.Contracts.Moderation.Responses;
using PromptVault.Core.Interfaces.Services;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Services;

public class ModerationServiceSimple : IModerationService
{
    private readonly PromptVaultDbContext _dbContext;
    private readonly IModerationFlagRepository _flagRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ModerationServiceSimple> _logger;
    private const int MaxFlagsPerHour = 10;

    public ModerationServiceSimple(
        PromptVaultDbContext dbContext,
        IModerationFlagRepository flagRepository,
        IUnitOfWork unitOfWork,
        ILogger<ModerationServiceSimple> logger)
    {
        _dbContext = dbContext;
        _flagRepository = flagRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<FlagResponse> FlagPromptAsync(Guid promptId, string userId, FlagSubmissionRequest request)
    {
        // Verify prompt exists
        var promptIdValue = PromptId.Create(promptId);
        var prompt = await _dbContext.Prompts.FindAsync(promptIdValue);
        if (prompt == null)
            throw new InvalidOperationException($"Prompt {promptId} not found");

        // Prevent self-flagging
        if (prompt.Ownership.OwnerUserId == userId)
            throw new InvalidOperationException("You cannot flag your own content");

        // Check for duplicate flag
        var hasFlagged = await _flagRepository.HasUserFlaggedAsync(FlagTargetType.Prompt, promptId, userId);
        if (hasFlagged)
            throw new InvalidOperationException("You have already flagged this content");

        // Rate limiting
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentFlagsCount = await _dbContext.ModerationFlags
            .Where(f => f.ReportedByUserId == userId && f.CreatedAt > oneHourAgo)
            .CountAsync();

        if (recentFlagsCount >= MaxFlagsPerHour)
            throw new InvalidOperationException($"Rate limit exceeded. You can submit up to {MaxFlagsPerHour} flags per hour.");

        // Map reason string to enum
        var reason = MapReasonToEnum(request.Reason);

        // Create flag using DDD aggregate
        var flag = ModerationFlag.Create(FlagTargetType.Prompt, promptId, userId, reason, request.Details);

        await _flagRepository.AddAsync(flag);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("[ModerationAction.FlagCreated] Flag {FlagId} created for prompt {PromptId}", flag.Id, promptId);

        return MapToFlagResponse(flag);
    }

    public async Task<FlagResponse> FlagCommentAsync(Guid commentId, string userId, FlagSubmissionRequest request)
    {
        // Verify comment exists
        var commentIdValue = CommentId.Create(commentId);
        var comment = await _dbContext.Comments.FindAsync(commentIdValue);
        if (comment == null)
            throw new InvalidOperationException($"Comment {commentId} not found");

        // Check for duplicate flag
        var hasFlagged = await _flagRepository.HasUserFlaggedAsync(FlagTargetType.Comment, commentId, userId);
        if (hasFlagged)
            throw new InvalidOperationException("You have already flagged this content");

        // Rate limiting
        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentFlagsCount = await _dbContext.ModerationFlags
            .Where(f => f.ReportedByUserId == userId && f.CreatedAt > oneHourAgo)
            .CountAsync();

        if (recentFlagsCount >= MaxFlagsPerHour)
            throw new InvalidOperationException($"Rate limit exceeded. You can submit up to {MaxFlagsPerHour} flags per hour.");

        // Map reason string to enum
        var reason = MapReasonToEnum(request.Reason);

        // Create flag using DDD aggregate
        var flag = ModerationFlag.Create(FlagTargetType.Comment, commentId, userId, reason, request.Details);

        await _flagRepository.AddAsync(flag);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("[ModerationAction.FlagCreated] Flag {FlagId} created for comment {CommentId}", flag.Id, commentId);

        return MapToFlagResponse(flag);
    }

    public Task<FlagResponse?> GetFlagByIdAsync(string flagId, string userId, bool isAdmin)
    {
        return Task.FromResult<FlagResponse?>(null);
    }

    public async Task<(List<ModerationQueueItemResponse>, string?, bool)> GetQueueAsync(
        string status, string? reason, string? contentType, string? cursor, int limit)
    {
        _logger.LogInformation(
            "GetQueue called: Status={Status}, Reason={Reason}, ContentType={ContentType}, Limit={Limit}",
            status, reason, contentType, limit);

        // Map status string to enum
        var statusEnum = status.ToLowerInvariant() switch
        {
            "pending" => FlagStatus.Pending,
            "under_review" => FlagStatus.UnderReview,
            "resolved" => FlagStatus.Reviewed,
            "dismissed" => FlagStatus.Dismissed,
            "content_deleted" => FlagStatus.Actioned,
            _ => FlagStatus.Pending
        };

        // Build query
        var query = _dbContext.ModerationFlags.AsQueryable();

        // Filter by status
        query = query.Where(f => f.Status == statusEnum);

        // Filter by reason if specified
        if (!string.IsNullOrEmpty(reason))
        {
            var reasonEnum = MapReasonToEnum(reason);
            query = query.Where(f => f.Reason == reasonEnum);
        }

        // Filter by content type if specified
        if (!string.IsNullOrEmpty(contentType))
        {
            var targetType = contentType.ToLowerInvariant() == "prompt"
                ? FlagTargetType.Prompt
                : FlagTargetType.Comment;
            query = query.Where(f => f.TargetType == targetType);
        }

        // Order by creation date (oldest first for pending)
        query = query.OrderBy(f => f.CreatedAt);

        // Get items
        var flags = await query.Take(limit + 1).ToListAsync();

        // Check if there are more items
        var hasMore = flags.Count > limit;
        if (hasMore)
        {
            flags = flags.Take(limit).ToList();
        }

        // Map to response items
        var items = new List<ModerationQueueItemResponse>();
        foreach (var flag in flags)
        {
            var flagResponse = MapToFlagResponse(flag);

            // Get content preview and details
            string contentPreview = "[Content not available]";
            string contentFull = "[Content not available]";
            string contentAuthor = "Unknown";

            if (flag.TargetType == FlagTargetType.Prompt && flag.TargetId != Guid.Empty)
            {
                var prompt = await _dbContext.Prompts.FindAsync(PromptId.Create(flag.TargetId));
                if (prompt != null)
                {
                    contentPreview = prompt.PromptText.Value.Length > 200
                        ? prompt.PromptText.Value.Substring(0, 200) + "..."
                        : prompt.PromptText.Value;
                    contentFull = prompt.PromptText.Value;
                    contentAuthor = prompt.Ownership.OwnerName ?? "Anonymous";
                }
            }
            else if (flag.TargetType == FlagTargetType.Comment && flag.TargetId != Guid.Empty)
            {
                var comment = await _dbContext.Comments.FindAsync(CommentId.Create(flag.TargetId));
                if (comment != null)
                {
                    contentPreview = comment.CommentText.Length > 200
                        ? comment.CommentText.Substring(0, 200) + "..."
                        : comment.CommentText;
                    contentFull = comment.CommentText;
                    contentAuthor = comment.AuthorName ?? "Anonymous";
                }
            }

            var item = new ModerationQueueItemResponse
            {
                Flag = flagResponse,
                ContentPreview = contentPreview,
                ContentFull = contentFull,
                ContentAuthor = contentAuthor,
                AggregateFlagCount = await _dbContext.ModerationFlags
                    .CountAsync(f => f.TargetType == flag.TargetType && f.TargetId == flag.TargetId),
                IsContentHidden = await IsContentHiddenAsync(flag),
                ModerationReason = await GetModerationReasonAsync(flag)
            };

            items.Add(item);
        }

        _logger.LogInformation("Returning {Count} queue items, HasMore={HasMore}", items.Count, hasMore);

        return (items, null, hasMore);
    }

    private async Task<bool> IsContentHiddenAsync(ModerationFlag flag)
    {
        if (flag.TargetType == FlagTargetType.Prompt)
        {
            var prompt = await _dbContext.Prompts.FindAsync(PromptId.Create(flag.TargetId));
            return prompt?.ModerationInfo.IsHidden ?? false;
        }
        else
        {
            var comment = await _dbContext.Comments.FindAsync(CommentId.Create(flag.TargetId));
            return comment?.IsHidden ?? false;
        }
    }

    private async Task<string?> GetModerationReasonAsync(ModerationFlag flag)
    {
        if (flag.TargetType == FlagTargetType.Prompt)
        {
            var prompt = await _dbContext.Prompts.FindAsync(PromptId.Create(flag.TargetId));
            return prompt?.ModerationInfo.ModerationReason;
        }
        else
        {
            var comment = await _dbContext.Comments.FindAsync(CommentId.Create(flag.TargetId));
            return comment?.ModerationReason;
        }
    }

    public async Task<FlagResponse> ReviewFlagAsync(string flagId, string reviewerId, string newStatus, ReviewFlagRequest request)
    {
        // Parse flagId to ModerationFlagId
        if (!Guid.TryParse(flagId, out var flagGuid))
            throw new ArgumentException($"Invalid flag ID format: {flagId}", nameof(flagId));

        var flagIdValue = ModerationFlagId.Create(flagGuid);

        // Get flag from repository
        var flag = await _flagRepository.GetByIdAsync(flagIdValue);
        if (flag == null)
            throw new InvalidOperationException($"Flag {flagId} not found");

        // Update flag status based on newStatus parameter
        switch (newStatus.ToLowerInvariant())
        {
            case "dismissed":
                flag.Dismiss(reviewerId, request.ResolutionNotes);
                _logger.LogInformation("[ModerationAction.FlagDismissed] Flag {FlagId} dismissed by {ReviewerId}", flagId, reviewerId);
                break;

            case "actioned":
            case "resolved":
            case "content_deleted":
                flag.MarkAsActioned(reviewerId, request.ResolutionNotes);
                _logger.LogInformation("[ModerationAction.FlagActioned] Flag {FlagId} actioned by {ReviewerId}", flagId, reviewerId);

                // If status is content_deleted, also hide the content
                if (newStatus.ToLowerInvariant() == "content_deleted")
                {
                    var hideRequest = new HideContentRequest
                    {
                        Reason = request.ResolutionNotes ?? "Content violated community guidelines"
                    };

                    if (flag.TargetType == FlagTargetType.Prompt)
                    {
                        await HidePromptAsync(flag.TargetId, reviewerId, hideRequest);
                        _logger.LogInformation("[ModerationAction.ContentHidden] Prompt {PromptId} hidden by {ReviewerId}", flag.TargetId, reviewerId);
                    }
                    else if (flag.TargetType == FlagTargetType.Comment)
                    {
                        await HideCommentAsync(flag.TargetId, reviewerId, hideRequest);
                        _logger.LogInformation("[ModerationAction.ContentHidden] Comment {CommentId} hidden by {ReviewerId}", flag.TargetId, reviewerId);
                    }
                }
                break;

            case "under_review":
                flag.MarkUnderReview(reviewerId);
                _logger.LogInformation("[ModerationAction.FlagUnderReview] Flag {FlagId} marked under review by {ReviewerId}", flagId, reviewerId);
                break;

            default:
                throw new ArgumentException($"Invalid status: {newStatus}. Expected 'dismissed', 'actioned', 'resolved', 'content_deleted', or 'under_review'", nameof(newStatus));
        }

        // Save changes
        _flagRepository.Update(flag);
        await _unitOfWork.SaveChangesAsync();

        // Return updated flag as response
        return MapToFlagResponse(flag);
    }

    public async Task<bool> HidePromptAsync(Guid promptId, string moderatorId, HideContentRequest request)
    {
        var promptIdValue = PromptId.Create(promptId);
        var prompt = await _dbContext.Prompts.FindAsync(promptIdValue);

        if (prompt == null)
            throw new InvalidOperationException($"Prompt {promptId} not found");

        if (prompt.ModerationInfo.IsHidden)
            throw new InvalidOperationException("Prompt is already hidden");

        // Hide the prompt using DDD method
        prompt.Hide(request.Reason, moderatorId);

        // Save changes
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "[ModerationAction.ContentHidden] Prompt {PromptId} hidden by {ModeratorId} for reason: {Reason}",
            promptId, moderatorId, request.Reason);

        return true;
    }

    public async Task<bool> UnhidePromptAsync(Guid promptId, string moderatorId, UnhideContentRequest request)
    {
        var promptIdValue = PromptId.Create(promptId);
        var prompt = await _dbContext.Prompts.FindAsync(promptIdValue);

        if (prompt == null)
            throw new InvalidOperationException($"Prompt {promptId} not found");

        if (!prompt.ModerationInfo.IsHidden)
            throw new InvalidOperationException("Prompt is not hidden");

        // Unhide the prompt using DDD method
        prompt.Unhide(moderatorId);

        // Save changes
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "[ModerationAction.ContentUnhidden] Prompt {PromptId} unhidden by {ModeratorId}. Notes: {Notes}",
            promptId, moderatorId, request.Notes ?? "none");

        return true;
    }

    public async Task<bool> HideCommentAsync(Guid commentId, string moderatorId, HideContentRequest request)
    {
        var commentIdValue = CommentId.Create(commentId);
        var comment = await _dbContext.Comments.FindAsync(commentIdValue);

        if (comment == null)
            throw new InvalidOperationException($"Comment {commentId} not found");

        if (comment.IsHidden)
            throw new InvalidOperationException("Comment is already hidden");

        // Hide the comment using DDD method
        comment.Hide(request.Reason, moderatorId);

        // Save changes
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "[ModerationAction.ContentHidden] Comment {CommentId} hidden by {ModeratorId} for reason: {Reason}",
            commentId, moderatorId, request.Reason);

        return true;
    }

    public async Task<bool> UnhideCommentAsync(Guid commentId, string moderatorId, UnhideContentRequest request)
    {
        var commentIdValue = CommentId.Create(commentId);
        var comment = await _dbContext.Comments.FindAsync(commentIdValue);

        if (comment == null)
            throw new InvalidOperationException($"Comment {commentId} not found");

        if (!comment.IsHidden)
            throw new InvalidOperationException("Comment is not hidden");

        // Unhide the comment using DDD method
        comment.Unhide(moderatorId);

        // Save changes
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "[ModerationAction.ContentUnhidden] Comment {CommentId} unhidden by {ModeratorId}. Notes: {Notes}",
            commentId, moderatorId, request.Notes ?? "none");

        return true;
    }

    public async Task<ModerationAnalyticsResponse> GetAnalyticsAsync(DateTime startDate, DateTime endDate)
    {
        // Query flags within date range
        var flags = await _dbContext.ModerationFlags
            .AsNoTracking()
            .Where(f => f.CreatedAt >= startDate && f.CreatedAt <= endDate)
            .ToListAsync();

        var totalFlags = flags.Count;
        var pendingFlags = flags.Count(f => f.Status == FlagStatus.Pending);
        var resolvedFlags = flags.Count(f => f.Status == FlagStatus.Reviewed || f.Status == FlagStatus.Actioned);
        var dismissedFlags = flags.Count(f => f.Status == FlagStatus.Dismissed);

        // Calculate resolution rate
        var resolutionRatePercentage = totalFlags > 0
            ? (double)(resolvedFlags + dismissedFlags) / totalFlags * 100
            : 0;

        // Flags by reason
        var flagsByReason = flags
            .GroupBy(f => f.Reason)
            .Select(g => new FlagReasonCount
            {
                Reason = g.Key switch
                {
                    FlagReason.Spam => "Spam",
                    FlagReason.Offensive => "OffensiveLanguage",
                    FlagReason.Copyright => "CopyrightInfringement",
                    FlagReason.Inappropriate => "MisleadingInformation",
                    _ => "Other"
                },
                Count = g.Count(),
                Percentage = totalFlags > 0 ? (double)g.Count() / totalFlags * 100 : 0
            })
            .ToList();

        // Daily flag counts
        var dailyFlagCounts = flags
            .GroupBy(f => f.CreatedAt.Date)
            .Select(g => new DailyFlagCount
            {
                Date = g.Key,
                Count = g.Count()
            })
            .OrderBy(d => d.Date)
            .ToList();

        // Average resolution time (for reviewed/actioned/dismissed flags)
        var reviewedFlags = flags
            .Where(f => f.ReviewedAt.HasValue &&
                       (f.Status == FlagStatus.Reviewed ||
                        f.Status == FlagStatus.Actioned ||
                        f.Status == FlagStatus.Dismissed))
            .ToList();

        double? averageResolutionTimeHours = null;
        if (reviewedFlags.Any())
        {
            var totalResolutionTime = reviewedFlags
                .Sum(f => (f.ReviewedAt!.Value - f.CreatedAt).TotalHours);
            averageResolutionTimeHours = totalResolutionTime / reviewedFlags.Count;
        }

        // Get unique moderator IDs
        var moderatorIds = flags
            .Where(f => !string.IsNullOrEmpty(f.ReviewedByUserId))
            .Select(f => f.ReviewedByUserId!)
            .Distinct()
            .ToList();

        // Lookup moderator names from Users table
        var moderatorNames = new Dictionary<string, string>();
        if (moderatorIds.Any())
        {
            var users = await _dbContext.Auth0Users
                .AsNoTracking()
                .Where(u => moderatorIds.Contains(u.Id))
                .Select(u => new { u.Id, u.DisplayName, u.Email })
                .ToListAsync();

            foreach (var user in users)
            {
                // Use DisplayName if available, otherwise use email prefix
                var displayName = !string.IsNullOrEmpty(user.DisplayName)
                    ? user.DisplayName
                    : (user.Email?.Split('@')[0] ?? "Unknown");
                moderatorNames[user.Id] = displayName;
            }
        }

        // Moderator activities with actual names
        var moderatorActivities = flags
            .Where(f => !string.IsNullOrEmpty(f.ReviewedByUserId))
            .GroupBy(f => f.ReviewedByUserId)
            .Select(g => new ModeratorActivity
            {
                ModeratorUserId = g.Key!,
                ModeratorName = moderatorNames.ContainsKey(g.Key!)
                    ? moderatorNames[g.Key!]
                    : "Unknown Moderator",
                TotalReviewed = g.Count(),
                Resolved = g.Count(f => f.Status == FlagStatus.Reviewed || f.Status == FlagStatus.Actioned),
                Dismissed = g.Count(f => f.Status == FlagStatus.Dismissed),
                AverageReviewTimeHours = g.Where(f => f.ReviewedAt.HasValue)
                    .Any()
                    ? g.Where(f => f.ReviewedAt.HasValue)
                        .Average(f => (f.ReviewedAt!.Value - f.CreatedAt).TotalHours)
                    : null
            })
            .OrderByDescending(m => m.TotalReviewed)
            .ToList();

        return new ModerationAnalyticsResponse
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalFlags = totalFlags,
            PendingFlags = pendingFlags,
            ResolvedFlags = resolvedFlags,
            DismissedFlags = dismissedFlags,
            FlagsByReason = flagsByReason,
            DailyFlagCounts = dailyFlagCounts,
            AverageResolutionTimeHours = averageResolutionTimeHours,
            ModeratorActivities = moderatorActivities,
            ResolutionRatePercentage = resolutionRatePercentage
        };
    }

    // Helper methods
    private static FlagReason MapReasonToEnum(string reason) => reason switch
    {
        "Spam" => FlagReason.Spam,
        "OffensiveLanguage" => FlagReason.Offensive,
        "CopyrightInfringement" => FlagReason.Copyright,
        "MisleadingInformation" => FlagReason.Inappropriate,
        "Other" => FlagReason.Other,
        _ => throw new ArgumentException($"Invalid reason: {reason}")
    };

    private static FlagResponse MapToFlagResponse(ModerationFlag flag) => new()
    {
        Id = flag.Id.Value.ToString(),
        TargetType = flag.TargetType == FlagTargetType.Prompt ? "prompt" : "comment",
        TargetId = flag.TargetId,
        ReportedBy = flag.ReportedByUserId,
        Reason = flag.Reason switch
        {
            FlagReason.Spam => "Spam",
            FlagReason.Offensive => "OffensiveLanguage",
            FlagReason.Copyright => "CopyrightInfringement",
            FlagReason.Inappropriate => "MisleadingInformation",
            _ => "Other"
        },
        Details = flag.Details,
        Status = flag.Status switch
        {
            FlagStatus.Pending => "pending",
            FlagStatus.UnderReview => "under_review",
            FlagStatus.Reviewed => "resolved",
            FlagStatus.Actioned => "content_deleted",
            FlagStatus.Dismissed => "dismissed",
            _ => "pending"
        },
        ReviewedBy = flag.ReviewedByUserId,
        ReviewedAt = flag.ReviewedAt,
        ResolutionNotes = flag.ResolutionNotes,
        CreatedAt = flag.CreatedAt
    };
}
