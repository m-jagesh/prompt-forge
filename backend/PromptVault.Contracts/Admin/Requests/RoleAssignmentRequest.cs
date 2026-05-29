using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Admin.Requests;

/// <summary>
/// Request DTO for assigning a role to a user.
/// </summary>
public class RoleAssignmentRequest
{
    /// <summary>
    /// The name of the role to assign. Must be one of: Admin, Moderator, User.
    /// </summary>
    [Required(ErrorMessage = "RoleName is required")]
    [RegularExpression(
        "^(Admin|Moderator|User)$",
        ErrorMessage = "RoleName must be one of: Admin, Moderator, User"
    )]
    public string RoleName { get; set; } = string.Empty;
}
