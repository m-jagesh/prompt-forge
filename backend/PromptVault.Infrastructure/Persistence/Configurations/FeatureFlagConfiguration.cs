using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for FeatureFlag entity
/// </summary>
public class FeatureFlagConfiguration : IEntityTypeConfiguration<FeatureFlag>
{
    public void Configure(EntityTypeBuilder<FeatureFlag> builder)
    {
        // Table name
        builder.ToTable("feature_flags");

        // Primary key
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(f => f.Key)
            .HasColumnName("key")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.IsEnabled)
            .HasColumnName("is_enabled")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(f => f.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(f => f.Description)
            .HasColumnName("description")
            .HasColumnType("text");

        builder.Property(f => f.UpdatedAt)
            .HasColumnName("updated_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(f => f.UpdatedBy)
            .HasColumnName("updated_by")
            .HasMaxLength(450);

        // Indexes
        builder.HasIndex(f => f.Key)
            .IsUnique()
            .HasDatabaseName("ix_feature_flags_key");

        builder.HasIndex(f => f.IsEnabled)
            .HasDatabaseName("ix_feature_flags_is_enabled");

        builder.HasIndex(f => f.UpdatedAt)
            .HasDatabaseName("ix_feature_flags_updated_at");

        // Relationships
        builder.HasOne(f => f.UpdatedByUser)
            .WithMany()
            .HasForeignKey(f => f.UpdatedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
