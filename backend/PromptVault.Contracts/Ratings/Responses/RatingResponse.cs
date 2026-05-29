namespace PromptVault.Contracts.Ratings.Responses;

/// <summary>
/// Response DTO for rating submission result
/// </summary>
public class RatingResponse
{
    /// <summary>
    /// Rating unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Associated prompt ID
    /// </summary>
    public Guid PromptId { get; set; }

    /// <summary>
    /// User identifier (authenticated users only)
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Star rating value (1-5)
    /// </summary>
    public int RatingValue { get; set; }

    /// <summary>
    /// When the rating was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the rating was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Updated prompt statistics after rating submission
    /// </summary>
    public PromptStatsResponse PromptStats { get; set; } = new();
}

/// <summary>
/// Prompt rating statistics
/// </summary>
public class PromptStatsResponse
{
    /// <summary>
    /// Average rating (1.0 - 5.0)
    /// </summary>
    public decimal AverageRating { get; set; }

    /// <summary>
    /// Total number of ratings
    /// </summary>
    public int RatingCount { get; set; }
}
