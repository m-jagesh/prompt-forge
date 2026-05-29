using PromptVault.Application.Commands;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Queries;
using PromptVault.Contracts.Comments.Responses;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.Repositories;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Application.Services;

/// <summary>
/// Application service for Comment aggregate operations.
/// Orchestrates domain logic and coordinates with repositories.
/// Implements CQRS-lite pattern (command/query separation).
/// </summary>
public class CommentApplicationService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IPromptRepository _promptRepository;
    private readonly IReactionRepository _reactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserMentionService _mentionService;
    private readonly IUserAvatarService _userAvatarService;
    private readonly IXssProtectionService _xssProtection;

    public CommentApplicationService(
        ICommentRepository commentRepository,
        IPromptRepository promptRepository,
        IReactionRepository reactionRepository,
        IUnitOfWork unitOfWork,
        IUserMentionService mentionService,
        IUserAvatarService userAvatarService,
        IXssProtectionService xssProtection)
    {
        _commentRepository = commentRepository ?? throw new ArgumentNullException(nameof(commentRepository));
        _promptRepository = promptRepository ?? throw new ArgumentNullException(nameof(promptRepository));
        _reactionRepository = reactionRepository ?? throw new ArgumentNullException(nameof(reactionRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mentionService = mentionService ?? throw new ArgumentNullException(nameof(mentionService));
        _userAvatarService = userAvatarService ?? throw new ArgumentNullException(nameof(userAvatarService));
        _xssProtection = xssProtection ?? throw new ArgumentNullException(nameof(xssProtection));
    }

    #region Commands

    /// <summary>
    /// Creates a new comment.
    /// </summary>
    public async Task<CommentDto> CreateCommentAsync(CreateCommentCommand command, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(command.PromptId);

        // Verify prompt exists and fetch owner ID for email notifications
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken);
        if (prompt == null)
            throw new InvalidOperationException($"Prompt with ID {command.PromptId} not found");

        // FEATURE_027: Sanitize user input to prevent XSS attacks (Nov 15, 2025)
        var sanitizedCommentText = _xssProtection.Sanitize(command.CommentText);
        var sanitizedAuthorName = command.AuthorName != null ? _xssProtection.Sanitize(command.AuthorName) : null;

        // Create domain aggregate (authenticated users only)
        if (string.IsNullOrWhiteSpace(command.AuthorUserId))
            throw new InvalidOperationException("User must be authenticated to create comments");

        var comment = Comment.Create(
            promptId,
            sanitizedCommentText,
            command.AuthorUserId,
            sanitizedAuthorName,
            command.AuthorEmail,
            prompt.Ownership.OwnerUserId); // Pass prompt owner for email notifications

        // FEATURE_026: Detect and set user mentions
        var mentions = await _mentionService.DetectMentionsAsync(sanitizedCommentText, cancellationToken);
        if (mentions.Any())
        {
            comment.SetMentions(mentions);
        }

        // Persist
        await _commentRepository.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(comment, prompt.Ownership.OwnerUserId);
    }

    /// <summary>
    /// Edits an existing comment.
    /// </summary>
    public async Task<CommentDto> EditCommentAsync(EditCommentCommand command, CancellationToken cancellationToken = default)
    {
        var commentId = CommentId.Create(command.CommentId);
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken)
            ?? throw new InvalidOperationException($"Comment with ID {command.CommentId} not found");

        // FEATURE_027: Sanitize user input to prevent XSS attacks (Nov 15, 2025)
        var sanitizedCommentText = _xssProtection.Sanitize(command.CommentText);

        // Update through aggregate method (enforces ownership rules)
        comment.Edit(sanitizedCommentText, command.EditorUserId);

        // FEATURE_026: Re-detect mentions after edit
        var mentions = await _mentionService.DetectMentionsAsync(sanitizedCommentText, cancellationToken);
        comment.SetMentions(mentions);

        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId);
    }

    /// <summary>
    /// Deletes a comment (soft delete).
    /// </summary>
    public async Task DeleteCommentAsync(DeleteCommentCommand command, CancellationToken cancellationToken = default)
    {
        var commentId = CommentId.Create(command.CommentId);
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken)
            ?? throw new InvalidOperationException($"Comment with ID {command.CommentId} not found");

        // Soft delete through aggregate method (enforces ownership rules)
        comment.Delete(command.DeleterUserId);

        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Hides a comment (moderation action).
    /// </summary>
    public async Task<CommentDto> HideCommentAsync(HideCommentCommand command, CancellationToken cancellationToken = default)
    {
        var commentId = CommentId.Create(command.CommentId);
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken)
            ?? throw new InvalidOperationException($"Comment with ID {command.CommentId} not found");

        comment.Hide(command.Reason, command.ModeratorUserId);

        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId);
    }

    /// <summary>
    /// Unhides a comment (moderation action).
    /// </summary>
    public async Task<CommentDto> UnhideCommentAsync(UnhideCommentCommand command, CancellationToken cancellationToken = default)
    {
        var commentId = CommentId.Create(command.CommentId);
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken)
            ?? throw new InvalidOperationException($"Comment with ID {command.CommentId} not found");

        comment.Unhide(command.ModeratorUserId);

        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId);
    }

    #endregion

    #region Queries

    /// <summary>
    /// Gets all comments for a prompt.
    /// </summary>
    public async Task<CommentListResult> GetCommentsByPromptAsync(GetCommentsByPromptQuery query, CancellationToken cancellationToken = default)
    {
        var promptId = PromptId.Create(query.PromptId);

        // CS-41247: Fetch prompt owner ID for author badge
        var prompt = await _promptRepository.GetByIdAsync(promptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        var comments = await _commentRepository.GetByPromptIdAsync(
            promptId,
            query.IncludeHidden,
            query.IncludeDeleted,
            cancellationToken);

        // Apply sorting
        var sortedComments = query.SortBy.ToLowerInvariant() switch
        {
            "oldest" => comments.OrderBy(c => c.CreatedAt),
            "score" => comments.OrderByDescending(c => c.LikeCount + c.HelpfulCount).ThenByDescending(c => c.CreatedAt),
            "most-helpful" => comments.OrderByDescending(c => c.HelpfulCount).ThenByDescending(c => c.CreatedAt),
            "controversial" => comments.OrderByDescending(c =>
                c.LikeCount + c.HelpfulCount +
                c.InsightfulCount + c.FunnyCount + c.CelebrateCount)
                .ThenByDescending(c => c.CreatedAt),
            "user-first" => !string.IsNullOrEmpty(query.UserId)
                ? comments.OrderByDescending(c => c.AuthorUserId == query.UserId ? 1 : 0)
                    .ThenByDescending(c => c.LikeCount + c.HelpfulCount)
                    .ThenByDescending(c => c.CreatedAt)
                : comments.OrderByDescending(c => c.LikeCount + c.HelpfulCount).ThenByDescending(c => c.CreatedAt), // Fallback to score if no user context
            _ => comments.OrderByDescending(c => c.CreatedAt), // "newest" (default)
        };

        // Apply pagination
        var totalCount = sortedComments.Count();
        var paginatedComments = sortedComments
            .Skip(query.Skip)
            .Take(query.Take)
            .ToList();

        // FEATURE_026: Fetch avatar URLs for comment authors (batch operation)
        var authorUserIds = paginatedComments
            .Where(c => !string.IsNullOrEmpty(c.AuthorUserId))
            .Select(c => c.AuthorUserId!)
            .Distinct()
            .ToList();

        var avatarUrls = authorUserIds.Any()
            ? await _userAvatarService.GetAvatarUrlsAsync(authorUserIds, cancellationToken)
            : new Dictionary<string, string?>();

        // Get user reactions if session/user ID provided
        Dictionary<Guid, ReactionType?> userReactions = new();
        if (!string.IsNullOrEmpty(query.UserId))
        {
            foreach (var comment in paginatedComments)
            {
                var reaction = await _reactionRepository.GetUserReactionAsync(
                    comment.Id,
                    query.UserId,
                    cancellationToken);

                userReactions[comment.Id.Value] = reaction?.ReactionType;
            }
        }

        var items = paginatedComments.Select(c => MapToListDto(c, promptOwnerUserId, userReactions, avatarUrls)).ToList();

        return new CommentListResult
        {
            Items = items,
            TotalCount = totalCount,
            Skip = query.Skip,
            Take = query.Take
        };
    }

    /// <summary>
    /// Gets a single comment by ID.
    /// </summary>
    public async Task<CommentDto?> GetCommentByIdAsync(GetCommentByIdQuery query, CancellationToken cancellationToken = default)
    {
        var commentId = CommentId.Create(query.CommentId);
        var comment = await _commentRepository.GetByIdAsync(commentId, cancellationToken);

        if (comment == null)
            return null;

        // Check visibility
        if (comment.IsHidden && !query.IncludeHidden)
            return null;

        if (comment.IsDeleted && !query.IncludeDeleted)
            return null;

        // Get user's reaction if user ID provided
        ReactionType? userReaction = null;
        if (!string.IsNullOrEmpty(query.UserId))
        {
            var reaction = await _reactionRepository.GetUserReactionAsync(
                commentId,
                query.UserId,
                cancellationToken);
            userReaction = reaction?.ReactionType;
        }

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId, userReaction);
    }

    /// <summary>
    /// Add or change a reaction on a comment (authenticated users only).
    /// If user already has a reaction, it will be updated to the new type.
    /// </summary>
    public async Task<CommentDto> ReactToCommentAsync(
        Guid commentId,
        ReactionType reactionType,
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("User must be authenticated to react to comments");

        var commentIdVo = CommentId.Create(commentId);

        // Get comment
        var comment = await _commentRepository.GetByIdAsync(commentIdVo, cancellationToken);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with ID {commentId} not found");

        // Check for existing reaction
        var existingReaction = await _reactionRepository.GetUserReactionAsync(
            commentIdVo,
            userId,
            cancellationToken);

        if (existingReaction != null)
        {
            // User already has a reaction
            if (existingReaction.ReactionType == reactionType)
            {
                // Same reaction - remove it (toggle off)
                comment.RemoveReaction(reactionType);
                await _reactionRepository.RemoveAsync(existingReaction, cancellationToken);
            }
            else
            {
                // Different reaction - remove old, add new
                comment.RemoveReaction(existingReaction.ReactionType);
                comment.AddReaction(reactionType);

                await _reactionRepository.RemoveAsync(existingReaction, cancellationToken);

                if (string.IsNullOrWhiteSpace(userId))
                    throw new InvalidOperationException("User must be authenticated to react to comments");

                var newReaction = Reaction.Create(commentIdVo, reactionType, userId);
                await _reactionRepository.AddAsync(newReaction, cancellationToken);
            }
        }
        else
        {
            // No existing reaction - add new one
            if (string.IsNullOrWhiteSpace(userId))
                throw new InvalidOperationException("User must be authenticated to react to comments");

            comment.AddReaction(reactionType);

            var reaction = Reaction.Create(commentIdVo, reactionType, userId);
            await _reactionRepository.AddAsync(reaction, cancellationToken);
        }

        // Save changes
        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId);
    }

    /// <summary>
    /// Remove all reactions from a comment by the user (authenticated users only).
    /// </summary>
    public async Task<CommentDto> RemoveReactionAsync(
        Guid commentId,
        string userId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("User must be authenticated to remove reactions");

        var commentIdVo = CommentId.Create(commentId);

        // Get comment
        var comment = await _commentRepository.GetByIdAsync(commentIdVo, cancellationToken);
        if (comment == null)
            throw new KeyNotFoundException($"Comment with ID {commentId} not found");

        // Check for existing reaction
        var existingReaction = await _reactionRepository.GetUserReactionAsync(
            commentIdVo,
            userId,
            cancellationToken);

        if (existingReaction != null)
        {
            comment.RemoveReaction(existingReaction.ReactionType);
            await _reactionRepository.RemoveAsync(existingReaction, cancellationToken);

            _commentRepository.Update(comment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        // CS-41247: Fetch prompt owner for author badge
        var prompt = await _promptRepository.GetByIdAsync(comment.PromptId, cancellationToken);
        var promptOwnerUserId = prompt?.Ownership.OwnerUserId;

        return MapToDto(comment, promptOwnerUserId);
    }

    #endregion

    #region Mapping

    private CommentDto MapToDto(Comment comment, string? promptOwnerUserId = null, ReactionType? userReaction = null)
    {
        return new CommentDto
        {
            Id = comment.Id,
            PromptId = comment.PromptId,
            CommentText = comment.CommentText,
            AuthorUserId = comment.AuthorUserId,
            AuthorName = comment.AuthorName,
            AuthorEmail = comment.AuthorEmail,
            // CS-41235: Map to ReactionCounts object
            Reactions = new ReactionCounts
            {
                Like = comment.LikeCount,
                Helpful = comment.HelpfulCount,
                Insightful = comment.InsightfulCount,
                Funny = comment.FunnyCount,
                Celebrate = comment.CelebrateCount
            },
            UserReaction = userReaction.HasValue ? (int)userReaction.Value : null,
            IsHidden = comment.IsHidden,
            ModerationReason = comment.ModerationReason,
            ModeratedByUserId = comment.ModeratedByUserId,
            ModeratedAt = comment.ModeratedAt,
            IsDeleted = comment.IsDeleted,
            DeletedAt = comment.DeletedAt,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt,
            // FEATURE_026: Extract validated usernames from mentions
            Mentions = comment.Mentions?.Select(m => m.Username).ToList(),
            // CS-41247: Author badge
            IsAuthor = !string.IsNullOrEmpty(comment.AuthorUserId) 
                       && !string.IsNullOrEmpty(promptOwnerUserId)
                       && comment.AuthorUserId == promptOwnerUserId,
        };
    }

    private CommentListDto MapToListDto(
        Comment comment,
        string? promptOwnerUserId = null,
        Dictionary<Guid, ReactionType?>? userReactions = null,
        Dictionary<string, string?>? avatarUrls = null)
    {
        // Get user's reaction for this comment if available
        ReactionType? userReaction = null;
        if (userReactions != null && userReactions.TryGetValue(comment.Id.Value, out var reaction))
        {
            userReaction = reaction;
        }

        // FEATURE_026: Get author's avatar URL if available
        string? authorAvatarUrl = null;
        if (avatarUrls != null && !string.IsNullOrEmpty(comment.AuthorUserId))
        {
            avatarUrls.TryGetValue(comment.AuthorUserId, out authorAvatarUrl);
        }

        return new CommentListDto
        {
            Id = comment.Id,
            PromptId = comment.PromptId,
            CommentText = comment.CommentText,
            AuthorName = comment.AuthorName,
            AuthorAvatarUrl = authorAvatarUrl, // FEATURE_026: Include avatar URL
            IsAuthorAuthenticated = !string.IsNullOrEmpty(comment.AuthorUserId),
            // CS-41235: Map to ReactionCounts object
            Reactions = new ReactionCounts
            {
                Like = comment.LikeCount,
                Helpful = comment.HelpfulCount,
                Insightful = comment.InsightfulCount,
                Funny = comment.FunnyCount,
                Celebrate = comment.CelebrateCount
            },
            UserReaction = userReaction.HasValue ? (int)userReaction.Value : null,
            IsHidden = comment.IsHidden,
            IsDeleted = comment.IsDeleted,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt,
            // FEATURE_026: Extract validated usernames from mentions
            Mentions = comment.Mentions?.Select(m => m.Username).ToList(),
            // CS-41247: Author badge
            IsAuthor = !string.IsNullOrEmpty(comment.AuthorUserId) 
                       && !string.IsNullOrEmpty(promptOwnerUserId)
                       && comment.AuthorUserId == promptOwnerUserId,
        };
    }

    #endregion
}
