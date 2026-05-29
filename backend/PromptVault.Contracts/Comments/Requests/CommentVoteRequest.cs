using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Comments.Requests;

/// <summary>
/// Request model for casting a vote on a comment
/// </summary>
public class CommentVoteRequest
{
    /// <summary>
    /// Browser session identifier from localStorage (UUID v4)
    /// </summary>
    [Required(ErrorMessage = "SessionId is required")]
    public Guid SessionId { get; set; }

    /// <summary>
    /// Type of vote to cast: "upvote" or "downvote"
    /// </summary>
    [Required(ErrorMessage = "VoteType is required")]
    [RegularExpression(
        "^(upvote|downvote)$",
        ErrorMessage = "VoteType must be 'upvote' or 'downvote'"
    )]
    public string VoteType { get; set; } = string.Empty;
}
