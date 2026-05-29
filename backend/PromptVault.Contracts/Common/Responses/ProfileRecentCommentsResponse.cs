namespace PromptVault.Contracts.Common.Responses;

/// <summary>
/// Paginated response for recent comments on the current user's prompts.
/// </summary>
public class ProfileRecentCommentsResponse
{
    public List<ProfileRecentCommentItem> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasPrev { get; set; }
    public bool HasNext { get; set; }
}

/// <summary>
/// Summary item for a recent comment on one of the user's prompts.
/// </summary>
public class ProfileRecentCommentItem
{
    public Guid Id { get; set; }
    public Guid PromptId { get; set; }
    public string PromptTitle { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string AuthorUsername { get; set; } = string.Empty;
    public string? AuthorDisplayName { get; set; }
    public string? AuthorAvatarUrl { get; set; }
}
