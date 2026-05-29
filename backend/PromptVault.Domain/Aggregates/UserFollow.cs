using PromptVault.Domain.Common;

namespace PromptVault.Domain.Aggregates;

/// <summary>
/// User follow relationship aggregate.
/// FEATURE_026: Social features - follow system.
/// Represents one user following another user.
/// </summary>
public sealed class UserFollow : AggregateRoot<UserFollowId>
{
    public string FollowerId { get; private set; } = string.Empty;
    public string FollowingId { get; private set; } = string.Empty;
    public new DateTime CreatedAt { get; private set; }

    // Private constructor for EF Core
    private UserFollow() { }

    private UserFollow(
        UserFollowId id,
        string followerId,
        string followingId)
    {
        Id = id;
        FollowerId = followerId;
        FollowingId = followingId;
        CreatedAt = DateTime.UtcNow;

        ValidateNotSelf();
    }

    /// <summary>
    /// Creates a new follow relationship.
    /// </summary>
    /// <param name="followerId">The user who is following</param>
    /// <param name="followingId">The user being followed</param>
    /// <returns>New UserFollow instance</returns>
    public static UserFollow Create(string followerId, string followingId)
    {
        if (string.IsNullOrWhiteSpace(followerId))
            throw new ArgumentException("FollowerId cannot be empty", nameof(followerId));

        if (string.IsNullOrWhiteSpace(followingId))
            throw new ArgumentException("FollowingId cannot be empty", nameof(followingId));

        var id = new UserFollowId(Guid.NewGuid());
        return new UserFollow(id, followerId, followingId);
    }

    /// <summary>
    /// Validates that a user cannot follow themselves.
    /// </summary>
    private void ValidateNotSelf()
    {
        if (FollowerId == FollowingId)
            throw new InvalidOperationException("A user cannot follow themselves");
    }
}

/// <summary>
/// Strongly-typed ID for UserFollow aggregate.
/// </summary>
public record UserFollowId(Guid Value);
