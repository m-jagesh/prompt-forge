using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Infrastructure.Persistence.Converters;

/// <summary>
/// EF Core value converter for Rating to int.
/// Converts the Rating value object to/from an int primitive for database storage.
/// </summary>
public sealed class RatingConverter : ValueConverter<Rating, int>
{
    public RatingConverter()
        : base(
            rating => rating.Value,
            value => Rating.Create(value))
    {
    }
}
