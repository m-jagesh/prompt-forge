using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PromptVault.Contracts.Common.Responses;
using PromptVault.Contracts.Insights;
using PromptVault.Contracts.Insights.Requests;
using PromptVault.Contracts.Insights.Responses;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Services;
using AddRecognitionRequest = PromptVault.Contracts.Insights.Requests.AddRecognitionRequest;
using CalculateEngagementScoresRequest = PromptVault.Contracts.Insights.Requests.CalculateEngagementScoresRequest;
using CohortComparisonResponse = PromptVault.Contracts.Insights.Responses.CohortComparisonResponse;
using CohortResponse = PromptVault.Contracts.Insights.Responses.CohortResponse;
using CohortRetentionRow = PromptVault.Contracts.Insights.Responses.CohortRetentionRow;
using EngagementDistributionResponse = PromptVault.Contracts.Insights.Responses.EngagementDistributionResponse;
using EngagementScoreResponse = PromptVault.Contracts.Insights.Responses.EngagementScoreResponse;
using GenerateCohortRequest = PromptVault.Contracts.Insights.Requests.GenerateCohortRequest;
using IdentifyPowerUsersRequest = PromptVault.Contracts.Insights.Requests.IdentifyPowerUsersRequest;
using PowerUserDistributionResponse = PromptVault.Contracts.Insights.Responses.PowerUserDistributionResponse;
using PowerUserResponse = PromptVault.Contracts.Insights.Responses.PowerUserResponse;
using RetentionDifference = PromptVault.Contracts.Insights.Responses.RetentionDifference;
using RetentionMatrixResponse = PromptVault.Contracts.Insights.Responses.RetentionMatrixResponse;

namespace PromptVault.Api.Controllers;

