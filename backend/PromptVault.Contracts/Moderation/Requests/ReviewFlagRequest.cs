using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Moderation.Requests;

/// <summary>
/// Request model for reviewing a moderation flag (admin/moderator action)
/// </summary>
public class ReviewFlagRequest
{
    /// <summary>
    /// Admin/moderator notes regarding the flag resolution
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Resolution notes cannot exceed 2000 characters")]
    public string? ResolutionNotes { get; set; }
}
