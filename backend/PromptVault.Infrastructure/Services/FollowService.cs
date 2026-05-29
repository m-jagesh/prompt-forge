using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing user follow relationships.
/// FEATURE_026: Public user profiles - Follow system with transactional count updates.
/// AUTH_MIGRATION: Updated to use Auth0 Users table instead of AspNetUsers.
/// NOTE: SQL increments are atomic at the row level. The entire follow operation
/// (UserFollow record + count updates) is wrapped in a transaction for consistency.
/// </summary>
public class FollowService : IFollowService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<FollowService> _logger;

    public FollowService(
        PromptVaultDbContext context,
        ILogger<FollowService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task FollowUserAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default)
    {
        // Validate not self-follow
        if (followerId == followingId)
        {
            throw new InvalidOperationException("Users cannot follow themselves");
        }

        _logger.LogDebug("User {FollowerId} attempting to follow {FollowingId}", followerId, followingId);

        // Check if already following
        var existingFollow = await _context.UserFollows
            .Where(f => f.FollowerId == followerId && f.FollowingId == followingId)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingFollow != null)
        {
            throw new InvalidOperationException("Already following this user");
        }

        // Check if target user exists in Auth0Users and allows followers
        var targetUser = await _context.Auth0Users
            .Where(u => u.Id == followingId)
            .FirstOrDefaultAsync(cancellationToken);

        if (targetUser == null)
        {
            throw new InvalidOperationException("User to follow does not exist");
        }

        // Check user settings to see if they allow followers
        var settings = await _context.UserSettings
            .AsNoTracking()
            .Where(s => s.UserId == followingId)
            .FirstOrDefaultAsync(cancellationToken);

        if (settings != null && !settings.AllowFollowers)
        {
            throw new InvalidOperationException("This user does not allow followers");
        }

        // Use transaction to ensure atomicity
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Create follow relationship
            var follow = UserFollow.Create(followerId, followingId);
            _context.UserFollows.Add(follow);

            // Update follower count for the target user (being followed)
            // AUTH_MIGRATION: Changed from AspNetUsers to Users table
            // SQL increment is atomic at the row level within this transaction
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Users SET FollowerCount = FollowerCount + 1 WHERE Id = {followingId}",
                cancellationToken);

            // Update following count for the current user (doing the following)
            // AUTH_MIGRATION: Changed from AspNetUsers to Users table
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Users SET FollowingCount = FollowingCount + 1 WHERE Id = {followerId}",
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("User {FollowerId} now follows {FollowingId}", followerId, followingId);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to create follow relationship between {FollowerId} and {FollowingId}",
                followerId, followingId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task UnfollowUserAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("User {FollowerId} attempting to unfollow {FollowingId}", followerId, followingId);

        // Find existing follow relationship
        var follow = await _context.UserFollows
            .Where(f => f.FollowerId == followerId && f.FollowingId == followingId)
            .FirstOrDefaultAsync(cancellationToken);

        if (follow == null)
        {
            throw new InvalidOperationException("Not currently following this user");
        }

        // Use transaction to ensure atomicity
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Remove follow relationship
            _context.UserFollows.Remove(follow);

            // Decrement follower count for the target user
            // AUTH_MIGRATION: Changed from AspNetUsers to Users table
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Users SET FollowerCount = GREATEST(FollowerCount - 1, 0) WHERE Id = {followingId}",
                cancellationToken);

            // Decrement following count for the current user
            // AUTH_MIGRATION: Changed from AspNetUsers to Users table
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Users SET FollowingCount = GREATEST(FollowingCount - 1, 0) WHERE Id = {followerId}",
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("User {FollowerId} unfollowed {FollowingId}", followerId, followingId);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Failed to remove follow relationship between {FollowerId} and {FollowingId}",
                followerId, followingId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> IsFollowingAsync(
        string followerId,
        string followingId,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserFollows
            .AsNoTracking()
            .AnyAsync(f => f.FollowerId == followerId && f.FollowingId == followingId, cancellationToken);
    }
}
