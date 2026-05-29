using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Ratings;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Rating aggregate
/// </summary>
public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("Ratings");

        // Primary key
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasConversion(new RatingIdConverter())
            .ValueGeneratedNever();

        // Value objects
        builder.Property(r => r.PromptId)
            .HasConversion(new PromptIdConverter())
            .IsRequired();

        builder.Property(r => r.RatingValue)
            .IsRequired();

        builder.Property(r => r.UserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        // Indexes
        builder.HasIndex(r => r.PromptId)
            .HasDatabaseName("IX_Ratings_PromptId");

        builder.HasIndex(r => r.UserId)
            .HasDatabaseName("IX_Ratings_UserId");

        // Unique constraint: one rating per user per prompt
        builder.HasIndex(r => new { r.PromptId, r.UserId })
            .IsUnique()
            .HasDatabaseName("IX_Ratings_PromptId_UserId_Unique");
    }
}
