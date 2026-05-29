using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for PromptVersion entity
/// </summary>
public class PromptVersionConfiguration : IEntityTypeConfiguration<PromptVersion>
{
    public void Configure(EntityTypeBuilder<PromptVersion> builder)
    {
        // Table name
        builder.ToTable("prompt_versions");

        // Primary key
        builder.HasKey(pv => pv.Id);
        builder.Property(pv => pv.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(pv => pv.PromptId).HasColumnName("prompt_id").IsRequired();

        builder.Property(pv => pv.VersionNumber).HasColumnName("version_number").IsRequired();

        builder.Property(pv => pv.Title).HasColumnName("title").IsRequired().HasMaxLength(200);

        builder.Property(pv => pv.Description).HasColumnName("description").HasMaxLength(1000);

        builder.Property(pv => pv.PromptText)
            .HasColumnName("prompt_text")
            .IsRequired()
            .HasMaxLength(50000);

        // JSON columns for array data
        builder.Property(pv => pv.TargetModels)
            .HasColumnName("target_models")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(pv => pv.Languages)
            .HasColumnName("languages")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(pv => pv.PromptType).HasColumnName("prompt_type").HasMaxLength(50);

        builder.Property(pv => pv.UseCaseTags)
            .HasColumnName("use_case_tags")
            .HasColumnType("jsonb")
            .IsRequired();

        // SPEC-029: Content format tracking
        builder.Property(pv => pv.ContentFormat)
            .HasColumnName("content_format")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("PlainText");

        builder.Property(pv => pv.ChangedBySessionId).HasColumnName("changed_by_session_id");

        builder.Property(pv => pv.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(pv => pv.ArchivedAt).HasColumnName("archived_at");

        // Index for pagination (prompt_id, created_at DESC)
        builder.HasIndex(pv => new { pv.PromptId, pv.CreatedAt })
            .HasDatabaseName("idx_prompt_versions_prompt_id_created_at")
            .IsDescending(false, true);

        // Index for archival queries with filter
        builder.HasIndex(pv => new { pv.PromptId, pv.ArchivedAt })
            .HasDatabaseName("idx_prompt_versions_archived")
            .HasFilter("archived_at IS NULL");

        // Unique constraint on (PromptId, VersionNumber)
        builder.HasIndex(pv => new { pv.PromptId, pv.VersionNumber })
            .HasDatabaseName("uq_prompt_version")
            .IsUnique();

        // CHECK constraint for version_number > 0
        builder.ToTable(t =>
            t.HasCheckConstraint("ck_prompt_version_number_positive", "version_number > 0")
        );

        // No Prompt navigation property - PromptVersion is a standalone infrastructure entity
    }
}
