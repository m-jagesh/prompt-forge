using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace PromptVault.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Interface to avoid circular dependencies when calling metrics from Infrastructure layer
/// </summary>
public interface IVersionMetrics
{
    void IncrementVersionOperations(string action);
}

/// <summary>
/// EF Core SaveChanges interceptor that automatically creates PromptVersion snapshots
/// whenever a Prompt entity is updated with actual content changes.
/// Migrated from Data.Interceptors (Phase 3 cleanup).
/// </summary>
public class PromptVersionInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<PromptVersionInterceptor> _logger;
    private readonly IVersionMetrics? _metrics;

    public PromptVersionInterceptor(
        ILogger<PromptVersionInterceptor> logger,
        IVersionMetrics? metrics = null
    )
    {
        _logger = logger;
        _metrics = metrics;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result
    )
    {
        if (eventData.Context == null)
            return base.SavingChanges(eventData, result);

        CreateVersionSnapshots(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        if (eventData.Context == null)
            return await base.SavingChangesAsync(eventData, result, cancellationToken);

        CreateVersionSnapshots(eventData.Context);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void CreateVersionSnapshots(DbContext context)
    {
        // Find all modified Prompt entities (from Domain aggregates)
        var modifiedPrompts = context
            .ChangeTracker.Entries<Domain.Aggregates.Prompts.Prompt>()
            .Where(e => e.State == EntityState.Modified)
            .ToList();

        foreach (var entry in modifiedPrompts)
        {
            var currentPrompt = entry.Entity;
            var originalValues = entry.OriginalValues;

            // Detect content changes (non-whitespace modifications to tracked fields)
            var changedFields = new List<string>();

            // Note: Accessing value objects requires special handling
            if (HasPropertyChanged(entry, "Title"))
                changedFields.Add("Title");

            if (HasPropertyChanged(entry, "Description"))
                changedFields.Add("Description");

            if (HasPropertyChanged(entry, "PromptText"))
                changedFields.Add("PromptText");

            // SPEC-029: Track content format changes
            if (HasPropertyChanged(entry, "ContentFormat"))
                changedFields.Add("ContentFormat");

            // Check owned entity properties (Metadata)
            // These are stored as columns but accessed through Metadata property
            if (HasOwnedPropertyChanged(entry, "Metadata", "TargetModels"))
                changedFields.Add("TargetModels");

            if (HasOwnedPropertyChanged(entry, "Metadata", "Languages"))
                changedFields.Add("Languages");

            if (HasOwnedPropertyChanged(entry, "Metadata", "PromptType"))
                changedFields.Add("PromptType");

            if (HasOwnedPropertyChanged(entry, "Metadata", "UseCaseTags"))
                changedFields.Add("UseCaseTags");

            // Only create version if there are actual content changes
            if (changedFields.Count == 0)
                continue;

            // Generate next version number
            var nextVersionNumber = GetNextVersionNumber(context, currentPrompt.Id.Value);

            // Create version snapshot with ORIGINAL values (before update)
            var version = new PromptVersion
            {
                Id = Guid.NewGuid(),
                PromptId = currentPrompt.Id.Value,
                VersionNumber = nextVersionNumber,
                Title = originalValues.GetValue<Domain.ValueObjects.Title>("Title")?.Value ?? string.Empty,
                Description = originalValues.GetValue<Domain.ValueObjects.Description>("Description")?.Value,
                PromptText = originalValues.GetValue<Domain.ValueObjects.PromptText>("PromptText")?.Value ?? string.Empty,
                ContentFormat = originalValues.GetValue<Domain.Enums.ContentFormat>("ContentFormat").ToString(),
                TargetModels = JsonSerializer.Serialize(currentPrompt.Metadata.TargetModels ?? Array.Empty<string>()),
                Languages = JsonSerializer.Serialize(currentPrompt.Metadata.Languages ?? Array.Empty<string>()),
                PromptType = currentPrompt.Metadata.PromptType,
                UseCaseTags = JsonSerializer.Serialize(currentPrompt.Metadata.UseCaseTags ?? Array.Empty<string>()),
                ChangedBySessionId = null, // No longer tracking session-based changes
                CreatedAt = DateTime.UtcNow,
                ArchivedAt = null,
            };

            context.Set<PromptVersion>().Add(version);

            // Increment metrics
            _metrics?.IncrementVersionOperations("created");

            // Structured logging
            _logger.LogInformation(
                "Version snapshot created: {Event} | PromptId={PromptId} | VersionNumber={VersionNumber} | SessionId={SessionId} | ChangedFields={ChangedFields}",
                "PromptVersionCreated",
                currentPrompt.Id.Value,
                nextVersionNumber,
                version.ChangedBySessionId,
                JsonSerializer.Serialize(changedFields)
            );

            // Check if archival is needed (50-version limit)
            ArchiveOldVersionsIfNeeded(context, currentPrompt.Id.Value);
        }
    }

    /// <summary>
    /// Checks if a property has been modified
    /// </summary>
    private bool HasPropertyChanged(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, string propertyName)
    {
        var property = entry.Property(propertyName);
        return property.IsModified;
    }

    /// <summary>
    /// Checks if a property within an owned entity has been modified
    /// </summary>
    private bool HasOwnedPropertyChanged(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry, string ownedNavigationName, string propertyName)
    {
        try
        {
            var ownedEntry = entry.Reference(ownedNavigationName);
            if (ownedEntry?.TargetEntry == null)
                return false;

            var property = ownedEntry.TargetEntry.Property(propertyName);
            return property.IsModified;
        }
        catch
        {
            // If we can't access the property, assume it hasn't changed
            return false;
        }
    }

    /// <summary>
    /// Generates the next version number for a prompt by querying max version_number + 1.
    /// </summary>
    private int GetNextVersionNumber(DbContext context, Guid promptId)
    {
        var maxVersion = context
            .Set<PromptVersion>()
            .Where(v => v.PromptId == promptId)
            .Select(v => (int?)v.VersionNumber)
            .Max();

        return (maxVersion ?? 0) + 1;
    }

    /// <summary>
    /// Soft-deletes (archives) oldest versions beyond the 50-version retention limit.
    /// </summary>
    private void ArchiveOldVersionsIfNeeded(DbContext context, Guid promptId)
    {
        var activeVersionCount = context
            .Set<PromptVersion>()
            .Count(v => v.PromptId == promptId && v.ArchivedAt == null);

        if (activeVersionCount > 50)
        {
            var versionsToArchive = context
                .Set<PromptVersion>()
                .Where(v => v.PromptId == promptId && v.ArchivedAt == null)
                .OrderBy(v => v.CreatedAt)
                .Take(activeVersionCount - 50)
                .ToList();

            var now = DateTime.UtcNow;
            foreach (var version in versionsToArchive)
            {
                version.ArchivedAt = now;
            }

            _logger.LogInformation(
                "Archived {Count} old versions for PromptId={PromptId}",
                versionsToArchive.Count,
                promptId
            );
        }
    }
}
