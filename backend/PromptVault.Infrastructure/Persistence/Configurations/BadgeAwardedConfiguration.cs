using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for BadgeAwarded aggregate.
/// FEATURE_026: Public user profiles - Badge awards junction table configuration.
/// </summary>
public class BadgeAwardedConfiguration : IEntityTypeConfiguration<BadgeAwarded>
{
    public void Configure(EntityTypeBuilder<BadgeAwarded> builder)
    {
        builder.ToTable("BadgeAwarded");

        // Primary key
        builder.HasKey(ba => ba.Id);
        builder.Property(ba => ba.Id)
            .HasConversion(
                id => id.Value,
                value => new BadgeAwardedId(value))
            .ValueGeneratedNever();

        // UserId
        builder.Property(ba => ba.UserId)
            .IsRequired()
            .HasMaxLength(450); // Match ASP.NET Identity UserId

        // BadgeId with conversion
        builder.Property(ba => ba.BadgeId)
            .IsRequired()
            .HasConversion(
                id => id.Value,
                value => new BadgeId(value));

        // Composite index for efficient queries
        builder.HasIndex(ba => new { ba.UserId, ba.BadgeId })
            .IsUnique()
            .HasDatabaseName("IX_BadgeAwarded_UserId_BadgeId");

        // Index for badge lookup
        builder.HasIndex(ba => ba.BadgeId)
            .HasDatabaseName("IX_BadgeAwarded_BadgeId");

        // Index for recent awards (used in profile page)
        builder.HasIndex(ba => new { ba.UserId, ba.AwardedAt })
            .HasDatabaseName("IX_BadgeAwarded_UserId_AwardedAt");

        // Timestamp
        builder.Property(ba => ba.AwardedAt)
            .IsRequired();
    }
}
