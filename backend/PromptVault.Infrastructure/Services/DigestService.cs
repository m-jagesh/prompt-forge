using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PromptVault.Application.DTOs;
using PromptVault.Application.Interfaces;
using PromptVault.Application.Services;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// Service for generating weekly digest emails with aggregated user activity.
/// </summary>
public class DigestService : IDigestService
{
    private readonly PromptVaultDbContext _context;
    private readonly EmailQueueService _emailQueueService;
    private readonly IEmailTemplateService _templateService;
    private readonly ILogger<DigestService> _logger;
    private const int TopPromptsCount = 5;

    public DigestService(
        PromptVaultDbContext context,
        EmailQueueService emailQueueService,
        IEmailTemplateService templateService,
        ILogger<DigestService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _emailQueueService = emailQueueService ?? throw new ArgumentNullException(nameof(emailQueueService));
        _templateService = templateService ?? throw new ArgumentNullException(nameof(templateService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Generates a weekly digest for a specific user.
    /// </summary>
    public async Task<WeeklyDigestModel?> GenerateWeeklyDigestAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _context.Auth0Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("User {UserId} not found for weekly digest generation", userId);
            return null;
        }

        var oneWeekAgo = DateTime.UtcNow.AddDays(-7);

        // Get statistics for the week
        var newPromptsCount = await _context.Prompts
            .CountAsync(p => p.CreatedAt >= oneWeekAgo && p.IsVisible(), cancellationToken);

        var newCommentsCount = await _context.Comments
            .CountAsync(c => c.CreatedAt >= oneWeekAgo && !c.IsHidden, cancellationToken);

        // Get top prompts from the past week (by view count)
        var topPrompts = await _context.Prompts
            .AsNoTracking()
            .Where(p => p.IsVisible())
            .OrderByDescending(p => p.ViewCount)
            .Take(TopPromptsCount)
            .Select(p => new TopPromptItem
            {
                Title = p.Title.Value,
                Author = p.Ownership.OwnerName ?? "Anonymous",
                VoteCount = p.ViewCount,
                Url = $"https://promptvault.com/prompt/{p.Id.Value}"
            })
            .ToListAsync(cancellationToken);

        // Create digest model
        var digest = new WeeklyDigestModel
        {
            UserName = user.UserName ?? user.Email ?? "User",
            NewPromptsCount = newPromptsCount,
            NewCommentsCount = newCommentsCount,
            TopPrompts = topPrompts,
            ExploreUrl = "https://promptvault.com/prompts"
        };

        return digest;
    }

    /// <summary>
    /// Generates and queues weekly digests for all users who have opted in.
    /// </summary>
    public async Task<int> GenerateAndQueueAllWeeklyDigestsAsync(
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting weekly digest generation for all opted-in users");

        // Get all users who have opted in for weekly digests
        var usersOptedIn = await _context.NotificationPreferences
            .AsNoTracking()
            .Where(np => np.DigestsEnabled && np.DigestsFrequency == "Weekly")
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {Count} users opted in for weekly digests", usersOptedIn.Count);

        int queuedCount = 0;

        foreach (var preference in usersOptedIn)
        {
            try
            {
                // Get user information
                var user = await _context.Auth0Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == preference.UserId, cancellationToken);

                if (user == null || string.IsNullOrEmpty(user.Email))
                {
                    continue;
                }
                // Generate digest for user
                var digest = await GenerateWeeklyDigestAsync(preference.UserId, cancellationToken);

                if (digest == null)
                {
                    _logger.LogWarning("Could not generate digest for user {UserId}", preference.UserId);
                    continue;
                }

                // Render email template
                var (htmlBody, textBody) = await _templateService.RenderEmailTemplateAsync(
                    "WeeklyDigest",
                    digest,
                    cancellationToken);

                // Queue the email
                var message = new EmailMessage
                {
                    To = user.Email,
                    Subject = "📊 Your Weekly PromptVault Digest",
                    BodyHtml = htmlBody,
                    BodyText = textBody,
                    TemplateName = "WeeklyDigest",
                    IsHighPriority = false // Normal priority
                };

                var queueId = await _emailQueueService.QueueEmailAsync(message, cancellationToken);

                queuedCount++;

                _logger.LogDebug("Queued weekly digest for user {UserId} ({Email}) with queue ID {QueueId}",
                    preference.UserId, user.Email, queueId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to queue weekly digest for user {UserId}", preference.UserId);
                // Continue with other users even if one fails
            }
        }

        _logger.LogInformation("Successfully queued {QueuedCount} weekly digests out of {TotalCount} users",
            queuedCount, usersOptedIn.Count);

        return queuedCount;
    }
}
