using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.JourneyTracking;
using PromptVault.Contracts.JourneyTracking.Responses;
using PromptVault.Infrastructure.Persistence;

using FunnelDefinition = PromptVault.Contracts.JourneyTracking.Responses.FunnelDefinition;
using FunnelStep = PromptVault.Contracts.JourneyTracking.Responses.FunnelStep;
using FunnelAnalysisResponse = PromptVault.Contracts.JourneyTracking.Responses.FunnelAnalysisResponse;
using FunnelStepResult = PromptVault.Contracts.JourneyTracking.Responses.FunnelStepResult;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for analyzing conversion funnels
/// v1.5: User Journey Tracking - Phase 2 (Nov 8, 2025)
/// </summary>
public class FunnelAnalysisService
{
    private readonly PromptVaultDbContext _context;

    public FunnelAnalysisService(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all predefined funnels
    /// </summary>
    public List<FunnelDefinition> GetPredefinedFunnels()
    {
        return new List<FunnelDefinition>
        {
            // Funnel 1: Discovery to Engagement
            new FunnelDefinition
            {
                Id = "discovery-to-engagement",
                Name = "Discovery to Engagement",
                Description = "Track visitors from landing to active engagement (copy/vote)",
                Steps = new List<FunnelStep>
                {
                    new FunnelStep
                    {
                        Name = "Landing",
                        EventTypes = new List<string> { "page_view" },
                        PagePathPattern = "/"
                    },
                    new FunnelStep
                    {
                        Name = "Browse Prompts",
                        EventTypes = new List<string> { "page_view" },
                        PagePathPattern = "/prompts*"
                    },
                    new FunnelStep
                    {
                        Name = "View Prompt",
                        EventTypes = new List<string> { "prompt_view" }
                    },
                    new FunnelStep
                    {
                        Name = "Engage (Copy/Vote)",
                        EventTypes = new List<string> { "prompt_copy", "prompt_vote" }
                    }
                }
            },

            // Funnel 2: Visitor to Registered User
            new FunnelDefinition
            {
                Id = "visitor-to-user",
                Name = "Visitor to Registered User",
                Description = "Track conversion from visitor to registered user",
                Steps = new List<FunnelStep>
                {
                    new FunnelStep
                    {
                        Name = "Visit Site",
                        EventTypes = new List<string> { "page_view" }
                    },
                    new FunnelStep
                    {
                        Name = "View Registration",
                        EventTypes = new List<string> { "page_view" },
                        PagePathPattern = "/auth/register"
                    },
                    new FunnelStep
                    {
                        Name = "Complete Registration",
                        EventTypes = new List<string> { "auth_register" }
                    },
                    new FunnelStep
                    {
                        Name = "First Login",
                        EventTypes = new List<string> { "auth_login" }
                    }
                }
            },

            // Funnel 3: Casual to Contributor
            new FunnelDefinition
            {
                Id = "casual-to-contributor",
                Name = "Casual to Contributor",
                Description = "Track users who go from browsing to creating prompts",
                Steps = new List<FunnelStep>
                {
                    new FunnelStep
                    {
                        Name = "Browse Prompts",
                        EventTypes = new List<string> { "page_view", "prompt_view" }
                    },
                    new FunnelStep
                    {
                        Name = "Login",
                        EventTypes = new List<string> { "auth_login" }
                    },
                    new FunnelStep
                    {
                        Name = "Visit Submit Page",
                        EventTypes = new List<string> { "page_view" },
                        PagePathPattern = "/submit"
                    },
                    new FunnelStep
                    {
                        Name = "Create Prompt",
                        EventTypes = new List<string> { "prompt_create" }
                    }
                }
            },

            // Funnel 4: Reader to Commenter
            new FunnelDefinition
            {
                Id = "reader-to-commenter",
                Name = "Reader to Commenter",
                Description = "Track users who start commenting on prompts",
                Steps = new List<FunnelStep>
                {
                    new FunnelStep
                    {
                        Name = "View Prompt",
                        EventTypes = new List<string> { "prompt_view" }
                    },
                    new FunnelStep
                    {
                        Name = "Login (if needed)",
                        EventTypes = new List<string> { "auth_login", "page_view" }
                    },
                    new FunnelStep
                    {
                        Name = "Create Comment",
                        EventTypes = new List<string> { "comment_create" }
                    }
                }
            }
        };
    }

    /// <summary>
    /// Analyze a funnel for a given time period
    /// </summary>
    public async Task<FunnelAnalysisResponse> AnalyzeFunnelAsync(
        string funnelId,
        DateTime startDate,
        DateTime endDate)
    {
        var funnel = GetPredefinedFunnels().FirstOrDefault(f => f.Id == funnelId);
        if (funnel == null)
            throw new ArgumentException($"Funnel '{funnelId}' not found");

        // Get all events in the time range
        var events = await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .OrderBy(e => e.SessionId)
            .ThenBy(e => e.Timestamp)
            .ToListAsync();

        // Group events by session
        var sessionEvents = events
            .GroupBy(e => e.SessionId)
            .ToDictionary(g => g.Key, g => g.OrderBy(e => e.Timestamp).ToList());

        // Track which sessions reached each step
        var stepReachedSessions = new Dictionary<int, HashSet<string>>();
        var stepReachedTimes = new Dictionary<int, List<double>>(); // Time in seconds from funnel start

        for (int i = 0; i < funnel.Steps.Count; i++)
        {
            stepReachedSessions[i] = new HashSet<string>();
            stepReachedTimes[i] = new List<double>();
        }

        // Analyze each session
        foreach (var (sessionId, sessionEventList) in sessionEvents)
        {
            var currentStep = 0;
            DateTime? funnelStartTime = null;

            foreach (var evt in sessionEventList)
            {
                if (currentStep >= funnel.Steps.Count)
                    break; // Completed all steps

                var step = funnel.Steps[currentStep];

                // Check if this event satisfies the current step
                if (EventMatchesStep(evt, step))
                {
                    stepReachedSessions[currentStep].Add(sessionId);
                    
                    if (currentStep == 0)
                    {
                        funnelStartTime = evt.Timestamp;
                        stepReachedTimes[currentStep].Add(0); // First step is always 0 seconds
                    }
                    else if (funnelStartTime.HasValue)
                    {
                        var timeDiff = (evt.Timestamp - funnelStartTime.Value).TotalSeconds;
                        stepReachedTimes[currentStep].Add(timeDiff);
                    }

                    currentStep++;
                }
            }
        }

        // Calculate step results
        var stepResults = new List<FunnelStepResult>();
        var totalStarted = stepReachedSessions[0].Count;

        for (int i = 0; i < funnel.Steps.Count; i++)
        {
            var count = stepReachedSessions[i].Count;
            var previousCount = i > 0 ? stepReachedSessions[i - 1].Count : count;

            var conversionRate = previousCount > 0
                ? (decimal)count / previousCount * 100
                : 0;

            var dropOffRate = 100 - conversionRate;

            var percentOfTotal = totalStarted > 0
                ? (decimal)count / totalStarted * 100
                : 0;

            var avgTime = stepReachedTimes[i].Any()
                ? stepReachedTimes[i].Average()
                : (double?)null;

            stepResults.Add(new FunnelStepResult
            {
                StepName = funnel.Steps[i].Name,
                StepIndex = i,
                Count = count,
                ConversionRate = Math.Round(conversionRate, 2),
                DropOffRate = Math.Round(dropOffRate, 2),
                PercentOfTotal = Math.Round(percentOfTotal, 2),
                AverageTimeToReach = avgTime.HasValue ? Math.Round(avgTime.Value, 2) : null
            });
        }

        var totalCompleted = funnel.Steps.Count > 0
            ? stepReachedSessions[funnel.Steps.Count - 1].Count
            : 0;

        var overallConversionRate = totalStarted > 0
            ? (decimal)totalCompleted / totalStarted * 100
            : 0;

        return new FunnelAnalysisResponse
        {
            Funnel = funnel,
            StepResults = stepResults,
            StartDate = startDate,
            EndDate = endDate,
            OverallConversionRate = Math.Round(overallConversionRate, 2),
            TotalStarted = totalStarted,
            TotalCompleted = totalCompleted
        };
    }

    /// <summary>
    /// Check if an event matches a funnel step criteria
    /// </summary>
    private bool EventMatchesStep(Domain.Aggregates.UserJourneyEvent evt, FunnelStep step)
    {
        // Check event type
        if (!step.EventTypes.Contains(evt.EventType))
            return false;

        // Check page path pattern if specified
        if (!string.IsNullOrWhiteSpace(step.PagePathPattern))
        {
            var pattern = step.PagePathPattern;
            if (pattern.EndsWith("*"))
            {
                // Wildcard match
                var prefix = pattern.TrimEnd('*');
                if (!evt.PagePath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            else
            {
                // Exact match
                if (!evt.PagePath.Equals(pattern, StringComparison.OrdinalIgnoreCase))
                    return false;
            }
        }

        // Check action if specified
        if (!string.IsNullOrWhiteSpace(step.Action) &&
            !string.Equals(evt.Action, step.Action, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Get funnel comparison for multiple time periods
    /// </summary>
    public async Task<List<FunnelAnalysisResponse>> CompareFunnelPeriodsAsync(
        string funnelId,
        List<(DateTime Start, DateTime End)> periods)
    {
        var results = new List<FunnelAnalysisResponse>();

        foreach (var (start, end) in periods)
        {
            var analysis = await AnalyzeFunnelAsync(funnelId, start, end);
            results.Add(analysis);
        }

        return results;
    }
}
