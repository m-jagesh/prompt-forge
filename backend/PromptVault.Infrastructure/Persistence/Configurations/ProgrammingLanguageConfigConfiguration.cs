using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for ProgrammingLanguageConfig entity.
/// </summary>
public class ProgrammingLanguageConfigConfiguration : IEntityTypeConfiguration<ProgrammingLanguageConfig>
{
    public void Configure(EntityTypeBuilder<ProgrammingLanguageConfig> builder)
    {
        builder.ToTable("programming_languages_config");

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
            .HasDatabaseName("IX_ProgrammingLanguagesConfig_Name");

        // DisplayName - required
        builder.Property(e => e.DisplayName)
            .HasMaxLength(100)
            .IsRequired();

        // IsActive - required, default true
        builder.Property(e => e.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(e => e.IsActive)
            .HasDatabaseName("IX_ProgrammingLanguagesConfig_IsActive");

        // SortOrder - required
        builder.Property(e => e.SortOrder)
            .IsRequired();

        builder.HasIndex(e => e.SortOrder)
            .HasDatabaseName("IX_ProgrammingLanguagesConfig_SortOrder");

        // Timestamps
        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        // Composite index for common queries (active items sorted by order)
        builder.HasIndex(e => new { e.IsActive, e.SortOrder })
            .HasDatabaseName("IX_ProgrammingLanguagesConfig_ActiveSortOrder");
    }
}
