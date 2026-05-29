using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Users.Requests;
using PromptVault.Contracts.Users.Responses;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing public user profiles.
/// FEATURE_026: Public user profiles.
/// </summary>
public class UserProfileService : IUserProfileService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<UserProfileService> _logger;

    public UserProfileService(
        PromptVaultDbContext context,
        ILogger<UserProfileService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PublicProfileResponse?> GetPublicProfileAsync(
        string username,
        string? viewerUserId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GetPublicProfileAsync called with username: '{Username}'", username);
        
        // Find user by username (case-insensitive)
        // Try exact match first, then try as email prefix (before @)
        var user = await _context.Auth0Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => 
                u.UserName!.ToLower() == username.ToLower() || 
                u.UserName!.ToLower().StartsWith(username.ToLower() + "@"), 
                cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User not found for username: '{Username}'", username);
            return null;
        }

        // Check if profile is private and viewer is not the owner
        if (!user.IsPublic && user.Id != viewerUserId)
        {
            _logger.LogInformation("Private profile access denied for user: {Username}", username);
            return null;
        }

        // Get user statistics
        var stats = await GetUserStatsAsync(user.Id, cancellationToken);

        // Get recent badges (up to 10)
        var badges = await GetUserBadgesAsync(user.Id, cancellationToken);

        // Get recent prompts (up to 5)
        var recentPrompts = await GetRecentPromptsAsync(user.Id, cancellationToken);

        // Get recent comments (up to 5)
        var recentComments = await GetRecentCommentsAsync(user.Id, cancellationToken);

        // Check if viewer is following this user
        bool? isFollowing = null;
        if (viewerUserId != null && viewerUserId != user.Id)
        {
            isFollowing = await _context.Set<Domain.Aggregates.UserFollow>()
                .AsNoTracking()
                .AnyAsync(f => f.FollowerId == viewerUserId && f.FollowingId == user.Id, cancellationToken);
        }

        // Viewer can follow if: authenticated, not themselves, and user allows followers
        var canFollow = viewerUserId != null && viewerUserId != user.Id;

        return new PublicProfileResponse
        {
            Username = user.UserName!,
            DisplayName = user.DisplayName,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            ReputationScore = user.ReputationScore,
            IsPublic = user.IsPublic,
            JoinedAt = user.CreatedAt,
            LastActiveAt = user.LastActiveAt,
            Stats = stats,
            Badges = badges,
            RecentPrompts = recentPrompts,
            RecentComments = recentComments,
            IsFollowing = isFollowing,
            CanFollow = canFollow
        };
    }

    public async Task<UserListResponse> GetFollowersAsync(
        string userId,
        string? viewerUserId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        pageSize = Math.Min(pageSize, 100); // Cap at 100
        var skip = (page - 1) * pageSize;

        var followersQuery = _context.Set<Domain.Aggregates.UserFollow>()
            .AsNoTracking()
            .Where(f => f.FollowingId == userId)
            .OrderByDescending(f => f.CreatedAt);

        var totalCount = await followersQuery.CountAsync(cancellationToken);

        var followerIds = await followersQuery
            .Skip(skip)
            .Take(pageSize)
            .Select(f => f.FollowerId)
            .ToListAsync(cancellationToken);

        var users = await GetUserSummariesAsync(followerIds, viewerUserId, cancellationToken);

        return new UserListResponse
        {
            Users = users,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            HasMore = skip + pageSize < totalCount
        };
    }

    public async Task<UserListResponse> GetFollowingAsync(
        string userId,
        string? viewerUserId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        pageSize = Math.Min(pageSize, 100); // Cap at 100
        var skip = (page - 1) * pageSize;

        var followingQuery = _context.Set<Domain.Aggregates.UserFollow>()
            .AsNoTracking()
            .Where(f => f.FollowerId == userId)
            .OrderByDescending(f => f.CreatedAt);

        var totalCount = await followingQuery.CountAsync(cancellationToken);

        var followingIds = await followingQuery
            .Skip(skip)
            .Take(pageSize)
            .Select(f => f.FollowingId)
            .ToListAsync(cancellationToken);

        var users = await GetUserSummariesAsync(followingIds, viewerUserId, cancellationToken);

        return new UserListResponse
        {
            Users = users,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            HasMore = skip + pageSize < totalCount
        };
    }

    public async Task UpdateProfileAsync(
        string userId,
        string? displayName,
        string? bio,
        bool isPublic,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException($"User not found: {userId}");
        }

        // Validate display name
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            if (displayName.Length > 100)
                throw new ArgumentException("Display name cannot exceed 100 characters");
        }

        // Validate bio
        if (!string.IsNullOrWhiteSpace(bio))
        {
            if (bio.Length > 500)
                throw new ArgumentException("Bio cannot exceed 500 characters");
        }

        user.DisplayName = string.IsNullOrWhiteSpace(displayName) ? null : displayName.Trim();
        user.Bio = string.IsNullOrWhiteSpace(bio) ? null : bio.Trim();
        user.IsPublic = isPublic;

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Profile updated for user: {UserId}", userId);
    }

    public async Task UpdateLastActiveAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user != null)
        {
            user.LastActiveAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    // Private helper methods

    private async Task<UserStatsDto> GetUserStatsAsync(string userId, CancellationToken cancellationToken)
    {
        // Count prompts
        var promptsCount = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.Ownership.OwnerUserId == userId && !p.ModerationInfo.IsHidden)
            .CountAsync(cancellationToken);

        // Count comments
        var commentsCount = await _context.Comments
            .AsNoTracking()
            .Where(c => c.AuthorUserId == userId && !c.IsDeleted && !c.IsHidden)
            .CountAsync(cancellationToken);

        // Sum helpful reactions from comments
        var helpfulReactions = await _context.Comments
            .AsNoTracking()
            .Where(c => c.AuthorUserId == userId && !c.IsDeleted && !c.IsHidden)
            .SumAsync(c => c.HelpfulCount, cancellationToken);

        // Get follower/following counts from user
        var user = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new { u.FollowerCount, u.FollowingCount })
            .FirstOrDefaultAsync(cancellationToken);

        return new UserStatsDto
        {
            PromptsCreated = promptsCount,
            CommentsPosted = commentsCount,
            HelpfulReactions = helpfulReactions,
            FollowerCount = user?.FollowerCount ?? 0,
            FollowingCount = user?.FollowingCount ?? 0
        };
    }

    private async Task<List<BadgeSummaryDto>> GetUserBadgesAsync(string userId, CancellationToken cancellationToken)
    {
        var badges = await _context.Set<Domain.Aggregates.BadgeAwarded>()
            .AsNoTracking()
            .Where(ba => ba.UserId == userId)
            .OrderByDescending(ba => ba.AwardedAt)
            .Take(10)
            .Select(ba => new
            {
                ba.BadgeId,
                ba.AwardedAt
            })
            .ToListAsync(cancellationToken);

        if (!badges.Any())
            return new List<BadgeSummaryDto>();

        // Get all badge details first, then filter in memory
        var allBadgeDetails = await _context.Set<Domain.Aggregates.Badge>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        
        var badgeDetailsDict = allBadgeDetails.ToDictionary(b => b.Id);

        return badges
            .Where(b => badgeDetailsDict.ContainsKey(b.BadgeId))
            .Select(b => new BadgeSummaryDto
            {
                Id = b.BadgeId.Value,
                Name = badgeDetailsDict[b.BadgeId].Name,
                Description = badgeDetailsDict[b.BadgeId].Description,
                IconName = badgeDetailsDict[b.BadgeId].IconName,
                Category = badgeDetailsDict[b.BadgeId].Category.ToString(),
                Criteria = badgeDetailsDict[b.BadgeId].Criteria,
                Points = badgeDetailsDict[b.BadgeId].Points,
                AwardedAt = b.AwardedAt
            })
            .ToList();
    }

    private async Task<List<PromptSummaryDto>> GetRecentPromptsAsync(string userId, CancellationToken cancellationToken)
    {
        var prompts = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.Ownership.OwnerUserId == userId && !p.ModerationInfo.IsHidden)
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .ToListAsync(cancellationToken);

        var result = new List<PromptSummaryDto>();
        foreach (var p in prompts)
        {
            // Count comments for this prompt
            var commentCount = await _context.Comments
                .AsNoTracking()
                .CountAsync(c => c.PromptId == p.Id.Value && !c.IsDeleted && !c.IsHidden, cancellationToken);

            result.Add(new PromptSummaryDto
            {
                Id = p.Id.Value,
                Title = p.Title.Value,
                Category = p.Metadata.PromptType ?? "General",
                Views = p.ViewCount,
                CommentCount = commentCount,
                CreatedAt = p.CreatedAt
            });
        }

        return result;
    }

    private async Task<List<CommentSummaryDto>> GetRecentCommentsAsync(string userId, CancellationToken cancellationToken)
    {
        var comments = await _context.Comments
            .AsNoTracking()
            .Where(c => c.AuthorUserId == userId && !c.IsDeleted && !c.IsHidden)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .ToListAsync(cancellationToken);

        // Get all prompt IDs from comments
        var promptIds = comments.Select(c => c.PromptId).Distinct().ToList();

        // Load all prompts in one query and create a dictionary
        var prompts = await _context.Prompts
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var promptDict = prompts
            .ToDictionary(p => p.Id.Value, p => p.Title.Value);

        var result = new List<CommentSummaryDto>();
        foreach (var c in comments)
        {
            var promptTitle = promptDict.TryGetValue(c.PromptId, out var title) ? title : "Unknown";

            result.Add(new CommentSummaryDto
            {
                Id = c.Id.Value,
                PromptId = c.PromptId,
                PromptTitle = promptTitle,
                Content = c.CommentText.Length > 200 ? c.CommentText.Substring(0, 200) + "..." : c.CommentText,
                CreatedAt = c.CreatedAt
            });
        }

        return result;
    }

    private async Task<List<UserSummaryDto>> GetUserSummariesAsync(
        List<string> userIds,
        string? viewerUserId,
        CancellationToken cancellationToken)
    {
        if (!userIds.Any())
            return new List<UserSummaryDto>();

        var users = await _context.Auth0Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToListAsync(cancellationToken);

        // Check which users the viewer is following
        Dictionary<string, bool> followingStatus = new();
        if (viewerUserId != null)
        {
            var following = await _context.Set<Domain.Aggregates.UserFollow>()
                .AsNoTracking()
                .Where(f => f.FollowerId == viewerUserId && userIds.Contains(f.FollowingId))
                .Select(f => f.FollowingId)
                .ToListAsync(cancellationToken);

            followingStatus = userIds.ToDictionary(id => id, id => following.Contains(id));
        }

        return users.Select(u => new UserSummaryDto
        {
            UserId = u.Id,
            Username = u.UserName!,
            DisplayName = u.DisplayName,
            AvatarUrl = u.AvatarUrl,
            ReputationScore = u.ReputationScore,
            FollowerCount = u.FollowerCount,
            IsFollowing = viewerUserId == null ? null : followingStatus.GetValueOrDefault(u.Id, false)
        }).ToList();
    }

    public async Task UpdateAvatarAsync(string userId, string? avatarUrl, CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users.FindAsync(new object[] { userId }, cancellationToken);
        if (user == null)
        {
            throw new InvalidOperationException("User not found");
        }

        user.AvatarUrl = avatarUrl;
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Updated avatar for user {UserId}. New URL: {Url}", userId, avatarUrl ?? "null");
    }
}
