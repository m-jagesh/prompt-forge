using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for PasswordResetToken entity
/// </summary>
public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        // Table name
        builder.ToTable("password_reset_tokens");

        // Primary key
        builder.HasKey(prt => prt.Id);
        builder.Property(prt => prt.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(prt => prt.UserId).HasColumnName("user_id").IsRequired();

        builder.Property(prt => prt.Token)
            .HasColumnName("token")
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(prt => prt.ExpiresAt).HasColumnName("expires_at").IsRequired();

        builder.Property(prt => prt.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(prt => prt.IsUsed).HasColumnName("is_used").IsRequired();

        // Indexes
        builder.HasIndex(prt => prt.Token).HasDatabaseName("ix_password_reset_tokens_token").IsUnique();
        builder.HasIndex(prt => prt.UserId).HasDatabaseName("ix_password_reset_tokens_user_id");
        builder.HasIndex(prt => prt.ExpiresAt).HasDatabaseName("ix_password_reset_tokens_expires_at");

        // Relationships
        builder.HasOne(prt => prt.User)
            .WithMany()
            .HasForeignKey(prt => prt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
