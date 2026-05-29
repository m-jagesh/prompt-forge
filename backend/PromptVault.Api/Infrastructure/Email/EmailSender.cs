namespace PromptVault.Api.Infrastructure.Email;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken ct = default
    )
    {
        // Stub: log only. Replace with real provider (SMTP/API) later.
        _logger.LogInformation(
            "[EmailStub] To={To} Subject={Subject} BodyLength={Length}",
            to,
            subject,
            htmlBody.Length
        );
        return Task.CompletedTask;
    }
}
