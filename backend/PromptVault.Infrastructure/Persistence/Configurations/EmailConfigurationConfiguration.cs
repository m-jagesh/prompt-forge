using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Entities.Configuration;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for EmailConfiguration entity
/// Enforces singleton pattern with unique index
/// </summary>
public class EmailConfigurationConfiguration : IEntityTypeConfiguration<EmailConfiguration>
{
    public void Configure(EntityTypeBuilder<EmailConfiguration> builder)
    {
        builder.ToTable("EmailConfiguration");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.SmtpHost)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.SmtpPort)
            .IsRequired();

        builder.Property(e => e.SmtpUsername)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.SmtpPasswordEncrypted)
            .IsRequired();

        builder.Property(e => e.FromAddress)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.FromName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(e => e.EnableSsl)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.EnableTls)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        // Singleton pattern: Only one configuration should exist
        // Create unique index on Id to ensure single row
        builder.HasIndex(e => e.Id)
            .IsUnique()
            .HasDatabaseName("IX_EmailConfiguration_Singleton");
    }
}