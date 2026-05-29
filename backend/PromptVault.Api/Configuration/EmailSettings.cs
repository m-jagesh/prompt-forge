using System.ComponentModel.DataAnnotations;

namespace PromptVault.Api.Configuration;

/// <summary>
/// Configuration settings for email services.
/// </summary>
public class EmailSettings : IValidatableObject
{
    /// <summary>
    /// Gets or sets whether email sending is enabled.
    /// Set to false for development/testing to disable email features.
    /// </summary>
    public bool EnableSending { get; set; } = false;

    /// <summary>
    /// Gets or sets the SMTP server host.
    /// Required only when EnableSending is true.
    /// </summary>
    public string SmtpHost { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the SMTP server port.
    /// </summary>
    [Range(1, 65535, ErrorMessage = "SMTP Port must be between 1 and 65535")]
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    /// Gets or sets whether to use SSL for SMTP connection.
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
    /// Gets or sets the sender email address.
    /// Required only when EnableSending is true.
    /// </summary>
    public string FromEmail { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sender display name.
    /// </summary>
    public string FromName { get; set; } = "PromptVault";

    /// <summary>
    /// Gets or sets the default reply-to email address.
    /// </summary>
    [EmailAddress(ErrorMessage = "Reply To Email must be a valid email address")]
    public string? ReplyToEmail { get; set; }

    /// <summary>
    /// Gets or sets the timeout for SMTP operations in seconds.
    /// </summary>
    [Range(10, 300, ErrorMessage = "Timeout must be between 10 and 300 seconds")]
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Validates the email settings. Required fields are only validated when EnableSending is true.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Only validate required fields if email sending is enabled
        if (EnableSending)
        {
            if (string.IsNullOrWhiteSpace(SmtpHost))
            {
                yield return new ValidationResult(
                    "SMTP Host is required when email sending is enabled",
                    new[] { nameof(SmtpHost) }
                );
            }

            if (string.IsNullOrWhiteSpace(FromEmail))
            {
                yield return new ValidationResult(
                    "From Email is required when email sending is enabled",
                    new[] { nameof(FromEmail) }
                );
            }
            else if (!new EmailAddressAttribute().IsValid(FromEmail))
            {
                yield return new ValidationResult(
                    "From Email must be a valid email address",
                    new[] { nameof(FromEmail) }
                );
            }

            if (string.IsNullOrWhiteSpace(FromName))
            {
                yield return new ValidationResult(
                    "From Name is required when email sending is enabled",
                    new[] { nameof(FromName) }
                );
            }
        }
    }
}
