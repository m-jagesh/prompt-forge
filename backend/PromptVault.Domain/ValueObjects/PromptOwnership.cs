using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Represents ownership information for a prompt, including both session-based
/// and authenticated user ownership.
/// </summary>
public sealed class PromptOwnership : ValueObject
{
    /// <summary>
    /// Gets the authenticated owner user ID.
    /// </summary>
    public string? OwnerUserId { get; }

    /// <summary>
    /// Gets the display name of the owner (set when prompt is created).
    /// Cached from user profile to avoid joins on prompt listings.
    /// </summary>
    public string? OwnerName { get; }

    /// <summary>
    /// Gets whether this prompt has been claimed by an authenticated user.
    /// </summary>
    public bool IsClaimed => !string.IsNullOrWhiteSpace(OwnerUserId);

    /// <summary>
    /// Gets whether this prompt is anonymous (no owner).
    /// </summary>
    public bool IsAnonymous => !IsClaimed;

    private PromptOwnership(string? ownerUserId, string? ownerName)
    {
        if (ownerUserId != null && string.IsNullOrWhiteSpace(ownerUserId))
            throw new ArgumentException("Owner user ID cannot be empty or whitespace.", nameof(ownerUserId));

        if (ownerName != null && ownerName.Length > 100)
            throw new ArgumentException("Owner name cannot exceed 100 characters.", nameof(ownerName));

        OwnerUserId = ownerUserId?.Trim();
        OwnerName = ownerName?.Trim();
    }

    /// <summary>
    /// Creates ownership for an anonymous prompt with no user.
    /// </summary>
    /// <returns>Anonymous ownership instance.</returns>
    public static PromptOwnership Anonymous()
    {
        return new PromptOwnership(null, null);
    }

    /// <summary>
    /// Creates ownership for a prompt owned by an authenticated user.
    /// </summary>
    /// <param name="ownerUserId">The authenticated user ID.</param>
    /// <param name="ownerName">The display name of the owner.</param>
    /// <returns>User-owned ownership instance.</returns>
    /// <exception cref="ArgumentException">Thrown if ownerUserId is null or whitespace, or ownerName exceeds 100 characters.</exception>
    public static PromptOwnership FromUser(string ownerUserId, string? ownerName = null)
    {
        if (string.IsNullOrWhiteSpace(ownerUserId))
            throw new ArgumentException("Owner user ID is required.", nameof(ownerUserId));

        return new PromptOwnership(ownerUserId, ownerName);
    }

    /// <summary>
    /// Claims ownership of this prompt for an authenticated user.
    /// </summary>
    /// <param name="userId">The user ID claiming ownership.</param>
    /// <param name="userName">The display name of the claiming user.</param>
    /// <returns>New ownership instance with claimed status.</returns>
    /// <exception cref="InvalidOperationException">Thrown if prompt is already claimed.</exception>
    /// <exception cref="ArgumentException">Thrown if userId is null or whitespace.</exception>
    public PromptOwnership ClaimBy(string userId, string? userName = null)
    {
        if (IsClaimed)
            throw new InvalidOperationException("Prompt is already claimed by an authenticated user.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required to claim ownership.", nameof(userId));

        return new PromptOwnership(userId, userName);
    }

    /// <summary>
    /// Updates the owner's display name.
    /// </summary>
    /// <param name="ownerName">New display name.</param>
    /// <returns>New ownership instance with updated name.</returns>
    /// <exception cref="InvalidOperationException">Thrown if prompt is not claimed.</exception>
    public PromptOwnership WithOwnerName(string? ownerName)
    {
        if (!IsClaimed)
            throw new InvalidOperationException("Cannot set owner name on unclaimed prompt.");

        return new PromptOwnership(OwnerUserId, ownerName);
    }

    /// <summary>
    /// Checks if the specified user ID matches the owner.
    /// </summary>
    /// <param name="userId">User ID to check.</param>
    /// <returns>True if user matches, false otherwise.</returns>
    public bool IsOwnedByUser(string userId)
    {
        return IsClaimed && string.Equals(OwnerUserId, userId, StringComparison.Ordinal);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return OwnerUserId;
        yield return OwnerName;
    }
}
