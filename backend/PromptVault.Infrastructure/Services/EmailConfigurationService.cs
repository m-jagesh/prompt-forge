using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.EmailSettings;
using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for managing email configuration with 5-minute cache and fallback to appsettings.json
/// </summary>
public class EmailConfigurationService : IEmailConfigurationService
{
    private readonly IEmailConfigurationRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;
    private readonly IDataEncryptionService _encryption;
    private readonly IEmailService _emailService;
    private const string CacheKey = "EmailConfiguration";
    private readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    public EmailConfigurationService(
        IEmailConfigurationRepository repository,
        IMemoryCache cache,
        IConfiguration configuration,
        IDataEncryptionService encryption,
        IEmailService emailService)
    {
        _repository = repository;
        _cache = cache;
        _configuration = configuration;
        _encryption = encryption;
        _emailService = emailService;
    }

    public async Task<EmailConfigurationResponse?> GetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        // Try cache first
        if (_cache.TryGetValue(CacheKey, out EmailConfigurationResponse? cached))
            return cached;

        // Try database
        var dbConfig = await _repository.GetCurrentConfigurationAsync(cancellationToken);
        if (dbConfig != null)
        {
            var dto = MapToResponse(dbConfig);
            _cache.Set(CacheKey, dto, CacheDuration);
            return dto;
        }

        // Fallback to appsettings.json
        return GetFromAppSettings();
    }

    public async Task<EmailConfigurationResponse> UpdateConfigurationAsync(
        UpdateEmailConfigurationRequest request,
        string userId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetCurrentConfigurationAsync(cancellationToken);

        var config = existing ?? new EmailConfiguration
        {
            CreatedAt = DateTime.UtcNow
        };

        config.SmtpHost = request.SmtpHost;
        config.SmtpPort = request.SmtpPort;
        config.SmtpUsername = request.SmtpUsername;

        // Only update password if provided
        if (!string.IsNullOrEmpty(request.SmtpPassword))
        {
            config.SmtpPasswordEncrypted = _encryption.Encrypt(request.SmtpPassword);
        }

        config.FromAddress = request.FromAddress;
        config.FromName = request.FromName;
        config.EnableSsl = request.EnableSsl;
        config.EnableTls = request.EnableTls;
        config.UpdatedAt = DateTime.UtcNow;
        config.UpdatedByUserId = userId;

        var saved = await _repository.SaveConfigurationAsync(config, cancellationToken);

        // Clear cache to force refresh
        ClearCache();

        return MapToResponse(saved);
    }

    public async Task<bool> TestConfigurationAsync(
        string testEmailAddress,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _emailService.SendTestEmailAsync(testEmailAddress, cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void ClearCache()
    {
        _cache.Remove(CacheKey);
    }

    private EmailConfigurationResponse MapToResponse(EmailConfiguration config)
    {
        return new EmailConfigurationResponse
        {
            Id = config.Id,
            SmtpHost = config.SmtpHost,
            SmtpPort = config.SmtpPort,
            SmtpUsername = config.SmtpUsername,
            HasPassword = !string.IsNullOrEmpty(config.SmtpPasswordEncrypted),
            FromAddress = config.FromAddress,
            FromName = config.FromName,
            EnableSsl = config.EnableSsl,
            EnableTls = config.EnableTls,
            UpdatedAt = config.UpdatedAt,
            UpdatedByUserEmail = "Admin User" // TODO: Resolve user email from UpdatedByUserId
        };
    }

    private EmailConfigurationResponse? GetFromAppSettings()
    {
        var host = _configuration["Email:SmtpHost"];
        var port = _configuration["Email:SmtpPort"];
        var username = _configuration["Email:Username"];
        var fromAddress = _configuration["Email:FromEmail"]; // Fixed: was FromAddress
        var fromName = _configuration["Email:FromName"];

        // Return null if essential settings are missing
        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(fromAddress))
            return null;

        return new EmailConfigurationResponse
        {
            Id = Guid.Empty,
            SmtpHost = host,
            SmtpPort = int.TryParse(port, out var p) ? p : 587,
            SmtpUsername = username ?? "",
            HasPassword = !string.IsNullOrEmpty(_configuration["Email:Password"]),
            FromAddress = fromAddress,
            FromName = fromName ?? "PromptVault",
            EnableSsl = bool.TryParse(_configuration["Email:UseSsl"], out var ssl) && ssl, // Fixed: was EnableSsl
            EnableTls = bool.TryParse(_configuration["Email:EnableTls"], out var tls) ? tls : true,
            UpdatedAt = DateTime.UtcNow,
            UpdatedByUserEmail = "System (appsettings.json)"
        };
    }
}
