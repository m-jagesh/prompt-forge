using PromptVault.Contracts.Moderation.Requests;
using PromptVault.Contracts.Moderation.Responses;

namespace PromptVault.Core.Interfaces.Services;

/// <summary>
/// Service interface for content moderation operations
/// </summary>
public interface IModerationService
{
    /// <summary>
    /// Flag a prompt for moderation review
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="userId">User submitting the flag</param>
    /// <param name="request">Flag submission details</param>
    /// <returns>Created flag response</returns>
    /// <exception cref="InvalidOperationException">Thrown when prompt not found, user flags own content, or duplicate flag exists</exception>
    /// <exception cref="InvalidOperationException">Thrown when rate limit exceeded</exception>
    Task<FlagResponse> FlagPromptAsync(Guid promptId, string userId, FlagSubmissionRequest request);

    /// <summary>
    /// Flag a comment for moderation review
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="userId">User submitting the flag</param>
    /// <param name="request">Flag submission details</param>
    /// <returns>Created flag response</returns>
    /// <exception cref="InvalidOperationException">Thrown when comment not found, user flags own content, or duplicate flag exists</exception>
    /// <exception cref="InvalidOperationException">Thrown when rate limit exceeded</exception>
    Task<FlagResponse> FlagCommentAsync(Guid commentId, string userId, FlagSubmissionRequest request);

    /// <summary>
    /// Get a specific moderation flag by ID
    /// </summary>
    /// <param name="flagId">Flag identifier</param>
    /// <param name="userId">User requesting the flag (for authorization)</param>
    /// <param name="isAdmin">Whether the user is an admin/moderator</param>
    /// <returns>Flag response if found and authorized, null otherwise</returns>
    Task<FlagResponse?> GetFlagByIdAsync(string flagId, string userId, bool isAdmin);

    /// <summary>
    /// Get paginated moderation queue with filters
    /// </summary>
    /// <param name="status">Filter by status (required): pending, resolved, dismissed, content_deleted</param>
    /// <param name="reason">Optional filter by reason: Spam, OffensiveLanguage, etc.</param>
    /// <param name="contentType">Optional filter by content type: "prompt" or "comment"</param>
    /// <param name="cursor">Pagination cursor (Base64 encoded CreatedAt|Id)</param>
    /// <param name="limit">Number of items to return (max 100)</param>
    /// <returns>Queue items with next cursor and hasMore flag</returns>
    Task<(List<ModerationQueueItemResponse> Items, string? NextCursor, bool HasMore)> GetQueueAsync(
        string status, 
        string? reason = null, 
        string? contentType = null, 
        string? cursor = null, 
        int limit = 20);

    /// <summary>
    /// Review a moderation flag (admin/moderator action)
    /// </summary>
    /// <param name="flagId">Flag identifier</param>
    /// <param name="reviewerId">Admin/moderator user ID</param>
    /// <param name="newStatus">New status: resolved, dismissed, or content_deleted</param>
    /// <param name="request">Review details including resolution notes</param>
    /// <returns>Updated flag response</returns>
    /// <exception cref="InvalidOperationException">Thrown when flag not found or optimistic concurrency conflict</exception>
    Task<FlagResponse> ReviewFlagAsync(string flagId, string reviewerId, string newStatus, ReviewFlagRequest request);

    /// <summary>
    /// Hide a prompt due to moderation
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="moderatorId">Moderator user ID</param>
    /// <param name="request">Hide details including reason</param>
    /// <returns>True if hidden successfully</returns>
    /// <exception cref="InvalidOperationException">Thrown when prompt not found or already hidden</exception>
    Task<bool> HidePromptAsync(Guid promptId, string moderatorId, HideContentRequest request);

    /// <summary>
    /// Unhide a previously hidden prompt
    /// </summary>
    /// <param name="promptId">Prompt identifier</param>
    /// <param name="moderatorId">Moderator user ID</param>
    /// <param name="request">Unhide details including notes</param>
    /// <returns>True if unhidden successfully</returns>
    /// <exception cref="InvalidOperationException">Thrown when prompt not found or not hidden</exception>
    Task<bool> UnhidePromptAsync(Guid promptId, string moderatorId, UnhideContentRequest request);

    /// <summary>
    /// Hide a comment due to moderation
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="moderatorId">Moderator user ID</param>
    /// <param name="request">Hide details including reason</param>
    /// <returns>True if hidden successfully</returns>
    /// <exception cref="InvalidOperationException">Thrown when comment not found or already hidden</exception>
    Task<bool> HideCommentAsync(Guid commentId, string moderatorId, HideContentRequest request);

    /// <summary>
    /// Unhide a previously hidden comment
    /// </summary>
    /// <param name="commentId">Comment identifier</param>
    /// <param name="moderatorId">Moderator user ID</param>
    /// <param name="request">Unhide details including notes</param>
    /// <returns>True if unhidden successfully</returns>
    /// <exception cref="InvalidOperationException">Thrown when comment not found or not hidden</exception>
    Task<bool> UnhideCommentAsync(Guid commentId, string moderatorId, UnhideContentRequest request);

    /// <summary>
    /// Get moderation analytics for a date range
    /// </summary>
    /// <param name="startDate">Start date (UTC) for analytics period</param>
    /// <param name="endDate">End date (UTC) for analytics period</param>
    /// <returns>Analytics data including flag counts, trends, and moderator activity</returns>
    Task<ModerationAnalyticsResponse> GetAnalyticsAsync(DateTime startDate, DateTime endDate);
}
