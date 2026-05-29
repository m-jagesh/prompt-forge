using Microsoft.AspNetCore.Identity;

namespace PromptVault.Infrastructure.Persistence;

/// <summary>
/// Extends ASP.NET Core IdentityUser with PromptVault specific profile fields.
/// Migrated from Data.Entities.ApplicationUser (Phase 3 cleanup).
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Display name shown publicly.
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// Optional avatar URL.
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// User bio/description (max 500 characters).
    /// FEATURE_026: Public user profiles.
    /// </summary>
    public string? Bio { get; set; }

    /// <summary>
    /// Whether the user's profile is publicly visible.
    /// FEATURE_026: Privacy controls for public profiles.
    /// </summary>
    public bool IsPublic { get; set; } = true;

    /// <summary>
    /// Calculated reputation score based on contributions and engagement.
    /// FEATURE_026: Gamification and user reputation system.
    /// Recalculated daily by background service.
    /// </summary>
    public int ReputationScore { get; set; } = 0;

    /// <summary>
    /// Denormalized count of users following this user.
    /// FEATURE_026: Social features - follow system.
    /// Updated on follow/unfollow actions for performance.
    /// </summary>
    public int FollowerCount { get; set; } = 0;

    /// <summary>
    /// Denormalized count of users this user is following.
    /// FEATURE_026: Social features - follow system.
    /// Updated on follow/unfollow actions for performance.
    /// </summary>
    public int FollowingCount { get; set; } = 0;

    /// <summary>
    /// Timestamp of the user's last activity (prompt creation, comment, vote, etc.).
    /// FEATURE_026: User activity tracking for "last active" display.
    /// </summary>
    public DateTime? LastActiveAt { get; set; }

    /// <summary>
    /// Legacy session claimed by this user (for ownership migration).
    /// </summary>
    public Guid? ClaimedLegacySessionId { get; set; }

    /// <summary>
    /// Timestamp of when the user verified email (null if unverified).
    /// </summary>
    public DateTime? EmailVerifiedAt { get; set; }

    /// <summary>
    /// Timestamp of the user's last successful login (null if never logged in).
    /// Used for adoption time metrics.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Whether the user is suspended (cannot login or create content).
    /// VERSION_1_3: Admin user management feature.
    /// </summary>
    public bool IsSuspended { get; set; } = false;

    /// <summary>
    /// Timestamp when the user account was created.
    /// VERSION_1_3: For user growth metrics and admin dashboard.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Number of times the user has been suspended.
    /// VERSION_1_3: Tracks suspension history for moderation.
    /// </summary>
    public int SuspensionCount { get; set; } = 0;

    /// <summary>
    /// Number of email bounces for this user's email address.
    /// FEATURE_023: Email notification system tracking for deliverability.
    /// Used to detect invalid/unreachable email addresses.
    /// </summary>
    public int EmailBounceCount { get; set; } = 0;

    /// <summary>
    /// Whether email sending is disabled for this user due to bounces or user request.
    /// FEATURE_023: Email notification system bounce management.
    /// Prevents further email attempts to problematic addresses.
    /// </summary>
    public bool EmailDisabled { get; set; } = false;

    /// <summary>
    /// Timestamp of the last email successfully sent to this user.
    /// FEATURE_023: Email notification system rate limiting and tracking.
    /// Used for rate limiting calculations and delivery metrics.
    /// </summary>
    public DateTime? LastEmailSentAt { get; set; }

    /// <summary>
    /// Timestamp of when the user last read their activity feed.
    /// FEATURE_026: Activity feed unread tracking.
    /// Used to calculate unread activity count.
    /// </summary>
    public DateTime? LastFeedReadAt { get; set; }

    /// <summary>
    /// Soft delete flag - marks account as deleted without removing data immediately.
    /// FEATURE_026: Account deletion workflow with 30-day grace period.
    /// Allows users to restore their account within 30 days.
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Timestamp when the account was marked for deletion.
    /// FEATURE_026: Account deletion workflow.
    /// After 30 days from this date, account data is permanently anonymized.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Optional reason provided by user for account deletion.
    /// FEATURE_026: Account deletion workflow.
    /// Used for analytics and improvement purposes.
    /// </summary>
    public string? DeletionReason { get; set; }

    // Navigation collections (will be populated as needed)
    // Note: Keeping commented until we verify all entity migrations
    // public ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
    // public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
