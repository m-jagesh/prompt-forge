using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for CommentId to Guid.
/// Converts the strongly-typed CommentId value object to/from a Guid primitive for database storage.
/// </summary>
public sealed class CommentIdConverter : ValueConverter<CommentId, Guid>
{
    public CommentIdConverter()
        : base(
            commentId => (Guid)commentId,
            guid => CommentId.Create(guid))
    {
    }
}
