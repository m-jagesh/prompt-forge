using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for IpBlock entity
/// </summary>
public class IpBlockConfiguration : IEntityTypeConfiguration<IpBlock>
{
    public void Configure(EntityTypeBuilder<IpBlock> builder)
    {
        // Table name
        builder.ToTable("ip_blocks");

        // Primary key
        builder.HasKey(ib => ib.Id);
        builder.Property(ib => ib.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(ib => ib.IpAddress)
            .HasColumnName("ip_address")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(ib => ib.Reason)
            .HasColumnName("reason")
            .IsRequired()
            .HasColumnType("text");

        builder.Property(ib => ib.IsActive)
            .HasColumnName("is_active")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(ib => ib.BlockType)
            .HasColumnName("block_type")
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("Manual");

        builder.Property(ib => ib.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(ib => ib.ExpiresAt)
            .HasColumnName("expires_at");

        builder.Property(ib => ib.CreatedBy)
            .HasColumnName("created_by")
            .HasMaxLength(450);

        builder.Property(ib => ib.LastTriggeredAt)
            .HasColumnName("last_triggered_at");

        builder.Property(ib => ib.TriggerCount)
            .HasColumnName("trigger_count")
            .IsRequired()
            .HasDefaultValue(0);

        // Indexes
        builder.HasIndex(ib => ib.IpAddress)
            .HasDatabaseName("ix_ip_blocks_ip_address");

        builder.HasIndex(ib => ib.IsActive)
            .HasDatabaseName("ix_ip_blocks_is_active");

        builder.HasIndex(ib => ib.CreatedAt)
            .HasDatabaseName("ix_ip_blocks_created_at");

        builder.HasIndex(ib => ib.ExpiresAt)
            .HasDatabaseName("ix_ip_blocks_expires_at");

        // Relationships
        builder.HasOne(ib => ib.CreatedByUser)
            .WithMany()
            .HasForeignKey(ib => ib.CreatedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
