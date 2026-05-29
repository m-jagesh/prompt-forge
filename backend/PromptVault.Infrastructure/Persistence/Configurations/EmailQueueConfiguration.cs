using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for EmailQueue entity.
/// </summary>
public class EmailQueueConfiguration : IEntityTypeConfiguration<EmailQueue>
{
    public void Configure(EntityTypeBuilder<EmailQueue> builder)
    {
        builder.ToTable("EmailQueue");

        // Primary key
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .HasMaxLength(50)
            .IsRequired();

        // User reference (nullable for anonymous)
        builder.Property(e => e.RecipientUserId)
            .HasMaxLength(450); // Matches AspNetUsers.Id

        // Email address
        builder.Property(e => e.RecipientEmail)
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(e => e.RecipientEmail)
            .HasDatabaseName("IX_EmailQueue_RecipientEmail");

        // Subject and body
        builder.Property(e => e.Subject)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(e => e.BodyHtml)
            .IsRequired();

        builder.Property(e => e.BodyText);

        // Template information
        builder.Property(e => e.TemplateName)
            .HasMaxLength(100);

        builder.Property(e => e.TemplateData);

        // Priority and status
        builder.Property(e => e.Priority)
            .HasDefaultValue(0);

        builder.Property(e => e.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(e => e.Status)
            .HasDatabaseName("IX_EmailQueue_Status");

        // Scheduling
        builder.Property(e => e.ScheduledFor);

        builder.HasIndex(e => e.ScheduledFor)
            .HasDatabaseName("IX_EmailQueue_ScheduledFor");

        // Retry tracking
        builder.Property(e => e.RetryCount)
            .HasDefaultValue(0);

        builder.Property(e => e.LastErrorMessage);

        // Timestamps
        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasIndex(e => e.CreatedAt)
            .HasDatabaseName("IX_EmailQueue_CreatedAt");

        builder.Property(e => e.ProcessedAt);

        // Composite index for efficient queue processing
        builder.HasIndex(e => new { e.Status, e.RetryCount, e.Priority, e.CreatedAt })
            .HasDatabaseName("IX_EmailQueue_Processing");
    }
}
