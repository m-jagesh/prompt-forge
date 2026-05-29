using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserSettings aggregate.
/// FEATURE_026: Public user profiles - User settings table configuration.
/// </summary>
public class UserSettingsConfiguration : IEntityTypeConfiguration<UserSettings>
{
    public void Configure(EntityTypeBuilder<UserSettings> builder)
    {
        builder.ToTable("UserSettings");

        // Primary key
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id)
            .HasConversion(
                id => id.Value,
                value => new UserSettingsId(value))
            .ValueGeneratedNever();

        // UserId with index
        builder.Property(s => s.UserId)
            .IsRequired()
            .HasMaxLength(450); // Match ASP.NET Identity UserId

        builder.HasIndex(s => s.UserId)
            .IsUnique()
            .HasDatabaseName("IX_UserSettings_UserId");

        // Privacy settings
        builder.Property(s => s.ShowEmail)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(s => s.ShowActivity)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.ShowStats)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.AllowFollowers)
            .IsRequired()
            .HasDefaultValue(true);

        // Notification preferences
        builder.Property(s => s.EmailOnCommentReply)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.EmailOnMention)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.EmailOnNewFollower)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(s => s.EmailOnPromptUpdate)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(s => s.InAppNotifications)
            .IsRequired()
            .HasDefaultValue(true);

        // Display settings
        builder.Property(s => s.Theme)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("system");

        // Timestamps
        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .IsRequired();
    }
}
