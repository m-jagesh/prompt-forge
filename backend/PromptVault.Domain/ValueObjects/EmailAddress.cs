using PromptVault.Domain.Common;
using System.Net.Mail;

namespace PromptVault.Domain.ValueObjects;

/// <summary>
/// Value object representing a validated email address.
/// Ensures email addresses are valid according to RFC 5322 standard.
/// </summary>
public sealed class EmailAddress : ValueObject
{
    /// <summary>
    /// Gets the email address value.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private EmailAddress()
    {
        Value = string.Empty;
    }

    /// <summary>
    /// Creates a new EmailAddress value object.
    /// </summary>
    /// <param name="value">The email address string to validate and store.</param>
    /// <exception cref="ArgumentException">Thrown when the email address is invalid.</exception>
    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email address cannot be empty or whitespace.", nameof(value));

        if (!IsValidEmail(value))
            throw new ArgumentException($"Invalid email address format: {value}", nameof(value));

        // Store email in lowercase for case-insensitive comparisons
        Value = value.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Creates an EmailAddress from a string value.
    /// </summary>
    public static EmailAddress Create(string value) => new(value);

    /// <summary>
    /// Validates an email address using RFC 5322 standard via MailAddress.
    /// </summary>
    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            // MailAddress performs RFC 5322 validation
            var mailAddress = new MailAddress(email);
            
            // Ensure no newline characters (prevent email header injection)
            if (email.Contains('\n') || email.Contains('\r'))
                return false;

            // Ensure the parsed address matches the input (no display name tricks)
            return mailAddress.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Returns the email address string representation.
    /// </summary>
    public override string ToString() => Value;

    /// <summary>
    /// Implicit conversion to string for convenience.
    /// </summary>
    public static implicit operator string(EmailAddress emailAddress) => emailAddress.Value;

    /// <summary>
    /// Provides equality components for value object comparison.
    /// </summary>
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
