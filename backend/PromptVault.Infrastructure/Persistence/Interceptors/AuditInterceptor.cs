using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PromptVault.Domain.Common;

namespace PromptVault.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Interceptor that automatically sets CreatedAt and UpdatedAt timestamps on aggregate roots.
/// Excludes counter/metadata properties that should not trigger UpdatedAt modifications.
/// Applies to all aggregates (Prompt, Comment, Rating, etc.).
/// </summary>
public sealed class AuditInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            UpdateTimestamps(eventData.Context);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            UpdateTimestamps(eventData.Context);
        }

        return base.SavingChanges(eventData, result);
    }

    private static void UpdateTimestamps(DbContext context)
    {
        var entries = context.ChangeTracker.Entries<IAggregateRoot>();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                // Set CreatedAt for new entities
                var createdAtProperty = entry.Property("CreatedAt");
                if (createdAtProperty.CurrentValue is DateTime currentCreatedAt &&
                    currentCreatedAt == default)
                {
                    createdAtProperty.CurrentValue = DateTime.UtcNow;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                // Check if only counter/metadata properties have changed
                // These should NOT trigger UpdatedAt modification
                if (ShouldUpdateTimestamp(entry))
                {
                    // Set UpdatedAt for modified entities
                    var updatedAtProperty = entry.Property("UpdatedAt");
                    if (updatedAtProperty.CurrentValue is null or DateTime)
                    {
                        updatedAtProperty.CurrentValue = DateTime.UtcNow;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Determines if a modified entity should have its UpdatedAt timestamp updated.
    /// Counter/metadata properties should NOT trigger UpdatedAt changes across all aggregates.
    /// </summary>
    /// <remarks>
    /// Excluded properties:
    /// - Prompt: ViewCount, CopyCount, CommentCount, AverageRating, RatingCount
    /// - Comment: LikeCount, HelpfulCount, InsightfulCount, FunnyCount, CelebrateCount
    /// - All: UpdatedAt (prevents infinite loop)
    /// </remarks>
    private static bool ShouldUpdateTimestamp(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry)
    {
        // Properties that should NOT trigger UpdatedAt when modified
        // Using case-insensitive comparison for robustness
        var excludedProperties = new[]
        {
            // Prompt aggregate counters
            "ViewCount",        // Incremented on every prompt view
            "CopyCount",        // Incremented when prompt is copied
            "CommentCount",     // Incremented when comment is added
            "AverageRating",    // Updated when ratings change
            "RatingCount",      // Incremented when rating is added
            
            // Comment aggregate reaction counters
            "LikeCount",        // Incremented when Like reaction is added
            "HelpfulCount",     // Incremented when Helpful reaction is added
            "InsightfulCount",  // Incremented when Insightful reaction is added
            "FunnyCount",       // Incremented when Funny reaction is added
            "CelebrateCount",   // Incremented when Celebrate reaction is added
            
            // Infrastructure
            "UpdatedAt"         // Prevent infinite loop
        };

        // Get all modified properties
        var modifiedProperties = entry.Properties
            .Where(p => p.IsModified)
            .Select(p => p.Metadata.Name)
            .ToList();

        // If no properties are modified, don't update timestamp
        if (modifiedProperties.Count == 0)
        {
            return false;
        }

        // If ONLY excluded properties are modified, don't update timestamp
        // Use case-insensitive comparison
        var nonExcludedModifications = modifiedProperties
            .Where(prop => !excludedProperties.Contains(prop, StringComparer.OrdinalIgnoreCase))
            .ToList();

        return nonExcludedModifications.Count > 0;
    }
}
