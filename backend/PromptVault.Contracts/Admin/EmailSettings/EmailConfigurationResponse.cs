namespace PromptVault.Contracts.Admin.EmailSettings;

/// <summary>
/// Response DTO for email configuration
/// Password is never returned - only indicates if password exists
/// </summary>
public record EmailConfigurationResponse
{
    public Guid Id { get; init; }
    public string SmtpHost { get; init; } = string.Empty;
    public int SmtpPort { get; init; }
    public string SmtpUsername { get; init; } = string.Empty;
    public bool HasPassword { get; init; } // True if password exists (never return actual password)
    public string FromAddress { get; init; } = string.Empty;
    public string FromName { get; init; } = string.Empty;
    public bool EnableSsl { get; init; }
    public bool EnableTls { get; init; }
    public DateTime UpdatedAt { get; init; }
    public string UpdatedByUserEmail { get; init; } = string.Empty;
}
