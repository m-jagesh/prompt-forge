namespace PromptVault.Domain.Entities.Configuration;

/// <summary>
/// Email configuration entity for SMTP settings
/// Stores email server configuration with encrypted password
/// Singleton pattern - only one configuration should exist in database
/// </summary>
public class EmailConfiguration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// SMTP server host (e.g., smtp.gmail.com)
    /// </summary>
    public string SmtpHost { get; set; } = string.Empty;

    /// <summary>
    /// SMTP server port (typically 587 for TLS, 465 for SSL, 25 for non-encrypted)
    /// </summary>
    public int SmtpPort { get; set; } = 587;

    /// <summary>
    /// SMTP authentication username
    /// </summary>
    public string SmtpUsername { get; set; } = string.Empty;

    /// <summary>
    /// SMTP authentication password (AES encrypted)
    /// </summary>
    public string SmtpPasswordEncrypted { get; set; } = string.Empty;

    /// <summary>
    /// From email address (e.g., noreply@promptvault.com)
    /// </summary>
    public string FromAddress { get; set; } = string.Empty;

    /// <summary>
    /// From display name (e.g., "PromptVault")
    /// </summary>
    public string FromName { get; set; } = string.Empty;

    /// <summary>
    /// Enable SSL/TLS encryption (SMTPS on port 465)
    /// </summary>
    public bool EnableSsl { get; set; } = true;

    /// <summary>
    /// Enable STARTTLS encryption (typically on port 587)
    /// </summary>
    public bool EnableTls { get; set; } = true;

    /// <summary>
    /// When this configuration was first created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When this configuration was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User ID of the admin who last updated this configuration
    /// </summary>
    public string UpdatedByUserId { get; set; } = string.Empty;
}