using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for PromptTypeConfig entity.
/// </summary>
public class PromptTypeConfigConfiguration : IEntityTypeConfiguration<PromptTypeConfig>
{
    public void Configure(EntityTypeBuilder<PromptTypeConfig> builder)
    {
        builder.ToTable("prompt_types_config");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .IsRequired();

        // Name - unique, required
        builder.Property(e => e.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(e => e.Name)
            .IsUnique()
            .HasDatabaseName("IX_PromptTypesConfig_Name");

        // DisplayName - required
        builder.Property(e => e.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        // IconEmoji - nullable
        builder.Property(e => e.IconEmoji)
            .HasMaxLength(10)
            .IsRequired(false);

        // IsActive - required, default true
        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(e => e.IsActive)
            .HasDatabaseName("IX_PromptTypesConfig_IsActive");

        // SortOrder - required
        builder.Property(e => e.SortOrder)
            .IsRequired();

        builder.HasIndex(e => e.SortOrder)
            .HasDatabaseName("IX_PromptTypesConfig_SortOrder");

        // Timestamps
        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        // Composite index for common queries (active items sorted by order)
        builder.HasIndex(e => new { e.IsActive, e.SortOrder })
            .HasDatabaseName("IX_PromptTypesConfig_ActiveSortOrder");
    }
}
