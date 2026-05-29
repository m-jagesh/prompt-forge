using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates;

namespace PromptVault.Infrastructure.Persistence.Configurations;

public class UserCohortConfiguration : IEntityTypeConfiguration<UserCohort>
{
    public void Configure(EntityTypeBuilder<UserCohort> builder)
    {
        builder.ToTable("user_cohorts");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");

        builder.Property(e => e.CohortIdentifier)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnName("cohort_identifier");

        builder.Property(e => e.CohortStartDate)
            .IsRequired()
            .HasColumnName("cohort_start_date");

        builder.Property(e => e.TotalUsers)
            .HasColumnName("total_users");

        builder.Property(e => e.RetentionDay1)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("retention_day_1");

        builder.Property(e => e.RetentionWeek1)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("retention_week_1");

        builder.Property(e => e.RetentionMonth1)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("retention_month_1");

        builder.Property(e => e.RetentionMonth3)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("retention_month_3");

        builder.Property(e => e.RetentionMonth6)
            .HasColumnType("decimal(5,2)")
            .HasColumnName("retention_month_6");

        builder.Property(e => e.CreatedAt)
            .IsRequired()
            .HasColumnName("created_at");

        builder.Property(e => e.UpdatedAt)
            .IsRequired()
            .HasColumnName("updated_at");

        // Indexes
        builder.HasIndex(e => e.CohortIdentifier)
            .IsUnique()
            .HasDatabaseName("ix_user_cohorts_identifier");

        builder.HasIndex(e => e.CohortStartDate)
            .HasDatabaseName("ix_user_cohorts_start_date");
    }
}
