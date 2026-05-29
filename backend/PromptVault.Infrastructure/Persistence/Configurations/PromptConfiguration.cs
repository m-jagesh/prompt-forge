using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Prompts;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for the Prompt aggregate root.
/// Maps the domain aggregate to the database schema, including owned value objects.
/// </summary>
public sealed class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        // Table mapping
        builder.ToTable("Prompts");

        // Primary key - PromptId value object
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .HasConversion(new PromptIdConverter())
            .HasColumnName("Id")
            .IsRequired();

        // Title value object
        builder.Property(p => p.Title)
            .HasConversion(new TitleConverter())
            .HasColumnName("Title")
            .HasMaxLength(200)
            .IsRequired();

        // PromptText value object
        builder.Property(p => p.PromptText)
            .HasConversion(new PromptTextConverter())
            .HasColumnName("PromptText")
            .IsRequired();

        // Description value object
        builder.Property(p => p.Description)
            .HasConversion(new DescriptionConverter())
            .HasColumnName("Description")
            .HasMaxLength(1000)
            .IsRequired(false);

        // Engagement metrics
        builder.Property(p => p.ViewCount)
            .HasColumnName("ViewCount")
            .IsRequired();

        builder.Property(p => p.CopyCount)
            .HasColumnName("CopyCount")
            .IsRequired();

        builder.Property(p => p.CommentCount)
            .HasColumnName("CommentCount")
            .IsRequired();

        builder.Property(p => p.AverageRating)
            .HasColumnName("AverageRating")
            .HasPrecision(4, 2)
            .IsRequired(false);

        builder.Property(p => p.RatingCount)
            .HasColumnName("RatingCount")
            .IsRequired();

        // Owner email (separate from PromptOwnership value object)
        builder.Property(p => p.OwnerEmail)
            .HasColumnName("OwnerEmail")
            .HasMaxLength(256)
            .IsRequired(false);

        // Content format (SPEC-029: Rich Text & Markdown Support)
        builder.Property(p => p.ContentFormat)
            .HasColumnName("ContentFormat")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue(Domain.Enums.ContentFormat.PlainText);

        // Timestamps (from AggregateRoot)
        builder.Property(p => p.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .HasColumnName("UpdatedAt")
            .IsRequired(false);

        // Owned entity: PromptMetadata
        builder.OwnsOne(p => p.Metadata, metadata =>
        {
            metadata.Property(m => m.PromptType)
                .HasColumnName("PromptType")
                .HasMaxLength(100)
                .IsRequired(false);

            // Store arrays as JSON or delimited strings
            metadata.Property(m => m.TargetModels)
                .HasColumnName("TargetModels")
                .HasConversion(
                    v => string.Join(",", v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly())
                .IsRequired(false);

            metadata.Property(m => m.Languages)
                .HasColumnName("Languages")
                .HasConversion(
                    v => string.Join(",", v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly())
                .IsRequired(false);

            metadata.Property(m => m.UseCaseTags)
                .HasColumnName("UseCaseTags")
                .HasConversion(
                    v => string.Join(",", v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList().AsReadOnly())
                .IsRequired();
        });

        // Owned entity: PromptOwnership
        builder.OwnsOne(p => p.Ownership, ownership =>
        {
            ownership.Property(o => o.OwnerUserId)
                .HasColumnName("OwnerUserId")
                .HasMaxLength(450)
                .IsRequired(false);

            ownership.Property(o => o.OwnerName)
                .HasColumnName("OwnerName")
                .HasMaxLength(100)
                .IsRequired(false);

            // IsClaimed and IsAnonymous are calculated properties
            ownership.Ignore(o => o.IsClaimed);
            ownership.Ignore(o => o.IsAnonymous);

            // CS-41244: Index for profile recent comments query
            ownership.HasIndex(o => o.OwnerUserId)
                .HasDatabaseName("IX_Prompts_OwnerUserId");
        });

        // Owned entity: ModerationInfo
        builder.OwnsOne(p => p.ModerationInfo, moderation =>
        {
            moderation.Property(m => m.IsHidden)
                .HasColumnName("IsHidden")
                .IsRequired();

            moderation.Property(m => m.ModerationReason)
                .HasColumnName("ModerationReason")
                .HasMaxLength(1000)
                .IsRequired(false);

            moderation.Property(m => m.ModeratedByUserId)
                .HasColumnName("ModeratedByUserId")
                .HasMaxLength(450)
                .IsRequired(false);

            moderation.Property(m => m.ModeratedAt)
                .HasColumnName("ModeratedAt")
                .IsRequired(false);
        });

        // Ignore domain events collection (not persisted)
        builder.Ignore(p => p.DomainEvents);

        // PERF-002: Performance indexes for common queries

        // Temporal index for sorting by newest/oldest
        builder.HasIndex(p => p.CreatedAt)
            .HasDatabaseName("IX_Prompts_CreatedAt");

        // Text search index
        builder.HasIndex(p => p.Title)
            .HasDatabaseName("IX_Prompts_Title");

        // Sorting performance indexes
        builder.HasIndex(p => p.ViewCount)
            .IsDescending()
            .HasDatabaseName("IX_Prompts_ViewCount");

        builder.HasIndex(p => p.CopyCount)
            .IsDescending()
            .HasDatabaseName("IX_Prompts_CopyCount");

        builder.HasIndex(p => p.CommentCount)
            .IsDescending()
            .HasDatabaseName("IX_Prompts_CommentCount");

        builder.HasIndex(p => p.AverageRating)
            .IsDescending()
            .HasDatabaseName("IX_Prompts_AverageRating");

        builder.HasIndex(p => p.RatingCount)
            .IsDescending()
            .HasDatabaseName("IX_Prompts_RatingCount");

        // Note: Relationships (Comments, Votes, Ratings, etc.) are configured
        // in their respective entity configurations to avoid circular dependencies
    }
}
