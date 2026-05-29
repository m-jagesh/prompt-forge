using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Application.Interfaces;
using PromptVault.Contracts.Metadata;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Public API endpoints for retrieving metadata configuration (Prompt Types, AI Models, Programming Languages).
/// </summary>
/// <remarks>
/// Provides read-only access to active metadata configuration options.
/// Used by frontend forms to populate dropdowns with current options.
/// 
/// **EPIC_03: Admin Metadata Configuration Management - Public API**
/// </remarks>
[ApiController]
[Route("api/v2/metadata")]
[AllowAnonymous]
[ApiExplorerSettings(GroupName = "v2")]
public class MetadataController : ControllerBase
{
    private readonly IPromptTypeConfigService _promptTypeService;
    private readonly IAiModelConfigService _aiModelService;
    private readonly IProgrammingLanguageConfigService _programmingLanguageService;
    private readonly ILogger<MetadataController> _logger;

    public MetadataController(
        IPromptTypeConfigService promptTypeService,
        IAiModelConfigService aiModelService,
        IProgrammingLanguageConfigService programmingLanguageService,
        ILogger<MetadataController> logger)
    {
        _promptTypeService = promptTypeService ?? throw new ArgumentNullException(nameof(promptTypeService));
        _aiModelService = aiModelService ?? throw new ArgumentNullException(nameof(aiModelService));
        _programmingLanguageService = programmingLanguageService ?? throw new ArgumentNullException(nameof(programmingLanguageService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get all active prompt types
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active prompt types with icons</returns>
    /// <response code="200">Returns the list of active prompt types</response>
    [HttpGet("prompt-types")]
    [ProducesResponseType(typeof(MetadataOptionsResponse), StatusCodes.Status200OK)]
    [ResponseCache(Duration = 300)] // Cache for 5 minutes
    public async Task<ActionResult<MetadataOptionsResponse>> GetPromptTypes(
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Public API: Retrieving active prompt types");

        var result = await _promptTypeService.GetAllAsync(activeOnly: true, cancellationToken);

        var response = new MetadataOptionsResponse
        {
            Options = result.Items.Select(item => new MetadataOption
            {
                Name = item.Name,
                DisplayName = item.DisplayName,
                Icon = item.IconEmoji,
                DisplayOrder = item.SortOrder
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Get all active AI models
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active AI models</returns>
    /// <response code="200">Returns the list of active AI models</response>
    [HttpGet("ai-models")]
    [ProducesResponseType(typeof(MetadataOptionsResponse), StatusCodes.Status200OK)]
    [ResponseCache(Duration = 300)] // Cache for 5 minutes
    public async Task<ActionResult<MetadataOptionsResponse>> GetAiModels(
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Public API: Retrieving active AI models");

        var result = await _aiModelService.GetAllAsync(activeOnly: true, cancellationToken);

        var response = new MetadataOptionsResponse
        {
            Options = result.Items.Select(item => new MetadataOption
            {
                Name = item.Name,
                DisplayName = item.DisplayName,
                DisplayOrder = item.SortOrder
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Get all active programming languages
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active programming languages</returns>
    /// <response code="200">Returns the list of active programming languages</response>
    [HttpGet("programming-languages")]
    [ProducesResponseType(typeof(MetadataOptionsResponse), StatusCodes.Status200OK)]
    [ResponseCache(Duration = 300)] // Cache for 5 minutes
    public async Task<ActionResult<MetadataOptionsResponse>> GetProgrammingLanguages(
        CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Public API: Retrieving active programming languages");

        var result = await _programmingLanguageService.GetAllAsync(activeOnly: true, cancellationToken);

        var response = new MetadataOptionsResponse
        {
            Options = result.Items.Select(item => new MetadataOption
            {
                Name = item.Name,
                DisplayName = item.DisplayName,
                DisplayOrder = item.SortOrder
            }).ToList()
        };

        return Ok(response);
    }
}
