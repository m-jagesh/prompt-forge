namespace PromptVault.Contracts.Prompts.Responses;

/// <summary>
/// Response DTO for prompt list items (summary view)
/// </summary>
public class PromptListItemResponse
{
    /// <summary>
    /// Unique identifier
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Prompt title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Optional description (truncated for list view)
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Content format type (PlainText or Markdown).
    /// Determines how the prompt text should be rendered.
    /// SPEC-029: Rich Text &amp; Markdown Support.
    /// </summary>
    public string ContentFormat { get; set; } = "PlainText";

    /// <summary>
    /// Type of prompt categorization (optional)
    /// </summary>
    public string? PromptType { get; set; }

    /// <summary>
    /// AI models this prompt targets (optional, returned as empty array if null)
    /// </summary>
    public string[] TargetModels { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Languages associated with this prompt (optional, returned as empty array if null)
    /// </summary>
    public string[] Languages { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Use case tags for categorization
    /// </summary>
    public string[] UseCaseTags { get; set; } = Array.Empty<string>();

    /// <summary>
    /// Upvote count
    /// </summary>
    public int Upvotes { get; set; }

    /// <summary>
    /// Downvote count
    /// </summary>
    public int Downvotes { get; set; }

    /// <summary>
    /// View count
    /// </summary>
    public int ViewCount { get; set; }

    /// <summary>
    /// Average rating (1-5 stars)
    /// </summary>
    public decimal? AverageRating { get; set; }

    /// <summary>
    /// Rating count
    /// </summary>
    public int RatingCount { get; set; }

    /// <summary>
    /// Comment count
    /// </summary>
    public int CommentCount { get; set; }

    /// <summary>
    /// Copy count
    /// </summary>
    public int CopyCount { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last update timestamp (null if never edited)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Indicates if the prompt has been edited (computed from UpdatedAt)
    /// </summary>
    public bool IsEdited => UpdatedAt.HasValue;
}
