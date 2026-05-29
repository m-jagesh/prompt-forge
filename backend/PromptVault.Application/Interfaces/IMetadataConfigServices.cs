using PromptVault.Contracts.Admin.MetadataConfig;

namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for managing Prompt Type configuration.
/// </summary>
public interface IPromptTypeConfigService
{
    /// <summary>
    /// Gets all prompt types, optionally filtered by active status.
    /// </summary>
    Task<PromptTypeConfigListResponse> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specific prompt type by ID.
    /// </summary>
    Task<PromptTypeConfigResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new prompt type.
    /// </summary>
    Task<PromptTypeConfigResponse> CreateAsync(CreatePromptTypeRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing prompt type.
    /// </summary>
    Task<PromptTypeConfigResponse> UpdateAsync(Guid id, UpdatePromptTypeRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates a prompt type (soft delete). Validates that it's not in use.
    /// </summary>
    Task<bool> DeactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reactivates a prompt type.
    /// </summary>
    Task<bool> ReactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reorders prompt types.
    /// </summary>
    Task ReorderAsync(ReorderMetadataRequest request, string adminUserId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for managing AI Model configuration.
/// </summary>
public interface IAiModelConfigService
{
    /// <summary>
    /// Gets all AI models, optionally filtered by active status.
    /// </summary>
    Task<AiModelConfigListResponse> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specific AI model by ID.
    /// </summary>
    Task<AiModelConfigResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new AI model.
    /// </summary>
    Task<AiModelConfigResponse> CreateAsync(CreateAiModelRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing AI model.
    /// </summary>
    Task<AiModelConfigResponse> UpdateAsync(Guid id, UpdateAiModelRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates an AI model (soft delete). Validates that it's not in use.
    /// </summary>
    Task<bool> DeactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reactivates an AI model.
    /// </summary>
    Task<bool> ReactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reorders AI models.
    /// </summary>
    Task ReorderAsync(ReorderMetadataRequest request, string adminUserId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Service for managing Programming Language configuration.
/// </summary>
public interface IProgrammingLanguageConfigService
{
    /// <summary>
    /// Gets all programming languages, optionally filtered by active status.
    /// </summary>
    Task<ProgrammingLanguageConfigListResponse> GetAllAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a specific programming language by ID.
    /// </summary>
    Task<ProgrammingLanguageConfigResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new programming language.
    /// </summary>
    Task<ProgrammingLanguageConfigResponse> CreateAsync(CreateProgrammingLanguageRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing programming language.
    /// </summary>
    Task<ProgrammingLanguageConfigResponse> UpdateAsync(Guid id, UpdateProgrammingLanguageRequest request, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deactivates a programming language (soft delete). Validates that it's not in use.
    /// </summary>
    Task<bool> DeactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reactivates a programming language.
    /// </summary>
    Task<bool> ReactivateAsync(Guid id, string adminUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Reorders programming languages.
    /// </summary>
    Task ReorderAsync(ReorderMetadataRequest request, string adminUserId, CancellationToken cancellationToken = default);
}
