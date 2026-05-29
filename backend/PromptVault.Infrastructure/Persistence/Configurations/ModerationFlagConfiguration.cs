using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for ModerationFlag aggregate
/// </summary>
public class ModerationFlagConfiguration : IEntityTypeConfiguration<ModerationFlag>
{
    public void Configure(EntityTypeBuilder<ModerationFlag> builder)
    {
        builder.ToTable("ModerationFlags");

        // Primary key
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasConversion(new ModerationFlagIdConverter())
            .ValueGeneratedNever();

        // Properties
        builder.Property(f => f.TargetType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(f => f.TargetId)
            .IsRequired();

        builder.Property(f => f.ReportedByUserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(f => f.Reason)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(f => f.Details)
            .HasMaxLength(2000);

        builder.Property(f => f.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(f => f.ReviewedByUserId)
            .HasMaxLength(450);

        builder.Property(f => f.ReviewedAt);

        builder.Property(f => f.ResolutionNotes)
            .HasMaxLength(2000);

        builder.Property(f => f.CreatedAt)
            .IsRequired();

        builder.Property(f => f.Version)
            .IsConcurrencyToken();

        // Indexes
        builder.HasIndex(f => new { f.TargetType, f.TargetId })
            .HasDatabaseName("IX_ModerationFlags_TargetType_TargetId");

        builder.HasIndex(f => f.Status)
            .HasDatabaseName("IX_ModerationFlags_Status");

        builder.HasIndex(f => f.ReportedByUserId)
            .HasDatabaseName("IX_ModerationFlags_ReportedByUserId");

        builder.HasIndex(f => f.CreatedAt)
            .HasDatabaseName("IX_ModerationFlags_CreatedAt");

        // Moderator analytics indexes for performance optimization
        builder.HasIndex(f => f.ReviewedByUserId)
            .HasDatabaseName("IX_ModerationFlags_ReviewedByUserId");

        builder.HasIndex(f => f.ReviewedAt)
            .HasDatabaseName("IX_ModerationFlags_ReviewedAt");

        builder.HasIndex(f => new { f.ReviewedByUserId, f.ReviewedAt })
            .HasDatabaseName("IX_ModerationFlags_ReviewedByUserId_ReviewedAt");

        // Unique constraint: one flag per user per content
        builder.HasIndex(f => new { f.TargetType, f.TargetId, f.ReportedByUserId })
            .IsUnique()
            .HasDatabaseName("IX_ModerationFlags_TargetType_TargetId_ReportedByUserId_Unique");
    }
}
