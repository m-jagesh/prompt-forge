using Microsoft.EntityFrameworkCore;
using PromptVault.Contracts.JourneyTracking;
using PromptVault.Contracts.JourneyTracking.Responses;
using PromptVault.Infrastructure.Persistence;

using PathAnalysisResponse = PromptVault.Contracts.JourneyTracking.Responses.PathAnalysisResponse;
using UserPath = PromptVault.Contracts.JourneyTracking.Responses.UserPath;
using SessionMetricsResponse = PromptVault.Contracts.JourneyTracking.Responses.SessionMetricsResponse;
using SankeyDiagramResponse = PromptVault.Contracts.JourneyTracking.Responses.SankeyDiagramResponse;
using SankeyNode = PromptVault.Contracts.JourneyTracking.Responses.SankeyNode;
using SankeyLink = PromptVault.Contracts.JourneyTracking.Responses.SankeyLink;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for analyzing user paths and session metrics
/// v1.5: User Journey Tracking - Phase 3 (Nov 8, 2025)
/// </summary>
public class PathAnalysisService
{
    private readonly PromptVaultDbContext _context;

    public PathAnalysisService(PromptVaultDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get top common user paths
    /// </summary>
    public async Task<PathAnalysisResponse> GetTopPathsAsync(
        DateTime startDate,
        DateTime endDate,
        int maxPaths = 10,
        int minPathLength = 2,
        int maxPathLength = 10)
    {
        // Get all page view events in range
        var pageViews = await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate && 
                       e.Timestamp <= endDate &&
                       (e.EventType == "page_view" || e.EventType == "prompt_view"))
            .OrderBy(e => e.SessionId)
            .ThenBy(e => e.Timestamp)
            .Select(e => new
            {
                e.SessionId,
                e.PagePath,
                e.Timestamp
            })
            .ToListAsync();

        // Group by session and create path sequences
        var sessionPaths = pageViews
            .GroupBy(e => e.SessionId)
            .Select(g => new
            {
                SessionId = g.Key,
                Pages = g.OrderBy(e => e.Timestamp).Select(e => NormalizePath(e.PagePath)).ToList(),
                StartTime = g.Min(e => e.Timestamp),
                EndTime = g.Max(e => e.Timestamp)
            })
            .Where(s => s.Pages.Count >= minPathLength && s.Pages.Count <= maxPathLength)
            .ToList();

        var totalSessions = sessionPaths.Count;

        // Group identical paths
        var pathGroups = sessionPaths
            .GroupBy(s => string.Join(" → ", s.Pages))
            .Select(g => new
            {
                PathKey = g.Key,
                Sequence = g.First().Pages,
                Count = g.Count(),
                AvgDuration = g.Average(s => (s.EndTime - s.StartTime).TotalSeconds)
            })
            .OrderByDescending(p => p.Count)
            .Take(maxPaths)
            .ToList();

        var topPaths = pathGroups.Select(p => new UserPath
        {
            Sequence = p.Sequence,
            Count = p.Count,
            Percentage = totalSessions > 0 ? Math.Round((decimal)p.Count / totalSessions * 100, 2) : 0,
            AverageDuration = Math.Round(p.AvgDuration, 2)
        }).ToList();

        return new PathAnalysisResponse
        {
            TopPaths = topPaths,
            TotalSessions = totalSessions,
            StartDate = startDate,
            EndDate = endDate
        };
    }

