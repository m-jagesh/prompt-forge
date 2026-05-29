using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Badge aggregate.
/// FEATURE_026: Public user profiles - Badges table configuration.
/// </summary>
public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.ToTable("Badges");

        // Primary key
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasConversion(
                id => id.Value,
                value => new BadgeId(value))
            .ValueGeneratedNever();

        // Name
        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(b => b.Name)
            .IsUnique()
            .HasDatabaseName("IX_Badges_Name");

        // Description
        builder.Property(b => b.Description)
            .IsRequired()
            .HasMaxLength(500);

        // IconName
        builder.Property(b => b.IconName)
            .IsRequired()
            .HasMaxLength(100);

        // Criteria (stored as JSON or text)
        builder.Property(b => b.Criteria)
            .IsRequired()
            .HasMaxLength(1000);

        // Category (enum stored as string)
        builder.Property(b => b.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasIndex(b => b.Category)
            .HasDatabaseName("IX_Badges_Category");

        // Points
        builder.Property(b => b.Points)
            .IsRequired()
            .HasDefaultValue(0);

        // IsActive
        builder.Property(b => b.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(b => b.IsActive)
            .HasDatabaseName("IX_Badges_IsActive");

        // DisplayOrder
        builder.Property(b => b.DisplayOrder)
            .IsRequired()
            .HasDefaultValue(0);

        // Timestamps
        builder.Property(b => b.CreatedAt)
            .IsRequired();

        // Badge doesn't use UpdatedAt (badges are mostly static)
        builder.Ignore(b => b.UpdatedAt);

        // Ignore domain events
        builder.Ignore(b => b.DomainEvents);
    }
}
