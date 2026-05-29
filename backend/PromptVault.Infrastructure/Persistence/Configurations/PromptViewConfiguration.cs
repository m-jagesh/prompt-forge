using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for PromptView entity
/// </summary>
public class PromptViewConfiguration : IEntityTypeConfiguration<PromptView>
{
    public void Configure(EntityTypeBuilder<PromptView> builder)
    {
        // Table name
        builder.ToTable("prompt_views");

        // Primary key
        builder.HasKey(pv => pv.Id);
        builder.Property(pv => pv.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(pv => pv.PromptId).HasColumnName("prompt_id").IsRequired();

        builder.Property(pv => pv.SessionId).HasColumnName("session_id").IsRequired();

        builder.Property(pv => pv.IpAddress).HasColumnName("ip_address").HasMaxLength(45);

        builder.Property(pv => pv.UserAgent).HasColumnName("user_agent").HasMaxLength(500);

        builder.Property(pv => pv.ViewedAt)
            .HasColumnName("viewed_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // Unique constraint: one view per prompt per session
        builder.HasIndex(pv => new { pv.PromptId, pv.SessionId })
            .HasDatabaseName("ix_prompt_views_unique")
            .IsUnique();

        // Index for cleanup queries (find old views)
        builder.HasIndex(pv => pv.ViewedAt).HasDatabaseName("ix_prompt_views_viewed_at");

        // No Prompt navigation property - PromptView is a standalone infrastructure entity
    }
}