    /// <summary>
    /// Get session metrics
    /// </summary>
    public async Task<SessionMetricsResponse> GetSessionMetricsAsync(
        DateTime startDate,
        DateTime endDate)
    {
        var events = await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .OrderBy(e => e.SessionId)
            .ThenBy(e => e.Timestamp)
            .ToListAsync();

        var sessions = events
            .GroupBy(e => e.SessionId)
            .Select(g => new
            {
                SessionId = g.Key,
                PageViews = g.Where(e => e.EventType == "page_view" || e.EventType == "prompt_view").ToList(),
                StartTime = g.Min(e => e.Timestamp),
                EndTime = g.Max(e => e.Timestamp)
            })
            .Where(s => s.PageViews.Any())
            .ToList();

        var totalSessions = sessions.Count;
        if (totalSessions == 0)
        {
            return new SessionMetricsResponse
            {
                TotalSessions = 0,
                StartDate = startDate,
                EndDate = endDate
            };
        }

        // Calculate durations
        var durations = sessions
            .Select(s => (s.EndTime - s.StartTime).TotalSeconds)
            .OrderBy(d => d)
            .ToList();

        var avgDuration = durations.Average();
        var medianDuration = durations[durations.Count / 2];

        // Calculate page depths
        var pageDepths = sessions.Select(s => s.PageViews.Count).ToList();
        var avgDepth = pageDepths.Average();

        // Calculate bounce rate (single page sessions)
        var bouncedSessions = sessions.Count(s => s.PageViews.Count == 1);
        var bounceRate = Math.Round((decimal)bouncedSessions / totalSessions * 100, 2);

        // Duration distribution
        var durationDist = new Dictionary<string, int>
        {
            ["0-10s"] = durations.Count(d => d <= 10),
            ["10-30s"] = durations.Count(d => d > 10 && d <= 30),
            ["30-60s"] = durations.Count(d => d > 30 && d <= 60),
            ["1-5m"] = durations.Count(d => d > 60 && d <= 300),
            ["5-15m"] = durations.Count(d => d > 300 && d <= 900),
            ["15m+"] = durations.Count(d => d > 900)
        };

        // Depth distribution
        var depthDist = new Dictionary<string, int>
        {
            ["1 page"] = pageDepths.Count(d => d == 1),
            ["2-3 pages"] = pageDepths.Count(d => d >= 2 && d <= 3),
            ["4-5 pages"] = pageDepths.Count(d => d >= 4 && d <= 5),
            ["6-10 pages"] = pageDepths.Count(d => d >= 6 && d <= 10),
            ["11-20 pages"] = pageDepths.Count(d => d >= 11 && d <= 20),
            ["20+ pages"] = pageDepths.Count(d => d > 20)
        };

        return new SessionMetricsResponse
        {
            TotalSessions = totalSessions,
            AverageSessionDuration = Math.Round(avgDuration, 2),
            MedianSessionDuration = Math.Round(medianDuration, 2),
            AveragePageDepth = Math.Round(avgDepth, 2),
            BounceRate = bounceRate,
            BouncedSessions = bouncedSessions,
            DurationDistribution = durationDist,
            DepthDistribution = depthDist,
            StartDate = startDate,
            EndDate = endDate
        };
    }

    /// <summary>
    /// Get Sankey diagram data for path flow visualization
    /// </summary>
    public async Task<SankeyDiagramResponse> GetSankeyDataAsync(
        DateTime startDate,
        DateTime endDate,
        int maxDepth = 5)
    {
        // Get page view sequences
        var pageViews = await _context.UserJourneyEvents
            .Where(e => e.Timestamp >= startDate &&
                       e.Timestamp <= endDate &&
                       (e.EventType == "page_view" || e.EventType == "prompt_view"))
            .OrderBy(e => e.SessionId)
            .ThenBy(e => e.Timestamp)
            .Select(e => new { e.SessionId, e.PagePath, e.Timestamp })
            .ToListAsync();

        var sessions = pageViews
            .GroupBy(e => e.SessionId)
            .Select(g => g.OrderBy(e => e.Timestamp)
                .Take(maxDepth)
                .Select(e => NormalizePath(e.PagePath))
                .ToList())
            .Where(s => s.Count >= 2)
            .ToList();

        // Build node list (unique pages)
        var nodeSet = new HashSet<string>();
        foreach (var session in sessions)
        {
            foreach (var page in session)
            {
                nodeSet.Add(page);
            }
        }

        var nodes = nodeSet.Select(n => new SankeyNode { Name = n }).ToList();
        var nodeIndex = nodes.Select((n, i) => new { n.Name, Index = i })
            .ToDictionary(x => x.Name, x => x.Index);

        // Build links (transitions between pages)
        var linkDict = new Dictionary<(int, int), int>();
        
        foreach (var session in sessions)
        {
            for (int i = 0; i < session.Count - 1; i++)
            {
                var sourceIdx = nodeIndex[session[i]];
                var targetIdx = nodeIndex[session[i + 1]];
                var key = (sourceIdx, targetIdx);

                if (linkDict.ContainsKey(key))
                    linkDict[key]++;
                else
                    linkDict[key] = 1;
            }
        }

        var links = linkDict
            .Select(kvp => new SankeyLink
            {
                Source = kvp.Key.Item1,
                Target = kvp.Key.Item2,
                Value = kvp.Value
            })
            .OrderByDescending(l => l.Value)
            .Take(50) // Limit to top 50 links for performance
            .ToList();

        return new SankeyDiagramResponse
        {
            Nodes = nodes,
            Links = links,
            StartDate = startDate,
            EndDate = endDate
        };
    }

    /// <summary>
    /// Normalize page paths for better grouping
    /// </summary>
    private string NormalizePath(string pagePath)
    {
        // Normalize prompt detail pages
        if (pagePath.StartsWith("/prompt/") || pagePath.StartsWith("/prompts/"))
        {
            return "/prompt/[id]";
        }

        // Normalize search pages
        if (pagePath.StartsWith("/search"))
        {
            return "/search";
        }

        // Return as-is for other pages
        return pagePath;
    }
}
