using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for UserJourneyEvent entity
/// v1.5: User Journey Tracking (Nov 8, 2025)
/// </summary>
public class UserJourneyEventConfiguration : IEntityTypeConfiguration<UserJourneyEvent>
{
    public void Configure(EntityTypeBuilder<UserJourneyEvent> builder)
    {
        builder.ToTable("UserJourneyEvents");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.SessionId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.UserId)
            .HasMaxLength(450); // Match AspNetUsers Id length

        builder.Property(e => e.EventType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(e => e.PagePath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(e => e.Action)
            .HasMaxLength(100);

        builder.Property(e => e.Metadata)
            .HasColumnType("TEXT"); // JSON stored as text

        builder.Property(e => e.DurationMs)
            .IsRequired(false);

        builder.Property(e => e.ReferrerUrl)
            .HasMaxLength(500);

        builder.Property(e => e.Timestamp)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes for common queries
        builder.HasIndex(e => e.SessionId)
            .HasDatabaseName("IX_UserJourneyEvents_SessionId");

        builder.HasIndex(e => e.UserId)
            .HasDatabaseName("IX_UserJourneyEvents_UserId");

        builder.HasIndex(e => e.EventType)
            .HasDatabaseName("IX_UserJourneyEvents_EventType");

        builder.HasIndex(e => e.Timestamp)
            .HasDatabaseName("IX_UserJourneyEvents_Timestamp");

        builder.HasIndex(e => e.PagePath)
            .HasDatabaseName("IX_UserJourneyEvents_PagePath");

        // Foreign key to AspNetUsers (nullable)
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);
    }
}
