using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for EmailHistory entity.
/// </summary>
public class EmailHistoryConfiguration : IEntityTypeConfiguration<EmailHistory>
{
    public void Configure(EntityTypeBuilder<EmailHistory> builder)
    {
        builder.ToTable("EmailHistory");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasMaxLength(50)
            .IsRequired();

        // User reference (nullable for anonymous)
        builder.Property(e => e.RecipientUserId)
            .HasMaxLength(450); // Matches AspNetUsers.Id

        builder.HasIndex(e => e.RecipientUserId)
            .HasDatabaseName("IX_EmailHistory_RecipientUserId");

        // Email address
        builder.Property(e => e.RecipientEmail)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(e => e.RecipientEmail)
            .HasDatabaseName("IX_EmailHistory_RecipientEmail");

        // Subject and template
        builder.Property(e => e.Subject)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.TemplateName)
            .HasMaxLength(100);

        // Status and error tracking
        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(e => e.Status)
            .HasDatabaseName("IX_EmailHistory_Status");

        builder.Property(e => e.ErrorMessage);

        builder.Property(e => e.SmtpResponseCode);

        // Related entity tracking
        builder.Property(e => e.RelatedEntityType)
            .HasMaxLength(50);

        builder.Property(e => e.RelatedEntityId)
            .HasMaxLength(50);

        builder.HasIndex(e => new { e.RelatedEntityType, e.RelatedEntityId })
            .HasDatabaseName("IX_EmailHistory_RelatedEntity");

        // Timestamps
        builder.Property(e => e.SentAt)
            .IsRequired();

        builder.HasIndex(e => e.SentAt)
            .HasDatabaseName("IX_EmailHistory_SentAt");

        builder.Property(e => e.DeliveredAt);

        builder.Property(e => e.BouncedAt);

        // Composite index for analytics queries
        builder.HasIndex(e => new { e.Status, e.SentAt })
            .HasDatabaseName("IX_EmailHistory_StatusSentAt");

        // Index for bounce detection
        builder.HasIndex(e => new { e.RecipientEmail, e.Status })
            .HasDatabaseName("IX_EmailHistory_EmailStatus");
    }
}
