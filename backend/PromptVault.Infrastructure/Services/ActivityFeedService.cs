using Microsoft.EntityFrameworkCore;
using PromptVault.Application.Interfaces;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing activity feed entries.
/// FEATURE_026: Activity feed for followed users.
/// </summary>
public class ActivityFeedService : IActivityFeedService
{
    private readonly PromptVaultDbContext _context;

    public ActivityFeedService(PromptVaultDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Records a new activity event.
    /// </summary>
    public async Task RecordActivityAsync(
        string userId,
        ActivityType activityType,
        string? targetType = null,
        string? targetId = null,
        string? content = null,
        CancellationToken cancellationToken = default)
    {
        var activity = ActivityFeed.Create(
            userId,
            activityType,
            targetType,
            targetId,
            content);

        _context.ActivityFeed.Add(activity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the activity feed for a user (from users they follow).
    /// </summary>
    public async Task<ActivityFeedResult> GetUserFeedAsync(
        string userId,
        int page = 1,
        int pageSize = 20,
        ActivityType? filterByType = null,
        CancellationToken cancellationToken = default)
    {
        // Get list of users that this user follows
        var followingUserIds = await _context.UserFollows
            .Where(uf => uf.FollowerId == userId)
            .Select(uf => uf.FollowingId)
            .ToListAsync(cancellationToken);

        if (followingUserIds.Count == 0)
        {
            return new ActivityFeedResult
            {
                Items = new List<ActivityFeedItem>(),
                TotalCount = 0,
                Page = page,
                PageSize = pageSize,
                HasMore = false
            };
        }

        // Query activities from followed users
        var query = _context.ActivityFeed
            .Where(af => followingUserIds.Contains(af.UserId));

        // Apply activity type filter if specified
        if (filterByType.HasValue)
        {
            query = query.Where(af => af.ActivityType == filterByType.Value);
        }

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Get paginated results with user information
        var activities = await query
            .OrderByDescending(af => af.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(af => new
            {
                af.Id,
                af.UserId,
                af.ActivityType,
                af.TargetType,
                af.TargetId,
                af.Content,
                af.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Fetch user details
        var userIds = activities.Select(a => a.UserId).Distinct().ToList();
        var users = await _context.Auth0Users
            .Where(u => userIds.Contains(u.Id))
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.DisplayName
            })
            .ToDictionaryAsync(u => u.Id, cancellationToken);

        // Map to result items
        var items = activities.Select(a => new ActivityFeedItem
        {
            Id = a.Id.ToString(),
            UserId = a.UserId,
            Username = users.ContainsKey(a.UserId) ? users[a.UserId].UserName ?? string.Empty : string.Empty,
            DisplayName = users.ContainsKey(a.UserId) ? users[a.UserId].DisplayName : null,
            ActivityType = a.ActivityType,
            TargetType = a.TargetType,
            TargetId = a.TargetId,
            Content = a.Content,
            CreatedAt = a.CreatedAt
        }).ToList();

        return new ActivityFeedResult
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            HasMore = totalCount > page * pageSize
        };
    }

    /// <summary>
    /// Gets a specific user's activity history.
    /// </summary>
    public async Task<ActivityFeedResult> GetUserActivityHistoryAsync(
        string userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        // Query user's own activities
        var query = _context.ActivityFeed
            .Where(af => af.UserId == userId);

        // Get total count
        var totalCount = await query.CountAsync(cancellationToken);

        // Get paginated results
        var activities = await query
            .OrderByDescending(af => af.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(af => new
            {
                af.Id,
                af.UserId,
                af.ActivityType,
                af.TargetType,
                af.TargetId,
                af.Content,
                af.CreatedAt
            })
            .ToListAsync(cancellationToken);

        // Fetch user details
        var userInfo = await _context.Auth0Users
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.DisplayName
            })
            .FirstOrDefaultAsync(cancellationToken);

        // Map to result items
        var items = activities.Select(a => new ActivityFeedItem
        {
            Id = a.Id.ToString(),
            UserId = a.UserId,
            Username = userInfo?.UserName ?? string.Empty,
            DisplayName = userInfo?.DisplayName,
            ActivityType = a.ActivityType,
            TargetType = a.TargetType,
            TargetId = a.TargetId,
            Content = a.Content,
            CreatedAt = a.CreatedAt
        }).ToList();

        return new ActivityFeedResult
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            HasMore = totalCount > page * pageSize
        };
    }

    /// <summary>
    /// Mark feed as read for a user (updates LastFeedReadAt timestamp).
    /// FEATURE_026: Activity feed mark-as-read functionality.
    /// </summary>
    public async Task MarkFeedAsReadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.LastFeedReadAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Get unread activity count for a user.
    /// FEATURE_026: Activity feed unread count badge.
    /// </summary>
    public async Task<int> GetUnreadCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        // Get user's last read timestamp
        var user = await _context.Auth0Users
            .Where(u => u.Id == userId)
            .Select(u => new { u.LastFeedReadAt })
            .FirstOrDefaultAsync(cancellationToken);

        if (user == null)
            return 0;

        // Get list of users that this user follows
        var followingUserIds = await _context.UserFollows
            .Where(uf => uf.FollowerId == userId)
            .Select(uf => uf.FollowingId)
            .ToListAsync(cancellationToken);

        if (followingUserIds.Count == 0)
            return 0;

        // Count activities from followed users since last read
        var query = _context.ActivityFeed
            .Where(af => followingUserIds.Contains(af.UserId));

        if (user.LastFeedReadAt.HasValue)
        {
            query = query.Where(af => af.CreatedAt > user.LastFeedReadAt.Value);
        }

        return await query.CountAsync(cancellationToken);
    }
}
