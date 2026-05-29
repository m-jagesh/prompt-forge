using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for SecurityAlert entity
/// </summary>
public class SecurityAlertConfiguration : IEntityTypeConfiguration<SecurityAlert>
{
    public void Configure(EntityTypeBuilder<SecurityAlert> builder)
    {
        // Table name
        builder.ToTable("security_alerts");

        // Primary key
        builder.HasKey(sa => sa.Id);
        builder.Property(sa => sa.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(sa => sa.AlertType)
            .HasColumnName("alert_type")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(sa => sa.Severity)
            .HasColumnName("severity")
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Medium");

        builder.Property(sa => sa.Message)
            .HasColumnName("message")
            .IsRequired()
            .HasColumnType("text");

        builder.Property(sa => sa.IpAddress)
            .HasColumnName("ip_address")
            .HasMaxLength(100);

        builder.Property(sa => sa.UserId)
            .HasColumnName("user_id")
            .HasMaxLength(450);

        builder.Property(sa => sa.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(500);

        builder.Property(sa => sa.RequestPath)
            .HasColumnName("request_path")
            .HasMaxLength(500);

        builder.Property(sa => sa.Metadata)
            .HasColumnName("metadata")
            .HasColumnType("jsonb");

        builder.Property(sa => sa.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(sa => sa.IsReviewed)
            .HasColumnName("is_reviewed")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(sa => sa.ReviewedBy)
            .HasColumnName("reviewed_by")
            .HasMaxLength(450);

        builder.Property(sa => sa.ReviewedAt)
            .HasColumnName("reviewed_at");

        builder.Property(sa => sa.ReviewNotes)
            .HasColumnName("review_notes")
            .HasColumnType("text");

        // Indexes
        builder.HasIndex(sa => sa.AlertType)
            .HasDatabaseName("ix_security_alerts_alert_type");

        builder.HasIndex(sa => sa.Severity)
            .HasDatabaseName("ix_security_alerts_severity");

        builder.HasIndex(sa => sa.IpAddress)
            .HasDatabaseName("ix_security_alerts_ip_address");

        builder.HasIndex(sa => sa.UserId)
            .HasDatabaseName("ix_security_alerts_user_id");

        builder.HasIndex(sa => sa.CreatedAt)
            .HasDatabaseName("ix_security_alerts_created_at");

        builder.HasIndex(sa => sa.IsReviewed)
            .HasDatabaseName("ix_security_alerts_is_reviewed");

        // Relationships
        builder.HasOne(sa => sa.User)
            .WithMany()
            .HasForeignKey(sa => sa.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(sa => sa.ReviewedByUser)
            .WithMany()
            .HasForeignKey(sa => sa.ReviewedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
