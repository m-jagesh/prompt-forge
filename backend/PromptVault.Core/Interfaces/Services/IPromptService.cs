using PromptVault.Contracts.Comments.Requests;
using PromptVault.Contracts.Comments.Responses;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Contracts.Ownership.Events;
using PromptVault.Contracts.Ownership.Requests;
using PromptVault.Contracts.Ownership.Responses;
using PromptVault.Contracts.Prompts.Requests;
using PromptVault.Contracts.Prompts.Responses;

namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service interface for prompt operations
/// </summary>
public interface IPromptService
{
    /// <summary>
    /// Get a paginated list of prompts with optional sorting
    /// </summary>
    /// <param name="cursor">Cursor for pagination (ID of last item from previous page)</param>
    /// <param name="pageSize">Number of items per page (default 10, max 50)</param>
    /// <param name="sort">Sort order: recent, popular, topRated</param>
    /// <param name="type">Filter by prompt type</param>
    /// <param name="currentUserId">Current user ID for authorization checks (null if anonymous)</param>
    /// <param name="userIsAdmin">Whether current user is an admin</param>
    /// <returns>List of prompts and pagination metadata</returns>
    Task<(List<PromptListItemResponse> Prompts, PaginationMetaResponse Meta)> GetPromptsAsync(
        Guid? cursor = null,
        int pageSize = 10,
        string sort = "recent",
        string? type = null,
        string? currentUserId = null,
        bool userIsAdmin = false
    );

    /// <summary>
    /// Get a single prompt by ID with view count increment
    /// </summary>
    /// <param name="id">Prompt ID</param>
    /// <param name="currentUserId">Current user ID for authorization checks (null if anonymous)</param>
    /// <param name="userIsAdmin">Whether current user is an admin</param>
    /// <returns>Prompt detail or null if not found or not authorized</returns>
    Task<PromptDetailResponse?> GetByIdAsync(Guid id, string? currentUserId = null, bool userIsAdmin = false);

    /// <summary>
    /// Create a new prompt
    /// </summary>
    /// <param name="request">Prompt creation data</param>
    /// <param name="sessionId">Session ID of the creator</param>
    /// <returns>Created prompt detail</returns>
    Task<PromptDetailResponse> CreatePromptAsync(CreatePromptRequest request, Guid sessionId);

    /// <summary>
    /// Update an existing prompt
    /// </summary>
    /// <param name="id">Prompt ID</param>
    /// <param name="request">Updated prompt data</param>
    /// <param name="sessionId">Session ID of the requester</param>
    /// <returns>Updated prompt detail or null if not found/unauthorized</returns>
    Task<PromptDetailResponse?> UpdatePromptAsync(
        Guid id,
        UpdatePromptRequest request,
        Guid sessionId
    );

    /// <summary>
    /// Delete a prompt
    /// </summary>
    /// <param name="id">Prompt ID</param>
    /// <param name="sessionId">Session ID of the requester</param>
    /// <returns>Success status, error message, and cascade deletion counts</returns>
    Task<(
        bool Success,
        string? ErrorMessage,
        int CommentsDeleted,
        int RatingsDeleted,
        int VotesDeleted,
        int BookmarksDeleted
    )> DeletePromptAsync(Guid id, Guid sessionId);

    /// <summary>
    /// Submit a vote (upvote/downvote) for a prompt with toggle logic
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="sessionId">Session ID of the voter</param>
    /// <param name="voteType">Vote type: "upvote" or "downvote"</param>
    /// <returns>Result indicating action taken (created, removed, changed)</returns>
    Task<(string Action, int Upvotes, int Downvotes)> SubmitVoteAsync(
        Guid promptId,
        Guid sessionId,
        string voteType
    );

    /// <summary>
    /// Submit or update a rating (1-5 stars) for a prompt
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="sessionId">Session ID of the rater</param>
    /// <param name="ratingValue">Star rating (1-5)</param>
    /// <returns>Result with updated average rating</returns>
    Task<(string Action, decimal? AverageRating, int RatingCount)> SubmitRatingAsync(
        Guid promptId,
        Guid sessionId,
        int ratingValue
    );

    /// <summary>
    /// Create a comment on a prompt with optional parent for threading
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="request">Comment creation data</param>
    /// <returns>Created comment</returns>
    Task<CommentResponse> CreateCommentAsync(Guid promptId, CreateCommentRequest request);

