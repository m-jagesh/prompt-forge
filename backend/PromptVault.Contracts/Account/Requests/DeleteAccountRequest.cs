namespace PromptVault.Contracts.Account.Requests;

/// <summary>
/// Request to delete user account
/// FEATURE_026: Account deletion workflow
/// AUTH_MIGRATION: Password no longer required for Auth0 users
/// </summary>
public class DeleteAccountRequest
{
    /// <summary>
    /// Optional reason for account deletion
    /// </summary>
    public string? Reason { get; set; }
}
