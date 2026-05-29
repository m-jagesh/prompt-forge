using System.Text.Json;
using PromptVault.Api.Infrastructure.Metrics;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Api.Infrastructure.AuditLogger;

public class AuditLogger : IAuditLogger
{
    private readonly PromptVaultDbContext _db;
    private readonly ILogger<AuditLogger> _logger;
    private readonly IMetricsRegistry _metricsRegistry;

    public AuditLogger(
        PromptVaultDbContext db,
        ILogger<AuditLogger> logger,
        IMetricsRegistry metricsRegistry
    )
    {
        _db = db;
        _logger = logger;
        _metricsRegistry = metricsRegistry;
    }

    public async Task LogAsync(
        string eventType,
        string? userId = null,
        Guid? sessionId = null,
        Guid? promptId = null,
        object? metadata = null,
        string? ipAddress = null,
        CancellationToken ct = default
    )
    {
        try
        {
            var entity = new AuditEvent
            {
                Id = Guid.NewGuid(),
                EventType = eventType,
                EntityType = "Audit", // Generic audit event
                EntityId = promptId ?? Guid.Empty,
                UserId = userId,
                SessionId = sessionId,
                PromptId = promptId,
                Metadata = metadata != null ? JsonSerializer.Serialize(metadata) : null,
                IpAddress = ipAddress,
                OccurredAt = DateTime.UtcNow,
            };
            _db.AuditEvents.Add(entity);
            await _db.SaveChangesAsync(ct);

            // Metric: Audit capture success
            _metricsRegistry.IncrementAuditCaptureCounter("success");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist audit event {EventType}", eventType);

            // Metric: Audit capture failure
            _metricsRegistry.IncrementAuditCaptureCounter("failure");
        }
    }

    public async Task LogContentCreationBlockedAsync(
        string userId,
        string role,
        string action,
        string? ipAddress = null,
        CancellationToken ct = default
    )
    {
        var metadata = new
        {
            Role = role,
            Action = action,
            Reason = $"{role} role is not allowed to create content per VERSION_1_3.md policy"
        };

        await LogAsync(
            eventType: "ContentCreationBlocked",
            userId: userId,
            sessionId: null,
            promptId: null,
            metadata: metadata,
            ipAddress: ipAddress,
            ct: ct
        );
    }
}
