using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Comments;
using PromptVault.Domain.ValueObjects;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for the Reaction entity.
/// </summary>
public sealed class ReactionConfiguration : IEntityTypeConfiguration<Reaction>
{
    public void Configure(EntityTypeBuilder<Reaction> builder)
    {
        // Table mapping
        builder.ToTable("Reactions");

        // Primary key
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id)
            .HasColumnName("Id")
            .IsRequired();

        // CommentId value object (foreign key)
        builder.Property(r => r.CommentId)
            .HasConversion(new CommentIdConverter())
            .HasColumnName("CommentId")
            .IsRequired();

        // Reaction type (stored as integer enum)
        builder.Property(r => r.ReactionType)
            .HasColumnName("ReactionType")
            .HasConversion<int>()
            .IsRequired();

        // Reactor information (authenticated users only)
        builder.Property(r => r.ReactorUserId)
            .HasColumnName("ReactorUserId")
            .HasMaxLength(450)
            .IsRequired();

        // Timestamp
        builder.Property(r => r.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        // Relationship to Comment
        builder.HasOne(r => r.Comment)
            .WithMany()
            .HasForeignKey(r => r.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for efficient queries

        // Index for retrieving reactions by comment
        builder.HasIndex(r => r.CommentId)
            .HasDatabaseName("IX_Reactions_CommentId");

        // Index for finding user's reaction (authenticated users)
        builder.HasIndex(r => new { r.CommentId, r.ReactorUserId })
            .HasDatabaseName("IX_Reactions_CommentId_ReactorUserId");

        // Index for reaction type queries/analytics
        builder.HasIndex(r => r.ReactionType)
            .HasDatabaseName("IX_Reactions_ReactionType");

        // Composite index for preventing duplicate reactions
        builder.HasIndex(r => new { r.CommentId, r.ReactorUserId, r.ReactionType })
            .IsUnique()
            .HasDatabaseName("IX_Reactions_Unique_Reaction");
    }
}
