using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for account deletion and restoration
/// FEATURE_026: Account deletion workflow with 30-day grace period
/// AUTH_MIGRATION: Updated to use Auth0 users (IUserService) instead of ASP.NET Identity
/// </summary>
public class AccountDeletionService : IAccountDeletionService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<AccountDeletionService> _logger;
    private const int GracePeriodDays = 30;

    public AccountDeletionService(
        PromptVaultDbContext context,
        ILogger<AccountDeletionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Mark user account for deletion (soft delete)
    /// AUTH_MIGRATION: No password verification required for Auth0 users
    /// SECURITY NOTE: This method trusts JWT authentication only. Secondary confirmation
    /// (email, SMS, or password re-entry) should be implemented at the API/UI layer if required.
    /// Account enters 30-day grace period before permanent deletion.
    /// </summary>
    public async Task<bool> DeleteAccountAsync(
        string userId,
        string? reason = null,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("User {UserId} not found for deletion", userId);
            return false;
        }

        if (user.IsDeleted)
        {
            _logger.LogWarning("User {UserId} is already marked for deletion", userId);
            return false;
        }

        // Mark as deleted
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.DeletionReason = reason;
        user.IsActive = false;

        _context.Auth0Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} marked for deletion. Grace period: {Days} days",
            userId, GracePeriodDays);

        return true;
    }

    /// <summary>
    /// Restore a deleted account (within 30-day grace period)
    /// </summary>
    public async Task<bool> RestoreAccountAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null || !user.IsDeleted || !user.DeletedAt.HasValue)
        {
            _logger.LogWarning("User {UserId} not found or not deleted", userId);
            return false;
        }

        // Check if within grace period
        var daysSinceDeletion = (DateTime.UtcNow - user.DeletedAt.Value).TotalDays;
        if (daysSinceDeletion > GracePeriodDays)
        {
            _logger.LogWarning("User {UserId} restoration failed: outside grace period ({Days} days)",
                userId, daysSinceDeletion);
            return false;
        }

        // Restore account
        user.IsDeleted = false;
        user.DeletedAt = null;
        user.DeletionReason = null;
        user.IsActive = true;

        _context.Auth0Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} account restored successfully", userId);

        return true;
    }

    /// <summary>
    /// Permanently delete account data (called by background service after 30 days)
    /// </summary>
    public async Task PermanentlyDeleteAccountAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("User {UserId} not found for permanent deletion", userId);
            return;
        }

        // Anonymize user data
        user.Email = $"deleted-{user.Id[..8]}@deleted.local";
        user.DisplayName = "[Deleted User]";
        user.Auth0SubjectId = $"deleted|{user.Id}";
        user.IsActive = false;

        _context.Auth0Users.Update(user);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User {UserId} account anonymized (email, display name removed)", userId);
    }

    /// <summary>
    /// Get days remaining before permanent deletion
    /// </summary>
    public async Task<int?> GetDaysUntilPermanentDeletionAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var deletedAt = await _context.Auth0Users
            .Where(u => u.Id == userId && u.IsDeleted && u.DeletedAt != null)
            .Select(u => u.DeletedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (!deletedAt.HasValue)
            return null;

        var daysSinceDeletion = (DateTime.UtcNow - deletedAt.Value).TotalDays;
        var daysRemaining = GracePeriodDays - (int)Math.Ceiling(daysSinceDeletion);

        return Math.Max(0, daysRemaining);
    }
}
