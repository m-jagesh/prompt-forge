namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request for bulk hiding prompts
/// </summary>
public class BulkHidePromptsRequest
{
    /// <summary>
    /// List of prompt IDs to hide
    /// </summary>
    public List<Guid> PromptIds { get; set; } = new();

    /// <summary>
    /// Reason for hiding the prompts
    /// </summary>
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// Request for bulk unhiding prompts
/// </summary>
public class BulkUnhidePromptsRequest
{
    /// <summary>
    /// List of prompt IDs to unhide
    /// </summary>
    public List<Guid> PromptIds { get; set; } = new();
}
