namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a user mention (@username) in a comment.
/// FEATURE_026: User mentions in comments.
/// </summary>
public sealed record UserMention
{
    public string UserId { get; init; }
    public string Username { get; init; }
    public int StartIndex { get; init; }
    public int Length { get; init; }

    private UserMention(string userId, string username, int startIndex, int length)
    {
        UserId = userId;
        Username = username;
        StartIndex = startIndex;
        Length = length;
    }

    /// <summary>
    /// Creates a new user mention.
    /// </summary>
    public static UserMention Create(string userId, string username, int startIndex, int length)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty", nameof(username));

        if (startIndex < 0)
            throw new ArgumentException("StartIndex cannot be negative", nameof(startIndex));

        if (length <= 0)
            throw new ArgumentException("Length must be positive", nameof(length));

        return new UserMention(userId, username, startIndex, length);
    }
}
