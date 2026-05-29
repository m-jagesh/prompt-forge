using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for NotificationPreferences entity.
/// </summary>
public class NotificationPreferencesConfiguration : IEntityTypeConfiguration<NotificationPreferences>
{
    public void Configure(EntityTypeBuilder<NotificationPreferences> builder)
    {
        builder.ToTable("NotificationPreferences");

        // Primary key
        builder.HasKey(np => np.UserId);

        // Properties
        builder.Property(np => np.UserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(np => np.CommentsEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(np => np.CommentsFrequency)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Immediate");

        builder.Property(np => np.VotesEnabled)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(np => np.VotesFrequency)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Daily");

        builder.Property(np => np.ModerationEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(np => np.ModerationFrequency)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Immediate");

        builder.Property(np => np.DigestsEnabled)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(np => np.DigestsFrequency)
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("Weekly");

        builder.Property(np => np.SystemEnabled)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(np => np.UnsubscribedAll)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(np => np.Version)
            .IsRequired()
            .HasDefaultValue(0)
            .IsConcurrencyToken();

        builder.Property(np => np.UpdatedAt)
            .IsRequired();

        // Foreign key relationship to AspNetUsers
        builder.HasOne<Persistence.ApplicationUser>()
            .WithOne()
            .HasForeignKey<NotificationPreferences>(np => np.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // No additional indexes needed - queries always by UserId (primary key)
    }
}
