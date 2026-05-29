using PromptVault.Domain.Common;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Represents moderation information for a prompt, including hidden status,
/// reason, and moderator details.
/// </summary>
public sealed class ModerationInfo : ValueObject
{
    /// <summary>
    /// Gets whether the prompt is hidden by a moderator.
    /// </summary>
    public bool IsHidden { get; }

    /// <summary>
    /// Gets the reason for hiding the prompt.
    /// </summary>
    public string? ModerationReason { get; }

    /// <summary>
    /// Gets the ID of the user (moderator/admin) who hid the prompt.
    /// </summary>
    public string? ModeratedByUserId { get; }

    /// <summary>
    /// Gets the timestamp when the prompt was hidden (UTC).
    /// </summary>
    public DateTime? ModeratedAt { get; }

    private ModerationInfo(
        bool isHidden,
        string? moderationReason,
        string? moderatedByUserId,
        DateTime? moderatedAt)
    {
        if (isHidden && string.IsNullOrWhiteSpace(moderationReason))
            throw new ArgumentException("Moderation reason is required when prompt is hidden.", nameof(moderationReason));

        if (isHidden && string.IsNullOrWhiteSpace(moderatedByUserId))
            throw new ArgumentException("Moderator user ID is required when prompt is hidden.", nameof(moderatedByUserId));

        if (isHidden && !moderatedAt.HasValue)
            throw new ArgumentException("Moderation timestamp is required when prompt is hidden.", nameof(moderatedAt));

        if (!isHidden && (moderationReason != null || moderatedByUserId != null || moderatedAt != null))
            throw new ArgumentException("Moderation details should only be set when prompt is hidden.");

        IsHidden = isHidden;
        ModerationReason = moderationReason?.Trim();
        ModeratedByUserId = moderatedByUserId?.Trim();
        ModeratedAt = moderatedAt;
    }

    /// <summary>
    /// Creates moderation info for a non-moderated prompt.
    /// </summary>
    /// <returns>Non-moderated moderation info instance.</returns>
    public static ModerationInfo NotModerated()
    {
        return new ModerationInfo(false, null, null, null);
    }

    /// <summary>
    /// Creates moderation info for a hidden prompt.
    /// </summary>
    /// <param name="reason">The reason for hiding the prompt.</param>
    /// <param name="moderatedByUserId">The ID of the moderator who hid the prompt.</param>
    /// <param name="moderatedAt">The timestamp when the prompt was hidden (UTC).</param>
    /// <returns>Hidden moderation info instance.</returns>
    /// <exception cref="ArgumentException">Thrown if required parameters are missing.</exception>
    public static ModerationInfo Hidden(string reason, string moderatedByUserId, DateTime moderatedAt)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Moderation reason is required.", nameof(reason));

        if (string.IsNullOrWhiteSpace(moderatedByUserId))
            throw new ArgumentException("Moderator user ID is required.", nameof(moderatedByUserId));

        if (moderatedAt == default)
            throw new ArgumentException("Moderation timestamp is required.", nameof(moderatedAt));

        return new ModerationInfo(true, reason, moderatedByUserId, moderatedAt);
    }

    /// <summary>
    /// Hides the prompt with the specified moderation details.
    /// </summary>
    /// <param name="reason">The reason for hiding.</param>
    /// <param name="moderatedByUserId">The ID of the moderator.</param>
    /// <returns>New moderation info instance with hidden status.</returns>
    /// <exception cref="InvalidOperationException">Thrown if prompt is already hidden.</exception>
    public ModerationInfo Hide(string reason, string moderatedByUserId)
    {
        if (IsHidden)
            throw new InvalidOperationException("Prompt is already hidden.");

        return Hidden(reason, moderatedByUserId, DateTime.UtcNow);
    }

    /// <summary>
    /// Unhides the prompt, clearing all moderation details.
    /// </summary>
    /// <returns>New moderation info instance with non-hidden status.</returns>
    /// <exception cref="InvalidOperationException">Thrown if prompt is not hidden.</exception>
    public ModerationInfo Unhide()
    {
        if (!IsHidden)
            throw new InvalidOperationException("Prompt is not hidden.");

        return NotModerated();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return IsHidden;
        yield return ModerationReason;
        yield return ModeratedByUserId;
        yield return ModeratedAt;
    }
}
