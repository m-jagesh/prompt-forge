using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for the Comment aggregate root.
/// Maps the domain aggregate to the database schema.
/// </summary>
public sealed class CommentConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        // Table mapping
        builder.ToTable("Comments");

        // Primary key - CommentId value object
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id)
            .HasConversion(new CommentIdConverter())
            .HasColumnName("Id")
            .IsRequired();

        // PromptId value object (foreign key)
        builder.Property(c => c.PromptId)
            .HasConversion(new PromptIdConverter())
            .HasColumnName("PromptId")
            .IsRequired();

        // Comment text
        builder.Property(c => c.CommentText)
            .HasColumnName("CommentText")
            .HasMaxLength(5000)
            .IsRequired();

        // Author information (authenticated users only)
        builder.Property(c => c.AuthorUserId)
            .HasColumnName("AuthorUserId")
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(c => c.AuthorName)
            .HasColumnName("AuthorName")
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(c => c.AuthorEmail)
            .HasColumnName("AuthorEmail")
            .HasMaxLength(255)
            .IsRequired(false);

        // Visibility and moderation
        builder.Property(c => c.IsHidden)
            .HasColumnName("IsHidden")
            .IsRequired();

        builder.Property(c => c.ModerationReason)
            .HasColumnName("ModerationReason")
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(c => c.ModeratedByUserId)
            .HasColumnName("ModeratedByUserId")
            .HasMaxLength(450)
            .IsRequired(false);

        builder.Property(c => c.ModeratedAt)
            .HasColumnName("ModeratedAt")
            .IsRequired(false);

        // Deletion (soft delete)
        builder.Property(c => c.IsDeleted)
            .HasColumnName("IsDeleted")
            .IsRequired();

        builder.Property(c => c.DeletedAt)
            .HasColumnName("DeletedAt")
            .IsRequired(false);

        // Reaction counts (denormalized for performance)
        builder.Property(c => c.LikeCount)
            .HasColumnName("LikeCount")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(c => c.HelpfulCount)
            .HasColumnName("HelpfulCount")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(c => c.InsightfulCount)
            .HasColumnName("InsightfulCount")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(c => c.FunnyCount)
            .HasColumnName("FunnyCount")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(c => c.CelebrateCount)
            .HasColumnName("CelebrateCount")
            .HasDefaultValue(0)
            .IsRequired();

        // TotalReactionCount is a calculated property - ignore it
        builder.Ignore(c => c.TotalReactionCount);

        // FEATURE_026: User mentions (stored as JSON)
        builder.Property(c => c.Mentions)
            .HasColumnName("Mentions")
            .HasColumnType("jsonb") // PostgreSQL jsonb, or "nvarchar(max)" for SQL Server
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                v => System.Text.Json.JsonSerializer.Deserialize<List<UserMention>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<UserMention>()
            )
            .IsRequired(false);

        builder.Property(c => c.Mentions)
            .Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<IReadOnlyList<UserMention>>(
                (c1, c2) => c1!.SequenceEqual(c2!),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList()));

        // Timestamps (from AggregateRoot)
        builder.Property(c => c.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("UpdatedAt")
            .IsRequired(false);

        // Ignore domain events collection (not persisted)
        builder.Ignore(c => c.DomainEvents);

        // Indexes for common queries

        // Index for retrieving comments by prompt
        builder.HasIndex(c => c.PromptId)
            .HasDatabaseName("IX_Comments_PromptId");

        // Composite index for prompt + created date (most common query pattern)
        builder.HasIndex(c => new { c.PromptId, c.CreatedAt })
            .HasDatabaseName("IX_Comments_PromptId_CreatedAt");

        // Index for author user (find comments by authenticated user)
        builder.HasIndex(c => c.AuthorUserId)
            .HasDatabaseName("IX_Comments_AuthorUserId");

        // Index for moderation queries
        builder.HasIndex(c => c.IsHidden)
            .HasDatabaseName("IX_Comments_IsHidden");

        // Index for soft delete queries
        builder.HasIndex(c => c.IsDeleted)
            .HasDatabaseName("IX_Comments_IsDeleted");

        // Note: Relationships to Prompt are configured in the PromptConfiguration
        // to avoid circular dependencies
    }
}
