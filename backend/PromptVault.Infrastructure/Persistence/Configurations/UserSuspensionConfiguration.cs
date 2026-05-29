using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Moderation;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserSuspension aggregate
/// </summary>
public class UserSuspensionConfiguration : IEntityTypeConfiguration<UserSuspension>
{
    public void Configure(EntityTypeBuilder<UserSuspension> builder)
    {
        builder.ToTable("UserSuspensions");

        // Primary key
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasConversion(new SuspensionIdConverter())
            .ValueGeneratedNever();

        // Properties
        builder.Property(s => s.UserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(s => s.SuspendedByUserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(s => s.Reason)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(s => s.Notes)
            .HasMaxLength(2000);

        builder.Property(s => s.SuspendedAt)
            .IsRequired();

        builder.Property(s => s.ExpiresAt);

        builder.Property(s => s.UnsuspendedAt);

        builder.Property(s => s.UnsuspendedByUserId)
            .HasMaxLength(450);

        builder.Property(s => s.IsActive)
            .IsRequired();

        // Indexes
        builder.HasIndex(s => s.UserId)
            .HasDatabaseName("IX_UserSuspensions_UserId");

        builder.HasIndex(s => new { s.UserId, s.IsActive })
            .HasDatabaseName("IX_UserSuspensions_UserId_IsActive");

        builder.HasIndex(s => s.ExpiresAt)
            .HasDatabaseName("IX_UserSuspensions_ExpiresAt");

        builder.HasIndex(s => s.SuspendedAt)
            .HasDatabaseName("IX_UserSuspensions_SuspendedAt");
    }
}
