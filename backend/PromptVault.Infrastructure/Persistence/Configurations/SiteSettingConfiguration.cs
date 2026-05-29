using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for SiteSetting entity
/// </summary>
public class SiteSettingConfiguration : IEntityTypeConfiguration<SiteSetting>
{
    public void Configure(EntityTypeBuilder<SiteSetting> builder)
    {
        // Table name
        builder.ToTable("site_settings");

        // Primary key
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(s => s.Key)
            .HasColumnName("key")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Value)
            .HasColumnName("value")
            .IsRequired()
            .HasColumnType("text");

        builder.Property(s => s.ValueType)
            .HasColumnName("value_type")
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("string");

        builder.Property(s => s.Category)
            .HasColumnName("category")
            .IsRequired()
            .HasMaxLength(100)
            .HasDefaultValue("general");

        builder.Property(s => s.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(s => s.IsPublic)
            .HasColumnName("is_public")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.IsSensitive)
            .HasColumnName("is_sensitive")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(s => s.UpdatedBy)
            .HasColumnName("updated_by")
            .HasMaxLength(450);

        // Indexes
        builder.HasIndex(s => s.Key)
            .IsUnique()
            .HasDatabaseName("ix_site_settings_key");

        builder.HasIndex(s => s.Category)
            .HasDatabaseName("ix_site_settings_category");

        builder.HasIndex(s => s.UpdatedAt)
            .HasDatabaseName("ix_site_settings_updated_at");

        // Relationships
        builder.HasOne(s => s.UpdatedByUser)
            .WithMany()
            .HasForeignKey(s => s.UpdatedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
