namespace PromptVault.Application.Exceptions;

/// <summary>
/// Exception thrown when an email fails to send.
/// </summary>
public class EmailSendException : Exception
{
    /// <summary>
    /// Gets the email address that failed to send.
    /// </summary>
    public string? RecipientEmail { get; }

    /// <summary>
    /// Gets the SMTP status code if available.
    /// </summary>
    public int? SmtpStatusCode { get; }

    /// <summary>
    /// Initializes a new instance of EmailSendException.
    /// </summary>
    public EmailSendException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of EmailSendException with an inner exception.
    /// </summary>
    public EmailSendException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of EmailSendException with recipient and SMTP details.
    /// </summary>
    public EmailSendException(string message, string recipientEmail, int? smtpStatusCode = null, Exception? innerException = null)
        : base(message, innerException)
    {
        RecipientEmail = recipientEmail;
        SmtpStatusCode = smtpStatusCode;
    }
}
