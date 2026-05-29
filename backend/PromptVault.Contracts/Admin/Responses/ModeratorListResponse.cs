namespace PromptVault.Contracts.Admin;

/// <summary>
/// Response containing list of moderators with pagination info
/// </summary>
public class ModeratorListResponse
{
    /// <summary>
    /// List of moderators with their activity metrics
    /// </summary>
    public required IReadOnlyList<ModeratorListItemResponse> Moderators { get; set; }

    /// <summary>
    /// Total count of moderators (for pagination support)
    /// </summary>
    public int TotalCount { get; set; }
}
