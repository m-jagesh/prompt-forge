using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptVault.Domain.Aggregates.Bookmarks;
using PromptVault.Infrastructure.Persistence.Converters;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core configuration for Bookmark aggregate
/// </summary>
public class BookmarkConfiguration : IEntityTypeConfiguration<Bookmark>
{
    public void Configure(EntityTypeBuilder<Bookmark> builder)
    {
        builder.ToTable("Bookmarks");

        // Primary key
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id)
            .HasConversion(new BookmarkIdConverter())
            .ValueGeneratedNever();

        // Value objects
        builder.Property(b => b.PromptId)
            .HasConversion(new PromptIdConverter())
            .IsRequired();

        builder.Property(b => b.UserId)
            .HasMaxLength(450)
            .IsRequired();

        builder.Property(b => b.CreatedAt)
            .IsRequired();

        builder.Property(b => b.Notes)
            .HasMaxLength(1000);

        // Indexes
        builder.HasIndex(b => b.UserId)
            .HasDatabaseName("IX_Bookmarks_UserId");

        builder.HasIndex(b => b.PromptId)
            .HasDatabaseName("IX_Bookmarks_PromptId");

        builder.HasIndex(b => b.CreatedAt)
            .HasDatabaseName("IX_Bookmarks_CreatedAt");

        // Unique constraint: one bookmark per user per prompt
        builder.HasIndex(b => new { b.UserId, b.PromptId })
            .IsUnique()
            .HasDatabaseName("IX_Bookmarks_UserId_PromptId_Unique");
    }
}
