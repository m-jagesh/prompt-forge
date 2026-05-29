namespace PromptVault.Domain.Entities;

/// <summary>
/// Represents a user in the system authenticated via Auth0 OIDC.
/// Simplified user model without ASP.NET Identity dependencies.
/// </summary>
public class User
{
    /// <summary>
    /// Internal database identifier (GUID).
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Auth0 subject identifier (from 'sub' claim).
    /// This is the unique identifier from Auth0.
    /// </summary>
    public string Auth0SubjectId { get; set; } = string.Empty;

    /// <summary>
    /// User's email address (from Auth0 claims).
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// User's display name (from Auth0 claims or email).
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Username for mentions and @references.
    /// Derived from email or display name for compatibility with legacy ApplicationUser code.
    /// AUTH_MIGRATION Phase 3+: Added for backward compatibility with services using UserName.
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Normalized username for case-insensitive lookups.
    /// AUTH_MIGRATION Phase 3+: Added for backward compatibility with UserMentionService.
    /// </summary>
    public string? NormalizedUserName { get; set; }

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
    /// Timestamp of the user's last activity (prompt creation, comment, vote, etc.).
    /// FEATURE_026: User activity tracking for "last active" display.
    /// </summary>
    public DateTime? LastActiveAt { get; set; }

    /// <summary>
    /// Timestamp of the user's last feed read.
    /// Used to track unread activity feed items.
    /// </summary>
    public DateTime? LastFeedReadAt { get; set; }

    /// <summary>
    /// Number of email bounces for this user's email address.
    /// FEATURE_023: Email notification system tracking for deliverability.
    /// Used to detect invalid/unreachable email addresses.
    /// </summary>
    public int EmailBounceCount { get; set; } = 0;

    /// <summary>
    /// Whether email delivery is disabled for this user (due to bounces or user preference).
    /// FEATURE_023: Email notification system.
    /// </summary>
    public bool EmailDisabled { get; set; } = false;

    /// <summary>
    /// Timestamp of the last email sent to this user.
    /// FEATURE_023: Email notification system rate limiting.
    /// </summary>
    public DateTime? LastEmailSentAt { get; set; }

    /// <summary>
    /// Comma-separated list of roles assigned to the user.
    /// Stored in database for local role management.
    /// </summary>
    public string Roles { get; set; } = "User"; // Default role

    /// <summary>
    /// Hashed password for local authentication (admin users only).
    /// CS-41237: Admin-only local login support.
    /// Null for Auth0-only users.
    /// </summary>
    public string? PasswordHash { get; set; }

    /// <summary>
    /// When the user was created in the local database.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last time the user logged in.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Whether the user account is marked for deletion (soft delete).
    /// AUTH_MIGRATION: Added for Auth0 users - account deletion without password.
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// When the account was marked for deletion.
    /// AUTH_MIGRATION: Added for Auth0 users - account deletion without password.
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Optional reason for account deletion.
    /// AUTH_MIGRATION: Added for Auth0 users - account deletion without password.
    /// </summary>
    public string? DeletionReason { get; set; }

    /// <summary>
    /// Denormalized count of users following this user.
    /// AUTH_MIGRATION: Migrated from ApplicationUser for follow feature.
    /// </summary>
    public int FollowerCount { get; set; } = 0;

    /// <summary>
    /// Denormalized count of users this user is following.
    /// AUTH_MIGRATION: Migrated from ApplicationUser for follow feature.
    /// </summary>
    public int FollowingCount { get; set; } = 0;

    /// <summary>
    /// Optional avatar URL.
    /// AUTH_MIGRATION Phase 2: Migrated from ApplicationUser.
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Whether the user is suspended (cannot login or create content).
    /// AUTH_MIGRATION Phase 2: Migrated from ApplicationUser.
    /// </summary>
    public bool IsSuspended { get; set; } = false;

    /// <summary>
    /// Number of times the user has been suspended.
    /// AUTH_MIGRATION Phase 2: Migrated from ApplicationUser.
    /// </summary>
    public int SuspensionCount { get; set; } = 0;

    /// <summary>
    /// Timestamp of when the user verified email (null if unverified).
    /// AUTH_MIGRATION Phase 2: Migrated from ApplicationUser.
    /// </summary>
    public DateTime? EmailVerifiedAt { get; set; }

    /// <summary>
    /// Whether email is confirmed.
    /// AUTH_MIGRATION Phase 2: For Auth0 users, this is typically true after first login.
    /// </summary>
    public bool EmailConfirmed { get; set; } = true;

    /// <summary>
    /// Get roles as a list.
    /// </summary>
    public IList<string> GetRoles()
    {
        return Roles.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(r => r.Trim())
            .ToList();
    }

    /// <summary>
    /// Set roles from a list.
    /// </summary>
    public void SetRoles(IEnumerable<string> roles)
    {
        Roles = string.Join(",", roles);
    }
}
