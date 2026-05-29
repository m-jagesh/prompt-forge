using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Comments.Requests;

/// <summary>
/// Request to add or change a reaction on a comment.
/// </summary>
public class ReactToCommentRequest
{
    /// <summary>
    /// The type of reaction (1=Like, 2=Helpful, 3=Insightful, 4=Funny, 5=Celebrate)
    /// </summary>
    [Required]
    [Range(1, 5, ErrorMessage = "Reaction type must be between 1 and 5")]
    public int ReactionType { get; set; }
}
