using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Ownership.Requests;

/// <summary>
/// Request DTO for claiming ownership of legacy session prompts.
/// </summary>
public sealed class ClaimSessionRequest
{
    /// <summary>
    /// The legacy session identifier from which to claim prompts.
    /// This corresponds to the anonymous session ID used before authentication.
    /// </summary>
    [Required(ErrorMessage = "Legacy session ID is required.")]
    [MinLength(1, ErrorMessage = "Legacy session ID cannot be empty.")]
    public string LegacySessionId { get; set; } = string.Empty;
}
