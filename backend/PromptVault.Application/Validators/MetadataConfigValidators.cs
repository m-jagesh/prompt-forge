using FluentValidation;
using PromptVault.Contracts.Admin.MetadataConfig;

namespace PromptVault.Application.Validators;

/// <summary>
/// Validator for CreatePromptTypeRequest
/// </summary>
public class CreatePromptTypeRequestValidator : AbstractValidator<CreatePromptTypeRequest>
{
    public CreatePromptTypeRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Prompt type name is required")
            .MaximumLength(50)
            .WithMessage("Prompt type name cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z0-9\s\-_]+$")
            .WithMessage("Prompt type name can only contain letters, numbers, spaces, hyphens, and underscores");

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(100)
            .WithMessage("Display name cannot exceed 100 characters");

        RuleFor(x => x.IconEmoji)
            .MaximumLength(10)
            .WithMessage("Icon emoji cannot exceed 10 characters")
            .When(x => !string.IsNullOrEmpty(x.IconEmoji));
    }
}

/// <summary>
/// Validator for UpdatePromptTypeRequest
/// </summary>
public class UpdatePromptTypeRequestValidator : AbstractValidator<UpdatePromptTypeRequest>
{
    public UpdatePromptTypeRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(100)
            .WithMessage("Display name cannot exceed 100 characters");

        RuleFor(x => x.IconEmoji)
            .MaximumLength(10)
            .WithMessage("Icon emoji cannot exceed 10 characters")
            .When(x => !string.IsNullOrEmpty(x.IconEmoji));

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Sort order cannot be negative");
    }
}

/// <summary>
/// Validator for CreateAiModelRequest
/// </summary>
public class CreateAiModelRequestValidator : AbstractValidator<CreateAiModelRequest>
{
    public CreateAiModelRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("AI model name is required")
            .MaximumLength(100)
            .WithMessage("AI model name cannot exceed 100 characters")
            .Matches(@"^[a-zA-Z0-9\s\-._]+$")
            .WithMessage("AI model name can only contain letters, numbers, spaces, hyphens, periods, and underscores");

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(150)
            .WithMessage("Display name cannot exceed 150 characters");
    }
}

/// <summary>
/// Validator for UpdateAiModelRequest
/// </summary>
public class UpdateAiModelRequestValidator : AbstractValidator<UpdateAiModelRequest>
{
    public UpdateAiModelRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(150)
            .WithMessage("Display name cannot exceed 150 characters");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Sort order cannot be negative");
    }
}

/// <summary>
/// Validator for CreateProgrammingLanguageRequest
/// </summary>
public class CreateProgrammingLanguageRequestValidator : AbstractValidator<CreateProgrammingLanguageRequest>
{
    public CreateProgrammingLanguageRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Programming language name is required")
            .MaximumLength(50)
            .WithMessage("Programming language name cannot exceed 50 characters")
            .Matches(@"^[a-zA-Z0-9\s\-_#+/]+$")
            .WithMessage("Programming language name can only contain letters, numbers, spaces, and common symbols (#, +, -, _, /)");

        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(100)
            .WithMessage("Display name cannot exceed 100 characters");
    }
}

/// <summary>
/// Validator for UpdateProgrammingLanguageRequest
/// </summary>
public class UpdateProgrammingLanguageRequestValidator : AbstractValidator<UpdateProgrammingLanguageRequest>
{
    public UpdateProgrammingLanguageRequestValidator()
    {
        RuleFor(x => x.DisplayName)
            .NotEmpty()
            .WithMessage("Display name is required")
            .MaximumLength(100)
            .WithMessage("Display name cannot exceed 100 characters");

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Sort order cannot be negative");
    }
}

/// <summary>
/// Validator for ReorderMetadataRequest
/// </summary>
public class ReorderMetadataRequestValidator : AbstractValidator<ReorderMetadataRequest>
{
    public ReorderMetadataRequestValidator()
    {
        RuleFor(x => x.Ids)
            .NotEmpty()
            .WithMessage("IDs list is required")
            .Must(ids => ids.Count > 0)
            .WithMessage("At least one ID is required")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Duplicate IDs are not allowed");

        RuleForEach(x => x.Ids)
            .NotEmpty()
            .WithMessage("All IDs must be valid GUIDs");
    }
}
