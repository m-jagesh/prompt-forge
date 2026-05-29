using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Moderation.Requests;

/// <summary>
/// Request model for unhiding previously hidden content
/// </summary>
public class UnhideContentRequest
{
    /// <summary>
    /// Optional notes explaining why content is being restored
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Notes cannot exceed 2000 characters")]
    public string? Notes { get; set; }
}
