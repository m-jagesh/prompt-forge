using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for the ActivityFeed aggregate.
/// FEATURE_026: Activity feed for followed users.
/// </summary>
public sealed class ActivityFeedConfiguration : IEntityTypeConfiguration<ActivityFeed>
{
    public void Configure(EntityTypeBuilder<ActivityFeed> builder)
    {
        // Table mapping
        builder.ToTable("ActivityFeed");

        // Primary key
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasConversion(
                id => id.Value,
                value => ActivityFeedId.Create(value))
            .HasColumnName("Id")
            .IsRequired();

        // User ID (who performed the activity)
        builder.Property(a => a.UserId)
            .HasColumnName("UserId")
            .HasMaxLength(450)
            .IsRequired();

        // Activity type (enum stored as string)
        builder.Property(a => a.ActivityType)
            .HasColumnName("ActivityType")
            .HasMaxLength(50)
            .HasConversion<string>()
            .IsRequired();

        // Target information
        builder.Property(a => a.TargetType)
            .HasColumnName("TargetType")
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(a => a.TargetId)
            .HasColumnName("TargetId")
            .HasMaxLength(450)
            .IsRequired(false);

        // JSON content/metadata
        builder.Property(a => a.Content)
            .HasColumnName("Content")
            .HasColumnType("text")
            .IsRequired(false);

        // Timestamps
        builder.Property(a => a.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        // Ignore inherited properties
        builder.Ignore(a => a.UpdatedAt);
        builder.Ignore(a => a.DomainEvents);

        // Indexes for efficient queries
        
        // Index for fetching user's activity
        builder.HasIndex(a => a.UserId)
            .HasDatabaseName("IX_ActivityFeed_UserId");

        // Index for feed queries (CreatedAt DESC)
        builder.HasIndex(a => a.CreatedAt)
            .HasDatabaseName("IX_ActivityFeed_CreatedAt");

        // Composite index for user + time range queries
        builder.HasIndex(a => new { a.UserId, a.CreatedAt })
            .HasDatabaseName("IX_ActivityFeed_UserId_CreatedAt");

        // Index for activity type filtering
        builder.HasIndex(a => a.ActivityType)
            .HasDatabaseName("IX_ActivityFeed_ActivityType");

        // Index for target lookups
        builder.HasIndex(a => new { a.TargetType, a.TargetId })
            .HasDatabaseName("IX_ActivityFeed_TargetType_TargetId");
    }
}
