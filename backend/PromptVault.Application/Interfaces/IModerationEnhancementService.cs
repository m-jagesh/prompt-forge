using PromptVault.Application.DTOs;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Enhanced moderation service for admin dashboard v2.
/// Provides unified feed and bulk moderation operations.
/// </summary>
public interface IModerationEnhancementService
{
    /// <summary>
    /// Get unified moderation feed combining flags, hidden content, and recent actions.
    /// </summary>
    /// <param name="query">Filter and pagination parameters</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Unified feed with items, pagination, and summary</returns>
    Task<UnifiedModerationFeedDto> GetUnifiedFeedAsync(
        UnifiedModerationFeedQuery query,
        CancellationToken ct = default);

    /// <summary>
    /// Perform bulk moderation action on multiple flags.
    /// Uses transaction to ensure atomicity - either all succeed or all roll back.
    /// </summary>
    /// <param name="command">Bulk operation command with flag IDs and action</param>
    /// <param name="moderatorId">ID of moderator performing the action</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result with success/failure counts and details</returns>
    Task<BulkModerationResultDto> BulkModerateAsync(
        BulkModerationCommand command,
        string moderatorId,
        CancellationToken ct = default);
}
