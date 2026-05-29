using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Moderation;

/// <summary>
/// UserSuspension aggregate root - represents a user account suspension.
/// Business rules: Must have reason, can be temporary or permanent, auto-expires after duration.
/// Phase 3: DDD Migration - Converting from anemic Data.Entities.UserSuspension
/// </summary>
public sealed class UserSuspension : AggregateRoot<SuspensionId>
{
    /// <summary>
    /// ID of the suspended user
    /// </summary>
    public string UserId { get; private set; } = null!;

    /// <summary>
    /// ID of the admin/moderator who issued the suspension
    /// </summary>
    public string SuspendedByUserId { get; private set; } = null!;

    /// <summary>
    /// Reason for the suspension (required)
    /// </summary>
    public string Reason { get; private set; } = null!;

    /// <summary>
    /// Additional notes about the suspension
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// When the suspension was issued
    /// </summary>
    public DateTime SuspendedAt { get; private set; }

    /// <summary>
    /// When the suspension expires (null = permanent)
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// When the suspension was lifted manually
    /// </summary>
    public DateTime? UnsuspendedAt { get; private set; }

    /// <summary>
    /// ID of the admin who unsuspended the user
    /// </summary>
    public string? UnsuspendedByUserId { get; private set; }

    /// <summary>
    /// Whether this suspension is currently active
    /// </summary>
    public bool IsActive { get; private set; }

    /// <summary>
    /// EF Core constructor
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    private UserSuspension() { }
#pragma warning restore CS8618

    /// <summary>
    /// Private constructor for domain logic
    /// </summary>
    private UserSuspension(
        SuspensionId id,
        string userId,
        string suspendedByUserId,
        string reason,
        string? notes,
        DateTime suspendedAt,
        DateTime? expiresAt)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(suspendedByUserId))
            throw new ArgumentException("Suspended by user ID cannot be empty", nameof(suspendedByUserId));

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Suspension reason is required", nameof(reason));

        if (reason.Length > 500)
            throw new InvalidOperationException("Suspension reason cannot exceed 500 characters");

        if (expiresAt.HasValue && expiresAt.Value <= suspendedAt)
            throw new InvalidOperationException("Expiry date must be after suspension date");

        Id = id;
        UserId = userId;
        SuspendedByUserId = suspendedByUserId;
        Reason = reason;
        Notes = notes;
        SuspendedAt = suspendedAt;
        ExpiresAt = expiresAt;
        IsActive = true;
    }

    /// <summary>
    /// Factory method: Suspend a user temporarily
    /// </summary>
    public static UserSuspension SuspendTemporary(
        string userId,
        string suspendedByUserId,
        string reason,
        TimeSpan duration,
        string? notes = null)
    {
        var now = DateTime.UtcNow;
        var expiresAt = now.Add(duration);

        var suspension = new UserSuspension(
            SuspensionId.Create(Guid.NewGuid()),
            userId,
            suspendedByUserId,
            reason,
            notes,
            now,
            expiresAt);

        suspension.AddDomainEvent(new UserSuspendedEvent(
            suspension.Id,
            suspension.UserId,
            suspension.SuspendedByUserId,
            suspension.Reason,
            suspension.ExpiresAt,
            IsPermanent: false));

        return suspension;
    }

    /// <summary>
    /// Factory method: Suspend a user permanently
    /// </summary>
    public static UserSuspension SuspendPermanent(
        string userId,
        string suspendedByUserId,
        string reason,
        string? notes = null)
    {
        var suspension = new UserSuspension(
            SuspensionId.Create(Guid.NewGuid()),
            userId,
            suspendedByUserId,
            reason,
            notes,
            DateTime.UtcNow,
            expiresAt: null);

        suspension.AddDomainEvent(new UserSuspendedEvent(
            suspension.Id,
            suspension.UserId,
            suspension.SuspendedByUserId,
            suspension.Reason,
            ExpiresAt: null,
            IsPermanent: true));

        return suspension;
    }

    /// <summary>
    /// Lift the suspension manually
    /// </summary>
    public void Unsuspend(string unsuspendedByUserId)
    {
        if (!IsActive)
            throw new InvalidOperationException("Suspension is not active");

        if (string.IsNullOrWhiteSpace(unsuspendedByUserId))
            throw new ArgumentException("Unsuspended by user ID is required", nameof(unsuspendedByUserId));

        IsActive = false;
        UnsuspendedAt = DateTime.UtcNow;
        UnsuspendedByUserId = unsuspendedByUserId;

        AddDomainEvent(new UserUnsuspendedEvent(
            Id,
            UserId,
            unsuspendedByUserId));
    }

    /// <summary>
    /// Mark suspension as expired (called by background job)
    /// </summary>
    public void MarkAsExpired()
    {
        if (!IsActive)
            return; // Already inactive

        if (!ExpiresAt.HasValue)
            throw new InvalidOperationException("Cannot expire a permanent suspension");

        if (ExpiresAt.Value > DateTime.UtcNow)
            throw new InvalidOperationException("Suspension has not expired yet");

        IsActive = false;

        AddDomainEvent(new SuspensionExpiredEvent(
            Id,
            UserId,
            ExpiresAt.Value));
    }

    /// <summary>
    /// Check if suspension has expired naturally
    /// </summary>
    public bool HasExpired()
    {
        return ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
    }

    /// <summary>
    /// Check if suspension is permanent
    /// </summary>
    public bool IsPermanent => !ExpiresAt.HasValue;

    /// <summary>
    /// Get remaining duration (null if permanent or expired)
    /// </summary>
    public TimeSpan? RemainingDuration
    {
        get
        {
            if (!IsActive || !ExpiresAt.HasValue)
                return null;

            var remaining = ExpiresAt.Value - DateTime.UtcNow;
            return remaining.TotalSeconds > 0 ? remaining : TimeSpan.Zero;
        }
    }
}
