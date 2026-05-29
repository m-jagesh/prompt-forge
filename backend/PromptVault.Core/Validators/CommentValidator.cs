using FluentValidation;
using PromptVault.Domain.Aggregates.Comments;

namespace PromptVault.Core.Validators;

/// <summary>
/// FluentValidation validator for Comment aggregate
/// Enforces business rules for comment content
/// </summary>
public class CommentValidator : AbstractValidator<Comment>
{
    public CommentValidator()
    {
        // Content validation
        RuleFor(c => c.CommentText)
            .NotEmpty()
            .WithMessage("Comment content is required")
            .MinimumLength(1)
            .WithMessage("Comment must have at least 1 character")
            .MaximumLength(2000)
            .WithMessage("Comment cannot exceed 2,000 characters");

        // Author name validation
        RuleFor(c => c.AuthorName)
            .NotEmpty()
            .WithMessage("Author name is required")
            .MaximumLength(100)
            .WithMessage("Author name cannot exceed 100 characters");

        // Prompt ID validation (must be valid GUID)
        RuleFor(c => c.PromptId)
            .NotEmpty()
            .WithMessage("Prompt ID is required");

        // Timestamps validation
        RuleFor(c => c.CreatedAt)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Created date cannot be in the future");

        // Soft delete validation
        RuleFor(c => c.DeletedAt)
            .GreaterThanOrEqualTo(c => c.CreatedAt)
            .WithMessage("Deleted date must be after created date")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Deleted date cannot be in the future")
            .When(c => c.DeletedAt.HasValue);

        // Business rule: deleted comments should not have content
        RuleFor(c => c.CommentText)
            .Must(content => content == "[deleted]" || content == string.Empty)
            .WithMessage("Deleted comments should have '[deleted]' as content")
            .When(c => c.IsDeleted);
    }
}
