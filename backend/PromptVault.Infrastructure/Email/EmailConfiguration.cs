namespace PromptVault.Infrastructure.Email;

/// <summary>
/// Configuration settings for email service.
/// Binds to "Email" section in appsettings.json.
/// </summary>
public class EmailConfiguration
{
    /// <summary>
    /// Gets or sets whether email sending is enabled.
    /// When false, emails are logged but not sent (useful for testing).
    /// </summary>
    public bool EnableSending { get; set; } = true;

    /// <summary>
    /// Gets or sets the SMTP server hostname.
    /// </summary>
    public string SmtpHost { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SMTP server port.
    /// Common values: 25, 587 (TLS), 465 (SSL).
    /// </summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    /// Gets or sets whether to use SSL/TLS encryption.
    /// </summary>
    public bool UseSsl { get; set; } = true;

    /// <summary>
    /// Gets or sets the SMTP username for authentication.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SMTP password for authentication.
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the default "From" email address.
    /// </summary>
    public string FromEmail { get; set; } = "noreply@promptvault.local";

    /// <summary>
    /// Gets or sets the default "From" display name.
    /// </summary>
    public string FromName { get; set; } = "PromptVault";

    /// <summary>
    /// Gets or sets the SMTP connection timeout in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Validates the configuration.
    /// </summary>
    public void Validate()
    {
        if (EnableSending)
        {
            if (string.IsNullOrWhiteSpace(SmtpHost))
                throw new InvalidOperationException("SMTP host is required when email sending is enabled.");

            if (SmtpPort <= 0 || SmtpPort > 65535)
                throw new InvalidOperationException("SMTP port must be between 1 and 65535.");

            if (string.IsNullOrWhiteSpace(FromEmail))
                throw new InvalidOperationException("From email address is required.");
        }
    }
}
