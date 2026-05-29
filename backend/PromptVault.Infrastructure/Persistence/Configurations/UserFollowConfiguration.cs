using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserFollow aggregate.
/// FEATURE_026: Public user profiles - User follow relationships table configuration.
/// </summary>
public class UserFollowConfiguration : IEntityTypeConfiguration<UserFollow>
{
    public void Configure(EntityTypeBuilder<UserFollow> builder)
    {
        builder.ToTable("UserFollows");

        // Primary key
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id)
            .HasConversion(
                id => id.Value,
                value => new UserFollowId(value))
            .ValueGeneratedNever();

        // FollowerId
        builder.Property(f => f.FollowerId)
            .IsRequired()
            .HasMaxLength(450); // Match ASP.NET Identity UserId

        // FollowingId
        builder.Property(f => f.FollowingId)
            .IsRequired()
            .HasMaxLength(450); // Match ASP.NET Identity UserId

        // Composite index for efficient queries
        builder.HasIndex(f => new { f.FollowerId, f.FollowingId })
            .IsUnique()
            .HasDatabaseName("IX_UserFollows_FollowerId_FollowingId");

        // Index for reverse lookup (who is following this user)
        builder.HasIndex(f => f.FollowingId)
            .HasDatabaseName("IX_UserFollows_FollowingId");

        // Timestamp
        builder.Property(f => f.CreatedAt)
            .IsRequired();
    }
}
