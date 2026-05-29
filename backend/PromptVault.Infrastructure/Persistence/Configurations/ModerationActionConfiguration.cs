using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for ModerationAction entity.
/// Infrastructure entity for moderation history and audit trails.
/// </summary>
public class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        builder.ToTable("ModerationActions");

        builder.HasKey(ma => ma.Id);

        builder.Property(ma => ma.ActionType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(ma => ma.TargetType)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(ma => ma.TargetId)
            .IsRequired()
            .HasMaxLength(450); // Match GUID string length

        builder.Property(ma => ma.TargetTitle)
            .HasMaxLength(500);

        builder.Property(ma => ma.PerformedByUserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(ma => ma.PerformedAt)
            .IsRequired();

        builder.Property(ma => ma.Reason)
            .HasMaxLength(2000);

        // Foreign key relationship
        builder.HasOne(ma => ma.PerformedByUser)
            .WithMany()
            .HasForeignKey(ma => ma.PerformedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes for performance
        builder.HasIndex(ma => ma.PerformedByUserId)
            .HasDatabaseName("IX_ModerationActions_PerformedByUserId");

        builder.HasIndex(ma => ma.PerformedAt)
            .HasDatabaseName("IX_ModerationActions_PerformedAt")
            .IsDescending();

        builder.HasIndex(ma => new { ma.PerformedByUserId, ma.PerformedAt })
            .HasDatabaseName("IX_ModerationActions_User_Date")
            .IsDescending(false, true);

        builder.HasIndex(ma => ma.ActionType)
            .HasDatabaseName("IX_ModerationActions_ActionType");

        builder.HasIndex(ma => new { ma.TargetType, ma.TargetId })
            .HasDatabaseName("IX_ModerationActions_Target");
    }
}
