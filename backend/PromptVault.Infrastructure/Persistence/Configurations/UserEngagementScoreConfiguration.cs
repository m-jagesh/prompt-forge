using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

public class UserEngagementScoreConfiguration : IEntityTypeConfiguration<UserEngagementScore>
{
    public void Configure(EntityTypeBuilder<UserEngagementScore> builder)
    {
        builder.ToTable("user_engagement_scores");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.UserId)
            .IsRequired()
            .HasMaxLength(450)
            .HasColumnName("user_id");

        builder.Property(e => e.EngagementScore)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("engagement_score");

        builder.Property(e => e.ActivityLevel)
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>()
            .HasColumnName("activity_level");

        builder.Property(e => e.PromptsCount)
            .HasColumnName("prompts_count");

        builder.Property(e => e.CommentsCount)
            .HasColumnName("comments_count");

        builder.Property(e => e.VotesGivenCount)
            .HasColumnName("votes_given_count");

        builder.Property(e => e.BookmarksCount)
            .HasColumnName("bookmarks_count");

        builder.Property(e => e.DaysActive)
            .HasColumnName("days_active");

        builder.Property(e => e.CurrentStreak)
            .HasColumnName("current_streak");

        builder.Property(e => e.LastActivityDate)
            .HasColumnName("last_activity_date");

        builder.Property(e => e.CalculatedAt)
            .IsRequired()
            .HasColumnName("calculated_at");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(e => e.UserId)
            .IsUnique()
            .HasDatabaseName("ix_user_engagement_scores_user_id");

        builder.HasIndex(e => e.EngagementScore)
            .IsDescending()
            .HasDatabaseName("ix_user_engagement_scores_engagement_score");

        builder.HasIndex(e => e.ActivityLevel)
            .HasDatabaseName("ix_user_engagement_scores_activity_level");

        builder.HasIndex(e => e.LastActivityDate)
            .HasDatabaseName("ix_user_engagement_scores_last_activity");
    }
}
