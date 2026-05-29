using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for SecurityEvent
/// FEATURE_027: Security Enhancements - Authentication Improvements
/// </summary>
public class SecurityEventConfiguration : IEntityTypeConfiguration<SecurityEvent>
{
    public void Configure(EntityTypeBuilder<SecurityEvent> builder)
    {
        // Table name
        builder.ToTable("security_events");

        // Primary key
        builder.HasKey(se => se.Id);
        builder.Property(se => se.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        // Properties
        builder.Property(se => se.EventType)
            .HasColumnName("event_type")
            .IsRequired();

        builder.Property(se => se.UserId)
            .HasColumnName("user_id")
            .HasMaxLength(450);

        builder.Property(se => se.IpAddress)
            .HasColumnName("ip_address")
            .HasMaxLength(45);

        builder.Property(se => se.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(500);

        builder.Property(se => se.Details)
            .HasColumnName("details")
            .HasColumnType("TEXT");

        builder.Property(se => se.IsSuspicious)
            .HasColumnName("is_suspicious")
            .HasDefaultValue(false);

        builder.Property(se => se.Severity)
            .HasColumnName("severity")
            .IsRequired();

        builder.Property(se => se.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(se => se.UserId)
            .HasDatabaseName("ix_security_events_user_id");

        builder.HasIndex(se => se.EventType)
            .HasDatabaseName("ix_security_events_event_type");

        builder.HasIndex(se => se.CreatedAt)
            .HasDatabaseName("ix_security_events_created_at");

        builder.HasIndex(se => se.IsSuspicious)
            .HasDatabaseName("ix_security_events_is_suspicious")
            .HasFilter("is_suspicious = 1");

        builder.HasIndex(se => new { se.UserId, se.EventType, se.CreatedAt })
            .HasDatabaseName("ix_security_events_user_event_time");

        // Navigation
        builder.HasOne(se => se.User)
            .WithMany()
            .HasForeignKey(se => se.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
