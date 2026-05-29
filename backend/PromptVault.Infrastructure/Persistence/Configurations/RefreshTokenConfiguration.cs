using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace PromptVault.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core entity configuration for RefreshToken entity
/// </summary>
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        // Table name
        builder.ToTable("refresh_tokens");

        // Primary key
        builder.HasKey(rt => rt.Id);
        builder.Property(rt => rt.Id).HasColumnName("id").ValueGeneratedOnAdd();

        // Properties
        builder.Property(rt => rt.UserId).HasColumnName("user_id").IsRequired();

        builder.Property(rt => rt.TokenHash)
            .HasColumnName("token_hash")
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(rt => rt.ExpiresAt).HasColumnName("expires_at").IsRequired();

        builder.Property(rt => rt.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(rt => rt.CreatedByIp).HasColumnName("created_by_ip").HasMaxLength(45);

        builder.Property(rt => rt.RevokedAt).HasColumnName("revoked_at");

        builder.Property(rt => rt.RevokedByIp).HasColumnName("revoked_by_ip").HasMaxLength(45);

        builder.Property(rt => rt.ReplacedByTokenHash)
            .HasColumnName("replaced_by_token_hash")
            .HasMaxLength(256);

        builder.Property(rt => rt.RevokedReason).HasColumnName("revoked_reason").HasMaxLength(200);

        // Indexes
        builder.HasIndex(rt => rt.TokenHash).HasDatabaseName("ix_refresh_tokens_token_hash").IsUnique();
        builder.HasIndex(rt => rt.UserId).HasDatabaseName("ix_refresh_tokens_user_id");
        builder.HasIndex(rt => rt.ExpiresAt).HasDatabaseName("ix_refresh_tokens_expires_at");

        // Note: Foreign key to User removed - Auth0 users are stored in separate Users table
        // The UserId is just a string reference, not enforced by FK constraint
        builder.Ignore(rt => rt.User);
    }
}
