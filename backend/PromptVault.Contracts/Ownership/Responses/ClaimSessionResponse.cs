namespace PromptVault.Contracts.Ownership.Responses;

/// <summary>
/// Response DTO for claim session operation.
/// </summary>
public sealed class ClaimSessionResponse
{
    /// <summary>
    /// Indicates whether the claim operation succeeded.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Human-readable message describing the result.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Number of prompts claimed in this operation.
    /// Will be 0 if already claimed or no prompts found.
    /// </summary>
    public int ClaimedPromptCount { get; set; }
}
