namespace PromptVault.Contracts.Insights.Responses;

/// <summary>
/// Response for bulk operations that return a count
/// </summary>
public class BulkOperationResponse
{
    /// <summary>
    /// Success message describing the operation
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Number of items processed
    /// </summary>
    public int Count { get; set; }
}
