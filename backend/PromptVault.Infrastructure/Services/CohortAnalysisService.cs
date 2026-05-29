using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Contracts.Insights.Responses;
using PromptVault.Domain.Aggregates;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for cohort analysis and retention tracking
/// </summary>
public class CohortAnalysisService
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<CohortAnalysisService> _logger;

    public CohortAnalysisService(
        PromptVaultDbContext context,
        ILogger<CohortAnalysisService> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Generate cohort data for a specific month
    /// </summary>
    public async Task<UserCohort> GenerateCohortAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var cohortIdentifier = $"{year:D4}-{month:D2}";
        _logger.LogInformation("Generating cohort data for {Identifier}", cohortIdentifier);

        var cohortStartDate = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var cohortEndDate = cohortStartDate.AddMonths(1);

        // Get users who joined in this cohort period
        var cohortUserIds = await _context.Auth0Users
            .Where(u => u.CreatedAt >= cohortStartDate && u.CreatedAt < cohortEndDate)
            .Select(u => u.Id)
            .ToListAsync(cancellationToken);

        if (!cohortUserIds.Any())
        {
            _logger.LogWarning("No users found for cohort {Identifier}", cohortIdentifier);
            return null!;
        }

        var totalUsers = cohortUserIds.Count;

        // Calculate retention metrics
        var retentionDay1 = await CalculateRetentionAsync(
            cohortUserIds, cohortStartDate, cohortStartDate.AddDays(1), cancellationToken);

        var retentionWeek1 = await CalculateRetentionAsync(
            cohortUserIds, cohortStartDate, cohortStartDate.AddDays(7), cancellationToken);

        var retentionMonth1 = await CalculateRetentionAsync(
            cohortUserIds, cohortStartDate, cohortStartDate.AddMonths(1), cancellationToken);

        var retentionMonth3 = await CalculateRetentionAsync(
            cohortUserIds, cohortStartDate, cohortStartDate.AddMonths(3), cancellationToken);

        var retentionMonth6 = await CalculateRetentionAsync(
            cohortUserIds, cohortStartDate, cohortStartDate.AddMonths(6), cancellationToken);

        // Check if cohort exists
        var existingCohort = await _context.UserCohorts
            .FirstOrDefaultAsync(c => c.CohortIdentifier == cohortIdentifier, cancellationToken);

        if (existingCohort != null)
        {
            // Update existing cohort
            existingCohort.TotalUsers = totalUsers;
            existingCohort.RetentionDay1 = retentionDay1;
            existingCohort.RetentionWeek1 = retentionWeek1;
            existingCohort.RetentionMonth1 = retentionMonth1;
            existingCohort.RetentionMonth3 = retentionMonth3;
            existingCohort.RetentionMonth6 = retentionMonth6;
            existingCohort.UpdatedAt = DateTime.UtcNow;

            _context.UserCohorts.Update(existingCohort);
        }
        else
        {
            // Create new cohort
            existingCohort = new UserCohort
            {
                Id = Guid.NewGuid(),
                CohortIdentifier = cohortIdentifier,
                CohortStartDate = cohortStartDate,
                TotalUsers = totalUsers,
                RetentionDay1 = retentionDay1,
                RetentionWeek1 = retentionWeek1,
                RetentionMonth1 = retentionMonth1,
                RetentionMonth3 = retentionMonth3,
                RetentionMonth6 = retentionMonth6,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.UserCohorts.Add(existingCohort);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Generated cohort {Identifier}: {Total} users, Day1: {D1}%, Week1: {W1}%, Month1: {M1}%",
            cohortIdentifier, totalUsers, retentionDay1, retentionWeek1, retentionMonth1);

        return existingCohort;
    }

    /// <summary>
    /// Generate cohorts for all historical months with users
    /// </summary>
    public async Task<int> GenerateAllCohortsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Generating cohorts for all historical months");

        // Get earliest user registration date
        var earliestUser = await _context.Auth0Users
            .OrderBy(u => u.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (earliestUser == null)
        {
            _logger.LogWarning("No users found, skipping cohort generation");
            return 0;
        }

        var startDate = new DateTime(
            earliestUser.CreatedAt.Year,
            earliestUser.CreatedAt.Month,
            1,
            0, 0, 0,
            DateTimeKind.Utc);

        var endDate = new DateTime(
            DateTime.UtcNow.Year,
            DateTime.UtcNow.Month,
            1,
            0, 0, 0,
            DateTimeKind.Utc);

        var count = 0;
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            try
            {
                await GenerateCohortAsync(currentDate.Year, currentDate.Month, cancellationToken);
                count++;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error generating cohort for {Year}-{Month}",
                    currentDate.Year,
                    currentDate.Month);
            }

            currentDate = currentDate.AddMonths(1);
        }

        _logger.LogInformation("Generated {Count} cohorts", count);
        return count;
    }

    /// <summary>
    /// Get all cohorts
    /// </summary>
    public async Task<List<UserCohort>> GetAllCohortsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.UserCohorts
            .OrderByDescending(c => c.CohortStartDate)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Get specific cohort by identifier
    /// </summary>
    public async Task<UserCohort?> GetCohortAsync(
        string cohortIdentifier,
        CancellationToken cancellationToken = default)
    {
        return await _context.UserCohorts
            .FirstOrDefaultAsync(c => c.CohortIdentifier == cohortIdentifier, cancellationToken);
    }

    /// <summary>
    /// Get cohort by year and month
    /// </summary>
    public async Task<UserCohort?> GetCohortAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var identifier = $"{year:D4}-{month:D2}";
        return await GetCohortAsync(identifier, cancellationToken);
    }

    /// <summary>
    /// Get retention matrix data for heatmap visualization
    /// </summary>
    public async Task<List<CohortRetentionRow>> GetRetentionMatrixAsync(
        CancellationToken cancellationToken = default)
    {
        var cohorts = await _context.UserCohorts
            .OrderByDescending(c => c.CohortStartDate)
            .Take(12) // Last 12 months
            .ToListAsync(cancellationToken);

        return cohorts.Select(c => new CohortRetentionRow
        {
            CohortIdentifier = c.CohortIdentifier,
            CohortStartDate = c.CohortStartDate,
            TotalUsers = c.TotalUsers,
            Day1 = c.RetentionDay1,
            Week1 = c.RetentionWeek1,
            Month1 = c.RetentionMonth1,
            Month3 = c.RetentionMonth3,
            Month6 = c.RetentionMonth6
        }).ToList();
    }

    /// <summary>
    /// Get cohort comparison data
    /// </summary>
    public async Task<CohortComparisonResponse> CompareCohorts(
        string cohort1Identifier,
        string cohort2Identifier,
        CancellationToken cancellationToken = default)
    {
        var cohort1 = await GetCohortAsync(cohort1Identifier, cancellationToken);
        var cohort2 = await GetCohortAsync(cohort2Identifier, cancellationToken);

        if (cohort1 == null || cohort2 == null)
        {
            throw new ArgumentException("One or both cohorts not found");
        }

        return new CohortComparisonResponse
        {
            Cohort1 = new CohortRetentionRow
            {
                CohortIdentifier = cohort1.CohortIdentifier,
                CohortStartDate = cohort1.CohortStartDate,
                TotalUsers = cohort1.TotalUsers,
                Day1 = cohort1.RetentionDay1,
                Week1 = cohort1.RetentionWeek1,
                Month1 = cohort1.RetentionMonth1,
                Month3 = cohort1.RetentionMonth3,
                Month6 = cohort1.RetentionMonth6
            },
            Cohort2 = new CohortRetentionRow
            {
                CohortIdentifier = cohort2.CohortIdentifier,
                CohortStartDate = cohort2.CohortStartDate,
                TotalUsers = cohort2.TotalUsers,
                Day1 = cohort2.RetentionDay1,
                Week1 = cohort2.RetentionWeek1,
                Month1 = cohort2.RetentionMonth1,
                Month3 = cohort2.RetentionMonth3,
                Month6 = cohort2.RetentionMonth6
            },
            Difference = new RetentionDifference
            {
                Day1Diff = (cohort2.RetentionDay1 ?? 0) - (cohort1.RetentionDay1 ?? 0),
                Week1Diff = (cohort2.RetentionWeek1 ?? 0) - (cohort1.RetentionWeek1 ?? 0),
                Month1Diff = (cohort2.RetentionMonth1 ?? 0) - (cohort1.RetentionMonth1 ?? 0),
                Month3Diff = (cohort2.RetentionMonth3 ?? 0) - (cohort1.RetentionMonth3 ?? 0),
                Month6Diff = (cohort2.RetentionMonth6 ?? 0) - (cohort1.RetentionMonth6 ?? 0)
            }
        };
    }

    #region Private Helper Methods

    /// <summary>
    /// Calculate retention percentage for a cohort at a specific time period
    /// </summary>
    private async Task<decimal?> CalculateRetentionAsync(
        List<string> cohortUserIds,
        DateTime cohortStartDate,
        DateTime checkDate,
        CancellationToken cancellationToken)
    {
        // Only calculate if check date has passed
        if (checkDate > DateTime.UtcNow)
        {
            return null;
        }

        // Check how many users were active during the check period
        var checkEndDate = checkDate.AddDays(1);

        var activeUserIds = new HashSet<string>();

        // Check prompt creation activity
        var promptUsers = await _context.Prompts
            .Where(p => cohortUserIds.Contains(p.Ownership.OwnerUserId!) &&
                       p.CreatedAt >= checkDate &&
                       p.CreatedAt < checkEndDate)
            .Select(p => p.Ownership.OwnerUserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        foreach (var userId in promptUsers.Where(u => u != null))
            activeUserIds.Add(userId!);

        // Check comment activity
        var commentUsers = await _context.Comments
            .Where(c => cohortUserIds.Contains(c.AuthorUserId!) &&
                       c.CreatedAt >= checkDate &&
                       c.CreatedAt < checkEndDate)
            .Select(c => c.AuthorUserId)
            .Distinct()
            .ToListAsync(cancellationToken);
        foreach (var userId in commentUsers.Where(u => u != null))
            activeUserIds.Add(userId!);

        // Calculate retention percentage
        var retainedCount = activeUserIds.Count;
        var totalCount = cohortUserIds.Count;

        if (totalCount == 0) return 0m;

        var retentionPercentage = (decimal)retainedCount / totalCount * 100m;
        return Math.Round(retentionPercentage, 2);
    }

    #endregion
}
