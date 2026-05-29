using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for RatingId to Guid.
/// Converts the strongly-typed RatingId value object to/from a Guid primitive for database storage.
/// </summary>
public sealed class RatingIdConverter : ValueConverter<RatingId, Guid>
{
    public RatingIdConverter()
        : base(
            ratingId => (Guid)ratingId,
            guid => RatingId.Create(guid))
    {
    }
}
