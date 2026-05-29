using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities;

namespace PromptVault.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(u => u.Auth0SubjectId)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.Auth0SubjectId)
            .IsUnique();

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.Email);

        builder.Property(u => u.DisplayName)
            .IsRequired()
            .HasMaxLength(256);

        // AUTH_MIGRATION Phase 3+: Username fields for backward compatibility
        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(u => u.UserName);

        builder.Property(u => u.NormalizedUserName)
            .HasMaxLength(256);

        builder.HasIndex(u => u.NormalizedUserName);

        // FEATURE_026: Public profile fields
        builder.Property(u => u.Bio)
            .HasMaxLength(500);

        builder.Property(u => u.IsPublic)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.ReputationScore)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.LastActiveAt);

        builder.Property(u => u.LastFeedReadAt);

        // FEATURE_023: Email notification fields
        builder.Property(u => u.EmailBounceCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.EmailDisabled)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.LastEmailSentAt);

        builder.Property(u => u.Roles)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue("User");

        // CS-41237: Admin-only local login support
        builder.Property(u => u.PasswordHash)
            .HasMaxLength(500);

        builder.Property(u => u.CreatedAt)
            .IsRequired();

        builder.Property(u => u.LastLoginAt);

        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // AUTH_MIGRATION: Account deletion fields
        builder.Property(u => u.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.DeletedAt);

        builder.Property(u => u.DeletionReason)
            .HasMaxLength(500);

        // AUTH_MIGRATION: Follow count fields (migrated from ApplicationUser)
        builder.Property(u => u.FollowerCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.FollowingCount)
            .IsRequired()
            .HasDefaultValue(0);

        // AUTH_MIGRATION Phase 2: Additional fields migrated from ApplicationUser
        builder.Property(u => u.AvatarUrl)
            .HasMaxLength(2048);

        builder.Property(u => u.IsSuspended)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(u => u.SuspensionCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(u => u.EmailVerifiedAt);

        builder.Property(u => u.EmailConfirmed)
            .IsRequired()
            .HasDefaultValue(true);
    }
}
