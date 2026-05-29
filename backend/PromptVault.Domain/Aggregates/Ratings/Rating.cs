using PromptVault.Domain.Common;
using PromptVault.Domain.Exceptions;
using PromptVault.Domain.ValueObjects;

namespace PromptVault.Domain.Aggregates.Ratings;

/// <summary>
/// Rating aggregate root - represents a user's star rating (1-5) on a prompt.
/// Business rules: One rating per user/session per prompt, rating value must be 1-5.
/// Phase 3: DDD Migration - Converting from anemic Data.Entities.Rating
/// </summary>
public sealed class Rating : AggregateRoot<RatingId>
{
    /// <summary>
    /// ID of the prompt being rated
    /// </summary>
    public PromptId PromptId { get; private set; }

    /// <summary>
    /// Rating value (1-5 stars)
    /// </summary>
    public int RatingValue { get; private set; }

    /// <summary>
    /// User ID of the rater (authenticated users only)
    /// </summary>
    public string UserId { get; private set; }

    /// <summary>
    /// EF Core constructor
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    private Rating() { }
#pragma warning restore CS8618

    /// <summary>
    /// Private constructor for domain logic
    /// </summary>
    private Rating(
        RatingId id,
        PromptId promptId,
        int ratingValue,
        string userId)
    {
        if (ratingValue < 1 || ratingValue > 5)
            throw new InvalidRatingException("Rating value must be between 1 and 5");

        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("User ID is required for ratings", nameof(userId));

        Id = id;
        PromptId = promptId;
        RatingValue = ratingValue;
        UserId = userId;
        // CreatedAt is automatically set by AuditInterceptor
    }

    /// <summary>
    /// Factory method: Submit a new rating (authenticated users only)
    /// </summary>
    public static Rating Submit(
        PromptId promptId,
        int ratingValue,
        string userId)
    {
        var rating = new Rating(
            RatingId.Create(Guid.NewGuid()),
            promptId,
            ratingValue,
            userId);

        rating.AddDomainEvent(new RatingSubmittedEvent(
            rating.Id,
            rating.PromptId,
            rating.RatingValue,
            rating.UserId));

        return rating;
    }

    /// <summary>
    /// Update the rating value
    /// </summary>
    public void Update(int newRatingValue)
    {
        if (newRatingValue < 1 || newRatingValue > 5)
            throw new InvalidRatingException("Rating value must be between 1 and 5");

        if (newRatingValue == RatingValue)
            return; // No change

        var oldValue = RatingValue;
        RatingValue = newRatingValue;
        MarkAsUpdated();

        AddDomainEvent(new RatingUpdatedEvent(
            Id,
            PromptId,
            oldValue,
            newRatingValue,
            UserId));
    }

    /// <summary>
    /// Check if this rating belongs to the given user
    /// </summary>
    public bool BelongsTo(string userId)
    {
        return UserId == userId;
    }
}
