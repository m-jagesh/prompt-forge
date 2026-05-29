using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

public class PowerUserConfiguration : IEntityTypeConfiguration<PowerUser>
{
    public void Configure(EntityTypeBuilder<PowerUser> builder)
    {
        builder.ToTable("power_users");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.UserId)
            .IsRequired()
            .HasMaxLength(450)
            .HasColumnName("user_id");

        builder.Property(e => e.Tier)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>()
            .HasColumnName("tier");

        builder.Property(e => e.ContributionScore)
            .HasColumnName("contribution_score");

        builder.Property(e => e.PromptsCreated)
            .HasColumnName("prompts_created");

        builder.Property(e => e.VotesReceived)
            .HasColumnName("votes_received");

        builder.Property(e => e.CommentsMade)
            .HasColumnName("comments_made");

        builder.Property(e => e.Badges)
            .HasColumnType("text")
            .HasColumnName("badges");

        builder.Property(e => e.Achievements)
            .HasColumnType("text")
            .HasColumnName("achievements");

        builder.Property(e => e.RecognizedAt)
            .IsRequired()
            .HasColumnName("recognized_at");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(e => e.UserId)
            .IsUnique()
            .HasDatabaseName("ix_power_users_user_id");

        builder.HasIndex(e => e.Tier)
            .HasDatabaseName("ix_power_users_tier");

        builder.HasIndex(e => e.ContributionScore)
            .IsDescending()
            .HasDatabaseName("ix_power_users_contribution_score");
    }
}
