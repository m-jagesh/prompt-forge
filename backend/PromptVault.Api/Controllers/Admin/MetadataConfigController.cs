using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Api.Infrastructure.AuditLogger;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Admin.MetadataConfig;

namespace PromptVault.Api.Controllers.Admin;

/// <summary>
/// Admin API endpoints for managing metadata configuration (Prompt Types, AI Models, Programming Languages).
/// </summary>
/// <remarks>
/// Provides CRUD operations for metadata configuration that controls dropdown options
/// throughout the application. Changes are immediately reflected in the frontend.
/// 
/// All endpoints require Admin role.
/// 
/// **EPIC_03: Admin Metadata Configuration Management**
/// </remarks>
[ApiController]
[Route("api/v2/admin/metadata-config")]
[Authorize(Roles = "Admin")]
[ApiExplorerSettings(GroupName = "v2")]
public class MetadataConfigController : ControllerBase
{
    private readonly IPromptTypeConfigService _promptTypeService;
    private readonly IAiModelConfigService _aiModelService;
    private readonly IProgrammingLanguageConfigService _programmingLanguageService;
    private readonly IAuditLogger _auditLogger;
    private readonly ILogger<MetadataConfigController> _logger;

    public MetadataConfigController(
        IPromptTypeConfigService promptTypeService,
        IAiModelConfigService aiModelService,
        IProgrammingLanguageConfigService programmingLanguageService,
        IAuditLogger auditLogger,
        ILogger<MetadataConfigController> logger)
    {
        _promptTypeService = promptTypeService ?? throw new ArgumentNullException(nameof(promptTypeService));
        _aiModelService = aiModelService ?? throw new ArgumentNullException(nameof(aiModelService));
        _programmingLanguageService = programmingLanguageService ?? throw new ArgumentNullException(nameof(programmingLanguageService));
        _auditLogger = auditLogger ?? throw new ArgumentNullException(nameof(auditLogger));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #region Prompt Types

    /// <summary>
    /// Get all prompt types
    /// </summary>
    /// <param name="activeOnly">Optional filter to return only active items</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of prompt types with usage counts</returns>
    /// <response code="200">Returns the list of prompt types</response>
    /// <response code="401">Unauthorized - user is not authenticated</response>
    /// <response code="403">Forbidden - user is not an admin</response>
    [HttpGet("prompt-types")]
    [ProducesResponseType(typeof(PromptTypeConfigListResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PromptTypeConfigListResponse>> GetPromptTypes(
        [FromQuery] bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Admin {UserId} retrieving prompt types (activeOnly: {ActiveOnly})",
            User.Identity?.Name, activeOnly);

        var result = await _promptTypeService.GetAllAsync(activeOnly, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific prompt type by ID
    /// </summary>
    /// <param name="id">Prompt type ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Prompt type details with usage count</returns>
    /// <response code="200">Returns the prompt type</response>
    /// <response code="404">Prompt type not found</response>
    [HttpGet("prompt-types/{id}")]
    [ProducesResponseType(typeof(PromptTypeConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptTypeConfigResponse>> GetPromptType(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _promptTypeService.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            _logger.LogWarning("Admin {UserId} requested non-existent prompt type {Id}",
                User.Identity?.Name, id);
            return NotFound(new { message = $"Prompt type with ID '{id}' not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Create a new prompt type
    /// </summary>
    /// <param name="request">Prompt type creation request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created prompt type</returns>
    /// <response code="201">Prompt type created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="409">Prompt type with the same name already exists</response>
    [HttpPost("prompt-types")]
    [ProducesResponseType(typeof(PromptTypeConfigResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PromptTypeConfigResponse>> CreatePromptType(
        [FromBody] CreatePromptTypeRequest request,
        [FromServices] IValidator<CreatePromptTypeRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _promptTypeService.CreateAsync(request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.prompt_type.created",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = result.Id.ToString(),
                    ["name"] = result.Name,
                    ["displayName"] = result.DisplayName,
                    ["iconEmoji"] = result.IconEmoji ?? "null"
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} created prompt type '{Name}'", userId, request.Name);

            return CreatedAtAction(
                nameof(GetPromptType),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Admin {UserId} attempted to create duplicate prompt type '{Name}'",
                User.Identity?.Name, request.Name);
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing prompt type
    /// </summary>
    /// <param name="id">Prompt type ID</param>
    /// <param name="request">Update request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated prompt type</returns>
    /// <response code="200">Prompt type updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Prompt type not found</response>
    [HttpPut("prompt-types/{id}")]
    [ProducesResponseType(typeof(PromptTypeConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromptTypeConfigResponse>> UpdatePromptType(
        Guid id,
        [FromBody] UpdatePromptTypeRequest request,
        [FromServices] IValidator<UpdatePromptTypeRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _promptTypeService.UpdateAsync(id, request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.prompt_type.updated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString(),
                    ["displayName"] = result.DisplayName,
                    ["iconEmoji"] = result.IconEmoji ?? "null",
                    ["sortOrder"] = result.SortOrder.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} updated prompt type {Id}", userId, id);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Admin {UserId} attempted to update non-existent prompt type {Id}",
                User.Identity?.Name, id);
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deactivate a prompt type (soft delete)
    /// </summary>
    /// <param name="id">Prompt type ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Prompt type deactivated successfully</response>
    /// <response code="404">Prompt type not found</response>
    /// <response code="409">Prompt type is in use and cannot be deactivated</response>
    [HttpDelete("prompt-types/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivatePromptType(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var success = await _promptTypeService.DeactivateAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new { message = $"Prompt type with ID '{id}' not found." });
            }

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.prompt_type.deactivated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} deactivated prompt type {Id}", userId, id);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Admin {UserId} attempted to deactivate in-use prompt type {Id}: {Message}",
                User.Identity?.Name, id, ex.Message);
            return Conflict(new { title = "Cannot Deactivate", detail = ex.Message, status = 409 });
        }
    }

    /// <summary>
    /// Reactivate a prompt type
    /// </summary>
    /// <param name="id">Prompt type ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Prompt type reactivated successfully</response>
    /// <response code="404">Prompt type not found</response>
    [HttpPatch("prompt-types/{id}/reactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReactivatePromptType(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.Identity?.Name ?? "unknown";
        var success = await _promptTypeService.ReactivateAsync(id, userId, cancellationToken);

        if (!success)
        {
            return NotFound(new { message = $"Prompt type with ID '{id}' not found." });
        }

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.prompt_type.reactivated",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["id"] = id.ToString()
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reactivated prompt type {Id}", userId, id);

        return NoContent();
    }

    /// <summary>
    /// Reorder prompt types
    /// </summary>
    /// <param name="request">Reorder request with IDs in new order</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Prompt types reordered successfully</response>
    /// <response code="400">Invalid request data</response>
    [HttpPut("prompt-types/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReorderPromptTypes(
        [FromBody] ReorderMetadataRequest request,
        [FromServices] IValidator<ReorderMetadataRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        var userId = User.Identity?.Name ?? "unknown";
        await _promptTypeService.ReorderAsync(request, userId, cancellationToken);

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.prompt_type.reordered",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["count"] = request.Ids.Count.ToString(),
                ["ids"] = string.Join(",", request.Ids)
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reordered {Count} prompt types", userId, request.Ids.Count);

        return NoContent();
    }

    #endregion

    #region AI Models

    /// <summary>
    /// Get all AI models
    /// </summary>
    /// <param name="activeOnly">Optional filter to return only active items</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of AI models with usage counts</returns>
    /// <response code="200">Returns the list of AI models</response>
    [HttpGet("ai-models")]
    [ProducesResponseType(typeof(AiModelConfigListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<AiModelConfigListResponse>> GetAiModels(
        [FromQuery] bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Admin {UserId} retrieving AI models (activeOnly: {ActiveOnly})",
            User.Identity?.Name, activeOnly);

        var result = await _aiModelService.GetAllAsync(activeOnly, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific AI model by ID
    /// </summary>
    /// <param name="id">AI model ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>AI model details with usage count</returns>
    /// <response code="200">Returns the AI model</response>
    /// <response code="404">AI model not found</response>
    [HttpGet("ai-models/{id}")]
    [ProducesResponseType(typeof(AiModelConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AiModelConfigResponse>> GetAiModel(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _aiModelService.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"AI model with ID '{id}' not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Create a new AI model
    /// </summary>
    /// <param name="request">AI model creation request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created AI model</returns>
    /// <response code="201">AI model created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="409">AI model with the same name already exists</response>
    [HttpPost("ai-models")]
    [ProducesResponseType(typeof(AiModelConfigResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AiModelConfigResponse>> CreateAiModel(
        [FromBody] CreateAiModelRequest request,
        [FromServices] IValidator<CreateAiModelRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _aiModelService.CreateAsync(request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.ai_model.created",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = result.Id.ToString(),
                    ["name"] = result.Name,
                    ["displayName"] = result.DisplayName
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} created AI model '{Name}'", userId, request.Name);

            return CreatedAtAction(
                nameof(GetAiModel),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing AI model
    /// </summary>
    /// <param name="id">AI model ID</param>
    /// <param name="request">Update request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated AI model</returns>
    /// <response code="200">AI model updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">AI model not found</response>
    [HttpPut("ai-models/{id}")]
    [ProducesResponseType(typeof(AiModelConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AiModelConfigResponse>> UpdateAiModel(
        Guid id,
        [FromBody] UpdateAiModelRequest request,
        [FromServices] IValidator<UpdateAiModelRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _aiModelService.UpdateAsync(id, request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.ai_model.updated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString(),
                    ["displayName"] = result.DisplayName,
                    ["sortOrder"] = result.SortOrder.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} updated AI model {Id}", userId, id);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deactivate an AI model (soft delete)
    /// </summary>
    /// <param name="id">AI model ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">AI model deactivated successfully</response>
    /// <response code="404">AI model not found</response>
    /// <response code="409">AI model is in use and cannot be deactivated</response>
    [HttpDelete("ai-models/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivateAiModel(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var success = await _aiModelService.DeactivateAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new { message = $"AI model with ID '{id}' not found." });
            }

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.ai_model.deactivated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} deactivated AI model {Id}", userId, id);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { title = "Cannot Deactivate", detail = ex.Message, status = 409 });
        }
    }

    /// <summary>
    /// Reactivate an AI model
    /// </summary>
    /// <param name="id">AI model ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">AI model reactivated successfully</response>
    /// <response code="404">AI model not found</response>
    [HttpPatch("ai-models/{id}/reactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReactivateAiModel(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.Identity?.Name ?? "unknown";
        var success = await _aiModelService.ReactivateAsync(id, userId, cancellationToken);

        if (!success)
        {
            return NotFound(new { message = $"AI model with ID '{id}' not found." });
        }

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.ai_model.reactivated",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["id"] = id.ToString()
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reactivated AI model {Id}", userId, id);

        return NoContent();
    }

    /// <summary>
    /// Reorder AI models
    /// </summary>
    /// <param name="request">Reorder request with IDs in new order</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">AI models reordered successfully</response>
    /// <response code="400">Invalid request data</response>
    [HttpPut("ai-models/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReorderAiModels(
        [FromBody] ReorderMetadataRequest request,
        [FromServices] IValidator<ReorderMetadataRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        var userId = User.Identity?.Name ?? "unknown";
        await _aiModelService.ReorderAsync(request, userId, cancellationToken);

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.ai_model.reordered",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["count"] = request.Ids.Count.ToString(),
                ["ids"] = string.Join(",", request.Ids)
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reordered {Count} AI models", userId, request.Ids.Count);

        return NoContent();
    }

    #endregion

    #region Programming Languages

    /// <summary>
    /// Get all programming languages
    /// </summary>
    /// <param name="activeOnly">Optional filter to return only active items</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of programming languages with usage counts</returns>
    /// <response code="200">Returns the list of programming languages</response>
    [HttpGet("programming-languages")]
    [ProducesResponseType(typeof(ProgrammingLanguageConfigListResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ProgrammingLanguageConfigListResponse>> GetProgrammingLanguages(
        [FromQuery] bool? activeOnly = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Admin {UserId} retrieving programming languages (activeOnly: {ActiveOnly})",
            User.Identity?.Name, activeOnly);

        var result = await _programmingLanguageService.GetAllAsync(activeOnly, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific programming language by ID
    /// </summary>
    /// <param name="id">Programming language ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Programming language details with usage count</returns>
    /// <response code="200">Returns the programming language</response>
    /// <response code="404">Programming language not found</response>
    [HttpGet("programming-languages/{id}")]
    [ProducesResponseType(typeof(ProgrammingLanguageConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProgrammingLanguageConfigResponse>> GetProgrammingLanguage(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _programmingLanguageService.GetByIdAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound(new { message = $"Programming language with ID '{id}' not found." });
        }

        return Ok(result);
    }

    /// <summary>
    /// Create a new programming language
    /// </summary>
    /// <param name="request">Programming language creation request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created programming language</returns>
    /// <response code="201">Programming language created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="409">Programming language with the same name already exists</response>
    [HttpPost("programming-languages")]
    [ProducesResponseType(typeof(ProgrammingLanguageConfigResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProgrammingLanguageConfigResponse>> CreateProgrammingLanguage(
        [FromBody] CreateProgrammingLanguageRequest request,
        [FromServices] IValidator<CreateProgrammingLanguageRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _programmingLanguageService.CreateAsync(request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.programming_language.created",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = result.Id.ToString(),
                    ["name"] = result.Name,
                    ["displayName"] = result.DisplayName
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} created programming language '{Name}'", userId, request.Name);

            return CreatedAtAction(
                nameof(GetProgrammingLanguage),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing programming language
    /// </summary>
    /// <param name="id">Programming language ID</param>
    /// <param name="request">Update request</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated programming language</returns>
    /// <response code="200">Programming language updated successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="404">Programming language not found</response>
    [HttpPut("programming-languages/{id}")]
    [ProducesResponseType(typeof(ProgrammingLanguageConfigResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProgrammingLanguageConfigResponse>> UpdateProgrammingLanguage(
        Guid id,
        [FromBody] UpdateProgrammingLanguageRequest request,
        [FromServices] IValidator<UpdateProgrammingLanguageRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var result = await _programmingLanguageService.UpdateAsync(id, request, userId, cancellationToken);

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.programming_language.updated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString(),
                    ["displayName"] = result.DisplayName,
                    ["sortOrder"] = result.SortOrder.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} updated programming language {Id}", userId, id);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Deactivate a programming language (soft delete)
    /// </summary>
    /// <param name="id">Programming language ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Programming language deactivated successfully</response>
    /// <response code="404">Programming language not found</response>
    /// <response code="409">Programming language is in use and cannot be deactivated</response>
    [HttpDelete("programming-languages/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivateProgrammingLanguage(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var userId = User.Identity?.Name ?? "unknown";
            var success = await _programmingLanguageService.DeactivateAsync(id, userId, cancellationToken);

            if (!success)
            {
                return NotFound(new { message = $"Programming language with ID '{id}' not found." });
            }

            // Audit log
            await _auditLogger.LogAsync(
                eventType: "metadata.programming_language.deactivated",
                userId: userId,
                metadata: new Dictionary<string, string>
                {
                    ["id"] = id.ToString()
                },
                ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
                ct: cancellationToken
            );

            _logger.LogInformation("Admin {UserId} deactivated programming language {Id}", userId, id);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { title = "Cannot Deactivate", detail = ex.Message, status = 409 });
        }
    }

    /// <summary>
    /// Reactivate a programming language
    /// </summary>
    /// <param name="id">Programming language ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Programming language reactivated successfully</response>
    /// <response code="404">Programming language not found</response>
    [HttpPatch("programming-languages/{id}/reactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReactivateProgrammingLanguage(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var userId = User.Identity?.Name ?? "unknown";
        var success = await _programmingLanguageService.ReactivateAsync(id, userId, cancellationToken);

        if (!success)
        {
            return NotFound(new { message = $"Programming language with ID '{id}' not found." });
        }

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.programming_language.reactivated",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["id"] = id.ToString()
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reactivated programming language {Id}", userId, id);

        return NoContent();
    }

    /// <summary>
    /// Reorder programming languages
    /// </summary>
    /// <param name="request">Reorder request with IDs in new order</param>
    /// <param name="validator">Request validator</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">Programming languages reordered successfully</response>
    /// <response code="400">Invalid request data</response>
    [HttpPut("programming-languages/reorder")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReorderProgrammingLanguages(
        [FromBody] ReorderMetadataRequest request,
        [FromServices] IValidator<ReorderMetadataRequest> validator,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            return BadRequest(new { errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        var userId = User.Identity?.Name ?? "unknown";
        await _programmingLanguageService.ReorderAsync(request, userId, cancellationToken);

        // Audit log
        await _auditLogger.LogAsync(
            eventType: "metadata.programming_language.reordered",
            userId: userId,
            metadata: new Dictionary<string, string>
            {
                ["count"] = request.Ids.Count.ToString(),
                ["ids"] = string.Join(",", request.Ids)
            },
            ipAddress: HttpContext.Connection.RemoteIpAddress?.ToString(),
            ct: cancellationToken
        );

        _logger.LogInformation("Admin {UserId} reordered {Count} programming languages", userId, request.Ids.Count);

        return NoContent();
    }

    #endregion
}
