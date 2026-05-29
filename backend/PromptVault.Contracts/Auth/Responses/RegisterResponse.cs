namespace PromptVault.Contracts.Auth.Responses;

/// <summary>
/// Response model for successful registration
/// </summary>
public class RegisterResponse
{
    /// <summary>
    /// User ID of newly created account
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Registered email address
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Indicates verification email was sent
    /// </summary>
    public bool VerificationEmailSent { get; set; }

    /// <summary>
    /// Message to display to user
    /// </summary>
    public string Message { get; set; } = "Registration successful. You can now log in.";
}
