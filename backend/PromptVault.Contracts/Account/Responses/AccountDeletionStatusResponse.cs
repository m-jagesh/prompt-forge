namespace PromptVault.Contracts.Account.Responses;

/// <summary>
/// Response for account deletion status
/// FEATURE_026: Account deletion workflow
/// </summary>
public class AccountDeletionStatusResponse
{
    /// <summary>
    /// Whether the account is marked for deletion
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Timestamp when account was marked for deletion
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// Days remaining before permanent deletion
    /// </summary>
    public int? DaysRemaining { get; set; }

    /// <summary>
    /// Message describing deletion status
    /// </summary>
    public string? Message { get; set; }
}
