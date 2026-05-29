using System.ComponentModel.DataAnnotations;

namespace PromptVault.Contracts.Ratings.Requests;

/// <summary>
/// Request DTO for submitting a rating (1-5 stars)
/// </summary>
public class RatingRequest
{
    /// <summary>
    /// Star rating (1-5)
    /// </summary>
    [Required(ErrorMessage = "Rating value is required")]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int RatingValue { get; set; }
}