    /// <summary>
    /// Get all comments for a prompt in threaded structure
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="sessionId">Optional session ID to include user's vote status</param>
    /// <param name="sortBy">Sort order: 'popular' (default) or 'newest'</param>
    /// <param name="currentUserId">Current user ID for authorization checks (null if anonymous)</param>
    /// <param name="userIsAdmin">Whether current user is an admin</param>
    /// <returns>List of top-level comments with nested replies, or empty list if prompt is hidden and user not authorized</returns>
    Task<List<CommentResponse>> GetCommentsAsync(
        Guid promptId,
        Guid? sessionId = null,
        string sortBy = "popular",
        string? currentUserId = null,
        bool userIsAdmin = false
    );

    /// <summary>
    /// Soft delete a comment (preserves thread structure and replies)
    /// </summary>
    /// <param name="commentId">Comment ID to delete</param>
    /// <returns>Task</returns>
    Task DeleteCommentAsync(Guid commentId);

    /// <summary>
    /// Search prompts with optional text query and filters
    /// </summary>
    /// <param name="searchTerm">Full-text search term</param>
    /// <param name="type">Filter by prompt type</param>
    /// <param name="targetModels">Filter by target AI models</param>
    /// <param name="languages">Filter by programming/natural languages</param>
    /// <param name="useCaseTags">Filter by use case tags</param>
    /// <param name="cursor">Cursor for pagination</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="currentUserId">Current user ID for authorization checks (null if anonymous)</param>
    /// <param name="userIsAdmin">Whether current user is an admin</param>
    /// <returns>List of matching prompts and pagination metadata</returns>
    Task<(List<PromptListItemResponse> Prompts, PaginationMetaResponse Meta)> SearchPromptsAsync(
        string? searchTerm,
        string? type = null,
        string[]? targetModels = null,
        string[]? languages = null,
        string[]? useCaseTags = null,
        Guid? cursor = null,
        int pageSize = 10,
        string? currentUserId = null,
        bool userIsAdmin = false
    );

    /// <summary>
    /// Get distinct filter options (models, languages, tags)
    /// </summary>
    /// <returns>Filter options with distinct values</returns>
    Task<object> GetFilterOptionsAsync();

    /// <summary>
    /// Get version history for a prompt
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <returns>List of versions ordered by version number descending</returns>
    Task<List<PromptVault.Infrastructure.Persistence.PromptVersion>> GetVersionHistoryAsync(Guid promptId);

    /// <summary>
    /// Restore a previous version of a prompt (non-destructive - creates new version)
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="versionNumber">Version number to restore from</param>
    /// <param name="sessionId">Session ID of the requester (authorization check)</param>
    /// <returns>Restore response with new version number</returns>
    Task<PromptVault.Contracts.Versioning.Responses.RestoreVersionResponse> RestoreVersionAsync(
        Guid promptId,
        int versionNumber,
        Guid sessionId
    );

    /// <summary>
    /// Increment the copy count for a prompt atomically
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <returns>True if successful, false if prompt not found</returns>
    Task<bool> IncrementCopyCountAsync(Guid promptId);

    /// <summary>
    /// Track a unique view for a prompt by session
    /// Only increments view count if this session hasn't viewed this prompt before
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="sessionId">Session ID of the viewer</param>
    /// <returns>True if new view tracked, false if already viewed or prompt not found</returns>
    Task<bool> TrackViewAsync(Guid promptId, Guid sessionId);

    /// <summary>
    /// Claim ownership of all anonymous prompts created by the current session
    /// Transfers ownership from session-based (AuthorSessionId) to user-based (OwnerUserId)
    /// </summary>
    /// <param name="sessionId">Session ID to match against AuthorSessionId</param>
    /// <param name="userId">Authenticated user ID to set as OwnerUserId</param>
    /// <param name="userName">User's display name to set as OwnerName</param>
    /// <returns>Response with counts of claimed/failed prompts</returns>
    Task<ClaimOwnershipResponse> ClaimOwnershipFromSessionAsync(
        Guid sessionId,
        string userId,
        string userName
    );

    /// <summary>
    /// Get paginated version history for a prompt
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="cursor">Pagination cursor (base64-encoded timestamp)</param>
    /// <param name="limit">Number of versions to return (default 20, max 100)</param>
    /// <returns>Paginated version history response</returns>
    Task<PromptVault.Contracts.Versioning.Responses.VersionHistoryResponse> GetVersionsAsync(
        Guid promptId,
        string? cursor = null,
        int limit = 20
    );

    /// <summary>
    /// Get a specific version by number
    /// </summary>
    /// <param name="promptId">Prompt ID</param>
    /// <param name="versionNumber">Version number to retrieve</param>
    /// <returns>Version response or null if not found</returns>
    Task<PromptVault.Contracts.Versioning.Responses.PromptVersionDetailResponse?> GetVersionByNumberAsync(
        Guid promptId,
        int versionNumber
    );
}