/// <summary>
/// Controller for user insights and analytics
/// </summary>
[ApiController]
[Route("api/v2/admin/insights")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class InsightsController : ControllerBase
{
    private readonly EngagementScoreService _engagementService;
    private readonly CohortAnalysisService _cohortService;
    private readonly PowerUserService _powerUserService;
    private readonly ILogger<InsightsController> _logger;

    public InsightsController(
        EngagementScoreService engagementService,
        CohortAnalysisService cohortService,
        PowerUserService powerUserService,
        ILogger<InsightsController> logger)
    {
        _engagementService = engagementService;
        _cohortService = cohortService;
        _powerUserService = powerUserService;
        _logger = logger;
    }

    #region Engagement Endpoints

    /// <summary>
    /// Get all engagement scores with optional filtering
    /// </summary>
    [HttpGet("engagement-scores")]
    [ProducesResponseType(typeof(List<EngagementScoreResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EngagementScoreResponse>>> GetEngagementScores(
        [FromQuery] string? activityLevel = null,
        [FromQuery] int? minScore = null,
        [FromQuery] int? maxScore = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Getting engagement scores with filters: level={Level}, min={Min}, max={Max}",
            activityLevel, minScore, maxScore);

        ActivityLevel? level = null;
        if (!string.IsNullOrEmpty(activityLevel) &&
            Enum.TryParse<ActivityLevel>(activityLevel, true, out var parsedLevel))
        {
            level = parsedLevel;
        }

        var scores = await _engagementService.GetEngagementScoresAsync(
            level, minScore, maxScore, skip, take, cancellationToken);

        var response = scores.Select(MapToResponse).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get engagement score for a specific user
    /// </summary>
    [HttpGet("users/{userId}/engagement")]
    [ProducesResponseType(typeof(EngagementScoreResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EngagementScoreResponse>> GetUserEngagementScore(
        string userId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting engagement score for user {UserId}", userId);

        var score = await _engagementService.GetUserEngagementScoreAsync(userId, cancellationToken);

        if (score == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Engagement score not found for user {userId}",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(MapToResponse(score));
    }

    /// <summary>
    /// Calculate engagement scores
    /// </summary>
    [HttpPost("engagement-scores/calculate")]
    [ProducesResponseType(typeof(EngagementScoreCalculatedResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BulkOperationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult> CalculateEngagementScores(
        [FromBody] CalculateEngagementScoresRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        if (request?.UserId != null)
        {
            _logger.LogInformation("Calculating engagement score for user {UserId}", request.UserId);
            var score = await _engagementService.CalculateEngagementScoreAsync(
                request.UserId, cancellationToken);
            return Ok(new EngagementScoreCalculatedResponse
            {
                Message = "Engagement score calculated",
                Score = MapToResponse(score)
            });
        }
        else
        {
            _logger.LogInformation("Calculating engagement scores for all users");
            var count = await _engagementService.CalculateAllEngagementScoresAsync(cancellationToken);
            return Ok(new BulkOperationResponse
            {
                Message = $"Calculated engagement scores for {count} users",
                Count = count
            });
        }
    }

    /// <summary>
    /// Get engagement score distribution
    /// </summary>
    [HttpGet("engagement-scores/distribution")]
    [ProducesResponseType(typeof(EngagementDistributionResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<EngagementDistributionResponse>> GetEngagementDistribution(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting engagement score distribution");

        var distribution = await _engagementService.GetEngagementDistributionAsync(cancellationToken);

        var response = new EngagementDistributionResponse
        {
            Distribution = distribution.ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value),
            TotalUsers = distribution.Values.Sum()
        };

        return Ok(response);
    }

    /// <summary>
    /// Get top engaged users
    /// </summary>
    [HttpGet("engagement-scores/top")]
    [ProducesResponseType(typeof(List<EngagementScoreResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<EngagementScoreResponse>>> GetTopEngagedUsers(
        [FromQuery] int count = 10,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting top {Count} engaged users", count);

        var scores = await _engagementService.GetTopEngagedUsersAsync(count, cancellationToken);
        var response = scores.Select(MapToResponse).ToList();

        return Ok(response);
    }

    #endregion

    #region Cohort Endpoints

    /// <summary>
    /// Get all cohorts
    /// </summary>
    [HttpGet("cohorts")]
    [ProducesResponseType(typeof(List<CohortResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CohortResponse>>> GetCohorts(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all cohorts");

        var cohorts = await _cohortService.GetAllCohortsAsync(cancellationToken);
        var response = cohorts.Select(MapToResponse).ToList();

        return Ok(response);
    }

    /// <summary>
    /// Get specific cohort by identifier
    /// </summary>
    [HttpGet("cohorts/{cohortIdentifier}")]
    [ProducesResponseType(typeof(CohortResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CohortResponse>> GetCohort(
        string cohortIdentifier,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting cohort {Identifier}", cohortIdentifier);

        var cohort = await _cohortService.GetCohortAsync(cohortIdentifier, cancellationToken);

        if (cohort == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Cohort {cohortIdentifier} not found",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(MapToResponse(cohort));
    }

    /// <summary>
    /// Generate cohort data
    /// </summary>
    [HttpPost("cohorts/generate")]
    [ProducesResponseType(typeof(CohortGeneratedResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BulkOperationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult> GenerateCohorts(
        [FromBody] GenerateCohortRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        if (request != null)
        {
            _logger.LogInformation(
                "Generating cohort for {Year}-{Month}",
                request.Year, request.Month);

            var cohort = await _cohortService.GenerateCohortAsync(
                request.Year, request.Month, cancellationToken);

            if (cohort == null)
            {
                return Ok(new CohortGeneratedResponse
                {
                    Message = "No users found for this cohort period"
                });
            }

            return Ok(new CohortGeneratedResponse
            {
                Message = "Cohort generated",
                Cohort = MapToResponse(cohort)
            });
        }
        else
        {
            _logger.LogInformation("Generating all cohorts");
            var count = await _cohortService.GenerateAllCohortsAsync(cancellationToken);
            return Ok(new BulkOperationResponse
            {
                Message = $"Generated {count} cohorts",
                Count = count
            });
        }
    }

    /// <summary>
    /// Get retention matrix for heatmap visualization
    /// </summary>
    [HttpGet("cohorts/retention-matrix")]
    [ProducesResponseType(typeof(RetentionMatrixResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<RetentionMatrixResponse>> GetRetentionMatrix(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting retention matrix");

        var matrix = await _cohortService.GetRetentionMatrixAsync(cancellationToken);

        var response = new RetentionMatrixResponse
        {
            Cohorts = matrix.Select(row => new CohortRetentionRow
            {
                CohortIdentifier = row.CohortIdentifier,
                CohortStartDate = row.CohortStartDate,
                TotalUsers = row.TotalUsers,
                Day1 = row.Day1,
                Week1 = row.Week1,
                Month1 = row.Month1,
                Month3 = row.Month3,
                Month6 = row.Month6
            }).ToList()
        };

        return Ok(response);
    }

    /// <summary>
    /// Compare two cohorts
    /// </summary>
    [HttpGet("cohorts/compare")]
    [ProducesResponseType(typeof(CohortComparisonResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CohortComparisonResponse>> CompareCohorts(
        [FromQuery] string cohort1,
        [FromQuery] string cohort2,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(cohort1) || string.IsNullOrEmpty(cohort2))
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = "Both cohort1 and cohort2 parameters are required",
                Instance = HttpContext.Request.Path
            });
        }

        _logger.LogInformation("Comparing cohorts {Cohort1} and {Cohort2}", cohort1, cohort2);

        try
        {
            var comparison = await _cohortService.CompareCohorts(cohort1, cohort2, cancellationToken);

            var response = new CohortComparisonResponse
            {
                Cohort1 = new CohortRetentionRow
                {
                    CohortIdentifier = comparison.Cohort1.CohortIdentifier,
                    CohortStartDate = comparison.Cohort1.CohortStartDate,
                    TotalUsers = comparison.Cohort1.TotalUsers,
                    Day1 = comparison.Cohort1.Day1,
                    Week1 = comparison.Cohort1.Week1,
                    Month1 = comparison.Cohort1.Month1,
                    Month3 = comparison.Cohort1.Month3,
                    Month6 = comparison.Cohort1.Month6
                },
                Cohort2 = new CohortRetentionRow
                {
                    CohortIdentifier = comparison.Cohort2.CohortIdentifier,
                    CohortStartDate = comparison.Cohort2.CohortStartDate,
                    TotalUsers = comparison.Cohort2.TotalUsers,
                    Day1 = comparison.Cohort2.Day1,
                    Week1 = comparison.Cohort2.Week1,
                    Month1 = comparison.Cohort2.Month1,
                    Month3 = comparison.Cohort2.Month3,
                    Month6 = comparison.Cohort2.Month6
                },
                Difference = new RetentionDifference
                {
                    Day1Diff = comparison.Cohort2.Day1 - comparison.Cohort1.Day1,
                    Week1Diff = comparison.Cohort2.Week1 - comparison.Cohort1.Week1,
                    Month1Diff = comparison.Cohort2.Month1 - comparison.Cohort1.Month1,
                    Month3Diff = comparison.Cohort2.Month3 - comparison.Cohort1.Month3,
                    Month6Diff = comparison.Cohort2.Month6 - comparison.Cohort1.Month6
                }
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Type = "/errors/validation",
                Title = "Validation Error",
                Status = StatusCodes.Status400BadRequest,
                Detail = ex.Message,
                Instance = HttpContext.Request.Path
            });
        }
    }

    #endregion

    #region Power User Endpoints

    /// <summary>
    /// Get all power users with optional filtering
    /// </summary>
    [HttpGet("power-users")]
    [ProducesResponseType(typeof(List<PowerUserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PowerUserResponse>>> GetPowerUsers(
        [FromQuery] string? tier = null,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 100,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting power users with tier filter: {Tier}", tier);

        PowerUserTier? tierFilter = null;
        if (!string.IsNullOrEmpty(tier) &&
            Enum.TryParse<PowerUserTier>(tier, true, out var parsedTier))
        {
            tierFilter = parsedTier;
        }

        var powerUsers = await _powerUserService.GetPowerUsersAsync(
            tierFilter, skip, take, cancellationToken);

        var response = powerUsers.Select(MapToResponse).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get power user by user ID
    /// </summary>
    [HttpGet("power-users/{userId}")]
    [ProducesResponseType(typeof(PowerUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PowerUserResponse>> GetPowerUser(
        string userId,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting power user {UserId}", userId);

        var powerUser = await _powerUserService.GetPowerUserAsync(userId, cancellationToken);

        if (powerUser == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User {userId} is not a power user",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(MapToResponse(powerUser));
    }

    /// <summary>
    /// Identify power users
    /// </summary>
    [HttpPost("power-users/identify")]
    [ProducesResponseType(typeof(PowerUserIdentifiedResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BulkOperationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult> IdentifyPowerUsers(
        [FromBody] IdentifyPowerUsersRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        if (request?.UserId != null)
        {
            _logger.LogInformation("Identifying power user status for user {UserId}", request.UserId);
            var powerUser = await _powerUserService.IdentifyPowerUserAsync(
                request.UserId, cancellationToken);

            if (powerUser == null)
            {
                return Ok(new PowerUserIdentifiedResponse
                {
                    Message = "User does not qualify as power user"
                });
            }

            return Ok(new PowerUserIdentifiedResponse
            {
                Message = "Power user identified",
                PowerUser = MapToResponse(powerUser)
            });
        }
        else
        {
            _logger.LogInformation("Identifying all power users");
            var count = await _powerUserService.IdentifyAllPowerUsersAsync(cancellationToken);
            return Ok(new BulkOperationResponse
            {
                Message = $"Identified {count} power users",
                Count = count
            });
        }
    }

    /// <summary>
    /// Get power users grouped by tier
    /// </summary>
    [HttpGet("power-users/by-tier")]
    [ProducesResponseType(typeof(PowerUserDistributionResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PowerUserDistributionResponse>> GetPowerUsersByTier(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting power users by tier");

        var distribution = await _powerUserService.GetPowerUsersByTierAsync(cancellationToken);

        var response = new PowerUserDistributionResponse
        {
            Distribution = distribution.ToDictionary(
                kvp => kvp.Key.ToString(),
                kvp => kvp.Value),
            TotalPowerUsers = distribution.Values.Sum()
        };

        return Ok(response);
    }

    /// <summary>
    /// Add recognition badge to power user
    /// </summary>
    [HttpPost("power-users/{userId}/recognition")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> AddRecognition(
        string userId,
        [FromBody] AddRecognitionRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Adding recognition badge {Badge} to user {UserId}",
            request.BadgeName, userId);

        var success = await _powerUserService.AddRecognitionAsync(
            userId, request.BadgeName, cancellationToken);

        if (!success)
        {
            return NotFound(new ProblemDetails
            {
                Type = "/errors/not-found",
                Title = "Not Found",
                Status = StatusCodes.Status404NotFound,
                Detail = $"User {userId} is not a power user",
                Instance = HttpContext.Request.Path
            });
        }

        return Ok(new MessageResponse { Message = "Recognition badge added" });
    }

    #endregion

    #region Private Helper Methods

    private static EngagementScoreResponse MapToResponse(UserEngagementScore score)
    {
        return new EngagementScoreResponse
        {
            UserId = score.UserId,
            EngagementScore = score.EngagementScore,
            ActivityLevel = score.ActivityLevel.ToString(),
            PromptsCount = score.PromptsCount,
            CommentsCount = score.CommentsCount,
            VotesGivenCount = score.VotesGivenCount,
            BookmarksCount = score.BookmarksCount,
            DaysActive = score.DaysActive,
            CurrentStreak = score.CurrentStreak,
            LastActivityDate = score.LastActivityDate,
            CalculatedAt = score.CalculatedAt
        };
    }

    private static CohortResponse MapToResponse(UserCohort cohort)
    {
        return new CohortResponse
        {
            CohortIdentifier = cohort.CohortIdentifier,
            CohortStartDate = cohort.CohortStartDate,
            TotalUsers = cohort.TotalUsers,
            RetentionDay1 = cohort.RetentionDay1,
            RetentionWeek1 = cohort.RetentionWeek1,
            RetentionMonth1 = cohort.RetentionMonth1,
            RetentionMonth3 = cohort.RetentionMonth3,
            RetentionMonth6 = cohort.RetentionMonth6,
            UpdatedAt = cohort.UpdatedAt
        };
    }

    private static PowerUserResponse MapToResponse(PowerUser powerUser)
    {
        var badges = string.IsNullOrEmpty(powerUser.Badges)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(powerUser.Badges) ?? new List<string>();

        var achievements = string.IsNullOrEmpty(powerUser.Achievements)
            ? new List<string>()
            : JsonSerializer.Deserialize<List<string>>(powerUser.Achievements) ?? new List<string>();

        return new PowerUserResponse
        {
            UserId = powerUser.UserId,
            Tier = powerUser.Tier.ToString(),
            ContributionScore = powerUser.ContributionScore,
            PromptsCreated = powerUser.PromptsCreated,
            VotesReceived = powerUser.VotesReceived,
            CommentsMade = powerUser.CommentsMade,
            Badges = badges,
            Achievements = achievements,
            RecognizedAt = powerUser.RecognizedAt,
            UpdatedAt = powerUser.UpdatedAt
        };
    }

    #endregion
}
