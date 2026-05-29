namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for account deletion and restoration
/// FEATURE_026: Account deletion workflow with 30-day grace period
/// AUTH_MIGRATION: Updated to work with Auth0 users (no password verification)
/// </summary>
public interface IAccountDeletionService
{
    /// <summary>
    /// Mark user account for deletion (soft delete)
    /// AUTH_MIGRATION: Password parameter kept for backward compatibility but ignored for Auth0 users
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="reason">Optional deletion reason</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if successful</returns>
    Task<bool> DeleteAccountAsync(
        string userId,
        string? reason = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Restore a deleted account (within 30-day grace period)
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if successful, false if outside grace period</returns>
    Task<bool> RestoreAccountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Permanently delete account data (called by background service after 30 days)
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task PermanentlyDeleteAccountAsync(
        string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get days remaining before permanent deletion
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Days remaining, or null if not deleted</returns>
    Task<int?> GetDaysUntilPermanentDeletionAsync(
        string userId,
        CancellationToken cancellationToken = default);
}
