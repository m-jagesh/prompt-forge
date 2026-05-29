namespace PromptVault.Application.DTOs;

/// <summary>
/// Model for the Welcome email template.
/// </summary>
public record WelcomeEmailModel
{
    public string UserName { get; init; } = string.Empty;
    public string ExploreUrl { get; init; } = "https://promptvault.com/prompts";
    public string HelpUrl { get; init; } = "https://promptvault.com/help";
}

/// <summary>
/// Model for the Comment Notification email template.
/// </summary>
public record CommentNotificationModel
{
    public string RecipientName { get; init; } = string.Empty;
    public string CommenterName { get; init; } = string.Empty;
    public string PromptTitle { get; init; } = string.Empty;
    public string CommentPreview { get; init; } = string.Empty;
    public string CommentUrl { get; init; } = string.Empty;
    public DateTime CommentedAt { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Model for the Password Reset email template.
/// </summary>
public record PasswordResetModel
{
    public string UserName { get; init; } = string.Empty;
    public string ResetUrl { get; init; } = string.Empty;
    public int ExpiryHours { get; init; } = 24;
    public DateTime RequestedAt { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Model for the Content Moderated email template.
/// </summary>
public record ContentModeratedModel
{
    public string UserName { get; init; } = string.Empty;
    public string ContentType { get; init; } = "content"; // "prompt" or "comment"
    public string ContentTitle { get; init; } = string.Empty;
    public string ModerationAction { get; init; } = string.Empty; // "hidden", "removed", "flagged"
    public string Reason { get; init; } = string.Empty;
    public string AppealUrl { get; init; } = string.Empty;
    public DateTime ModeratedAt { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Model for the Vote Milestone email template.
/// </summary>
public record VoteMilestoneModel
{
    public string UserName { get; init; } = string.Empty;
    public string PromptTitle { get; init; } = string.Empty;
    public int TotalVotes { get; init; }
    public int Milestone { get; init; } // 10, 50, 100, etc.
    public string PromptUrl { get; init; } = string.Empty;
}

/// <summary>
/// Model for the Weekly Digest email template.
/// </summary>
public record WeeklyDigestModel
{
    public string UserName { get; init; } = string.Empty;
    public int NewPromptsCount { get; init; }
    public int NewCommentsCount { get; init; }
    public List<TopPromptItem> TopPrompts { get; init; } = new();
    public string ExploreUrl { get; init; } = "https://promptvault.com/prompts";
}

/// <summary>
/// Top prompt item for weekly digest.
/// </summary>
public record TopPromptItem
{
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public int VoteCount { get; init; }
    public string Url { get; init; } = string.Empty;
}

/// <summary>
/// Model for the Content Restored email template.
/// </summary>
public record ContentRestoredModel
{
    public string UserName { get; init; } = string.Empty;
    public string ContentType { get; init; } = "content"; // "prompt" or "comment"
    public string ContentTitle { get; init; } = string.Empty;
    public string ContentUrl { get; init; } = string.Empty;
    public string RestorationReason { get; init; } = string.Empty;
    public DateTime RestoredAt { get; init; } = DateTime.UtcNow;
}
