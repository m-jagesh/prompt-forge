using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using PromptVault.Application.DTOs;
using PromptVault.Application.Exceptions;
using PromptVault.Application.Interfaces;

namespace PromptVault.Infrastructure.Email;

/// <summary>
/// SMTP email service implementation using MailKit.
/// Sends emails with retry logic and proper error handling.
/// Supports database configuration with fallback to appsettings.json.
/// </summary>
public class SmtpEmailService : IEmailService
{
    private readonly EmailConfiguration _defaultConfig;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(
        IOptions<EmailConfiguration> defaultConfig,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<SmtpEmailService> logger)
    {
        _defaultConfig = defaultConfig?.Value ?? throw new ArgumentNullException(nameof(defaultConfig));
        _serviceScopeFactory = serviceScopeFactory ?? throw new ArgumentNullException(nameof(serviceScopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _defaultConfig.Validate();
    }

    /// <summary>
    /// Gets the current email configuration from database or appsettings.json
    /// </summary>
    private async Task<EmailConfiguration> GetConfigurationAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var dbConfigRepository = scope.ServiceProvider.GetRequiredService<IEmailConfigurationRepository>();
            var encryptionService = scope.ServiceProvider.GetRequiredService<IDataEncryptionService>();

            var dbConfig = await dbConfigRepository.GetCurrentConfigurationAsync(cancellationToken);

            if (dbConfig != null)
            {
                _logger.LogDebug("Using email configuration from database");

                return new EmailConfiguration
                {
                    EnableSending = true,
                    SmtpHost = dbConfig.SmtpHost,
                    SmtpPort = dbConfig.SmtpPort,
                    UseSsl = dbConfig.EnableSsl || dbConfig.EnableTls, // Use either SSL or TLS
                    Username = dbConfig.SmtpUsername,
                    Password = encryptionService.Decrypt(dbConfig.SmtpPasswordEncrypted),
                    FromEmail = dbConfig.FromAddress,
                    FromName = dbConfig.FromName,
                    TimeoutSeconds = 30
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to load email configuration from database, falling back to appsettings.json");
        }

        _logger.LogDebug("Using email configuration from appsettings.json");
        return _defaultConfig;
    }

    /// <inheritdoc/>
    public async Task<bool> SendEmailAsync(object messageObj, CancellationToken cancellationToken = default)
    {
        var message = (EmailMessage)messageObj;
        var config = await GetConfigurationAsync(cancellationToken);

        if (!config.EnableSending)
        {
            _logger.LogInformation(
                "Email sending is disabled. Would have sent email to {Recipient} with subject: {Subject}",
                HashEmail(message.To),
                message.Subject);
            return true; // Simulate success when disabled
        }

        var attempt = 0;
        var maxAttempts = 3;

        while (attempt < maxAttempts)
        {
            attempt++;

            try
            {
                using var client = new SmtpClient();

                // Set timeout
                client.Timeout = config.TimeoutSeconds * 1000;

                // Connect to SMTP server
                await client.ConnectAsync(
                    config.SmtpHost,
                    config.SmtpPort,
                    config.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None,
                    cancellationToken);

                // Authenticate if credentials provided
                if (!string.IsNullOrWhiteSpace(config.Username) && !string.IsNullOrWhiteSpace(config.Password))
                {
                    await client.AuthenticateAsync(config.Username, config.Password, cancellationToken);
                }

                // Build the email message
                var mimeMessage = BuildMimeMessage(message, config);

                // Send the email
                var response = await client.SendAsync(mimeMessage, cancellationToken);

                _logger.LogInformation(
                    "Email sent successfully to {Recipient}. Subject: {Subject}, Template: {Template}, SMTP Response: {Response}",
                    HashEmail(message.To),
                    message.Subject,
                    message.TemplateName ?? "N/A",
                    response);

                await client.DisconnectAsync(true, cancellationToken);

                return true;
            }
            catch (SmtpCommandException ex)
            {
                // SMTP protocol error
                var statusCode = (int)ex.StatusCode;

                _logger.LogError(ex,
                    "SMTP command error sending email to {Recipient}. StatusCode: {StatusCode}, Attempt: {Attempt}/{MaxAttempts}",
                    HashEmail(message.To),
                    statusCode,
                    attempt,
                    maxAttempts);

                // Permanent failures (5xx) - don't retry
                if (statusCode >= 500 && statusCode < 600)
                {
                    throw new EmailSendException(
                        $"Permanent SMTP failure: {ex.Message}",
                        message.To,
                        statusCode,
                        ex);
                }

                // Temporary failures (4xx) - retry
                if (attempt >= maxAttempts)
                {
                    throw new EmailSendException(
                        $"SMTP error after {maxAttempts} attempts: {ex.Message}",
                        message.To,
                        statusCode,
                        ex);
                }

                // Wait before retry (exponential backoff)
                var delaySeconds = Math.Pow(2, attempt);
                await Task.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken);
            }
            catch (SmtpProtocolException ex)
            {
                _logger.LogError(ex,
                    "SMTP protocol error sending email to {Recipient}. Attempt: {Attempt}/{MaxAttempts}",
                    HashEmail(message.To),
                    attempt,
                    maxAttempts);

                if (attempt >= maxAttempts)
                {
                    throw new EmailSendException(
                        $"SMTP protocol error after {maxAttempts} attempts: {ex.Message}",
                        message.To,
                        null,
                        ex);
                }

                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Unexpected error sending email to {Recipient}. Attempt: {Attempt}/{MaxAttempts}",
                    HashEmail(message.To),
                    attempt,
                    maxAttempts);

                if (attempt >= maxAttempts)
                {
                    throw new EmailSendException(
                        $"Unexpected error after {maxAttempts} attempts: {ex.Message}",
                        message.To,
                        null,
                        ex);
                }

                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt)), cancellationToken);
            }
        }

        return false;
    }

    /// <inheritdoc/>
    public Task QueueEmailAsync(object messageObj, CancellationToken cancellationToken = default)
    {
        var message = (EmailMessage)messageObj;

        // This method will be implemented by EmailQueueService
        // SmtpEmailService is only responsible for actual SMTP sending
        throw new NotImplementedException("QueueEmailAsync should be called on EmailQueueService, not SmtpEmailService.");
    }

    /// <inheritdoc/>
    public Task SendTemplatedEmailAsync(
        string templateName,
        object model,
        string recipient,
        string subject,
        CancellationToken cancellationToken = default)
    {
        // This method will be implemented by a higher-level service
        // SmtpEmailService is only responsible for actual SMTP sending
        throw new NotImplementedException("SendTemplatedEmailAsync should be called on a template-aware service.");
    }

    /// <inheritdoc/>
    public async Task SendTestEmailAsync(string recipient, CancellationToken cancellationToken = default)
    {
        var config = await GetConfigurationAsync(cancellationToken);

        var testMessage = new EmailMessage
        {
            To = recipient,
            Subject = "PromptVault Email Configuration Test",
            BodyHtml = @"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2 style='color: #2563eb;'>✅ Email Configuration Test Successful</h2>
                    <p>This is a test email from PromptVault to verify your email configuration.</p>
                    <p><strong>Configuration Details:</strong></p>
                    <ul>
                        <li>SMTP Host: " + config.SmtpHost + @"</li>
                        <li>SMTP Port: " + config.SmtpPort + @"</li>
                        <li>From Address: " + config.FromEmail + @"</li>
                    </ul>
                    <p>If you received this email, your email configuration is working correctly!</p>
                    <hr style='margin: 20px 0;'/>
                    <p style='color: #666; font-size: 0.9em;'>
                        Sent at " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + @" UTC
                    </p>
                </body>
                </html>",
            BodyText = $@"Email Configuration Test Successful

This is a test email from PromptVault to verify your email configuration.

Configuration Details:
- SMTP Host: {config.SmtpHost}
- SMTP Port: {config.SmtpPort}
- From Address: {config.FromEmail}

If you received this email, your email configuration is working correctly!

Sent at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC"
        };

        await SendEmailAsync(testMessage, cancellationToken);
    }

    /// <summary>
    /// Builds a MimeMessage from an EmailMessage.
    /// </summary>
    private MimeMessage BuildMimeMessage(EmailMessage message, EmailConfiguration config)
    {
        var mimeMessage = new MimeMessage();

        // From
        var fromAddress = string.IsNullOrWhiteSpace(message.FromAddress)
            ? config.FromEmail
            : message.FromAddress;
        var fromName = string.IsNullOrWhiteSpace(message.FromName)
            ? config.FromName
            : message.FromName;

        mimeMessage.From.Add(new MailboxAddress(fromName, fromAddress));

        // To
        mimeMessage.To.Add(MailboxAddress.Parse(message.To));

        // Subject
        mimeMessage.Subject = message.Subject;

        // Body
        var bodyBuilder = new BodyBuilder();

        if (!string.IsNullOrWhiteSpace(message.BodyHtml))
        {
            bodyBuilder.HtmlBody = message.BodyHtml;
        }

        if (!string.IsNullOrWhiteSpace(message.BodyText))
        {
            bodyBuilder.TextBody = message.BodyText;
        }

        mimeMessage.Body = bodyBuilder.ToMessageBody();

        // Priority
        if (message.IsHighPriority)
        {
            mimeMessage.Priority = MessagePriority.Urgent;
        }

        return mimeMessage;
    }

    /// <summary>
    /// Hashes an email address for logging (privacy protection).
    /// </summary>
    private static string HashEmail(string email)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(email));
        return Convert.ToHexString(hashBytes)[..16]; // First 16 chars
    }
}
