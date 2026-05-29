using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for AuditEvent entity
/// </summary>
public class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
    public void Configure(EntityTypeBuilder<AuditEvent> builder)
    {
        // Table name
        builder.ToTable("audit_events");

        // Primary key
        builder.HasKey(ae => ae.Id);
        builder.Property(ae => ae.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(ae => ae.EventType)
            .HasColumnName("event_type")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ae => ae.EntityType)
            .HasColumnName("entity_type")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ae => ae.EntityId).HasColumnName("entity_id").IsRequired();

        builder.Property(ae => ae.UserId).HasColumnName("user_id");

        builder.Property(ae => ae.SessionId).HasColumnName("session_id");

        builder.Property(ae => ae.IpAddress).HasColumnName("ip_address").HasMaxLength(45);

        builder.Property(ae => ae.UserAgent).HasColumnName("user_agent").HasMaxLength(500);

        builder.Property(ae => ae.Metadata).HasColumnName("metadata").HasColumnType("jsonb");

        builder.Property(ae => ae.Timestamp)
            .HasColumnName("timestamp")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Indexes
        builder.HasIndex(ae => ae.EventType).HasDatabaseName("ix_audit_events_event_type");
        builder.HasIndex(ae => ae.EntityType).HasDatabaseName("ix_audit_events_entity_type");
        builder.HasIndex(ae => ae.EntityId).HasDatabaseName("ix_audit_events_entity_id");
        builder.HasIndex(ae => ae.UserId).HasDatabaseName("ix_audit_events_user_id");
        builder.HasIndex(ae => ae.Timestamp).HasDatabaseName("ix_audit_events_timestamp");

        // Relationships
        builder.HasOne(ae => ae.User)
            .WithMany()
            .HasForeignKey(ae => ae.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
