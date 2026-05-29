namespace PromptVault.Contracts.Ownership.Responses;

/// <summary>
/// Response model for prompt ownership claim operations
/// </summary>
public class ClaimOwnershipResponse
{
    /// <summary>
    /// Number of prompts successfully claimed
    /// </summary>
    public int ClaimedCount { get; set; }

    /// <summary>
    /// Number of prompts that failed to be claimed
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// Total number of prompts processed in this operation
    /// </summary>
    public int TotalProcessed { get; set; }

    /// <summary>
    /// Human-readable message about the operation result
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// List of error messages for failed claims (if any)
    /// </summary>
    public List<string> Errors { get; set; } = new();

    /// <summary>
    /// Creates a successful response with no claims
    /// </summary>
    public static ClaimOwnershipResponse NoPromptsToClaim()
    {
        return new ClaimOwnershipResponse
        {
            ClaimedCount = 0,
            FailedCount = 0,
            TotalProcessed = 0,
            Message = "No prompts to claim from this session",
        };
    }

    /// <summary>
    /// Creates a successful response with claimed prompts
    /// </summary>
    public static ClaimOwnershipResponse Success(int claimedCount)
    {
        return new ClaimOwnershipResponse
        {
            ClaimedCount = claimedCount,
            FailedCount = 0,
            TotalProcessed = claimedCount,
            Message = $"Successfully claimed {claimedCount} prompt{(claimedCount == 1 ? "" : "s")}",
        };
    }

    /// <summary>
    /// Creates a partial success response (some claimed, some failed)
    /// </summary>
    public static ClaimOwnershipResponse PartialSuccess(
        int claimedCount,
        int failedCount,
        List<string> errors
    )
    {
        return new ClaimOwnershipResponse
        {
            ClaimedCount = claimedCount,
            FailedCount = failedCount,
            TotalProcessed = claimedCount + failedCount,
            Message = $"Claimed {claimedCount} prompts, {failedCount} failed",
            Errors = errors,
        };
    }
}
