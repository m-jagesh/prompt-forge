using Microsoft.Extensions.Logging;
using PromptVault.Domain.Events;
using PromptVault.Infrastructure.Persistence;

namespace PromptVault.Infrastructure.EventHandlers;

/// <summary>
/// Handles prompt view-related domain events.
/// Creates PromptView tracking entries when prompts are viewed for analytics.
/// </summary>
public class PromptViewEventHandler
{
    private readonly PromptVaultDbContext _context;
    private readonly ILogger<PromptViewEventHandler> _logger;

    public PromptViewEventHandler(
        PromptVaultDbContext context,
        ILogger<PromptViewEventHandler> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Handles PromptViewedEvent by creating a PromptView tracking entry.
    /// Only creates entry if unique (PromptId + SessionId combination doesn't exist).
    /// </summary>
    public async Task HandlePromptViewedAsync(PromptViewedEvent @event, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Handling PromptViewedEvent: Prompt {PromptId} viewed by session {SessionId}, new view count: {ViewCount}",
            @event.PromptId,
            @event.ViewerSessionId,
            @event.NewViewCount);

        try
        {
            // Create PromptView entry for analytics
            // The database has a unique constraint on (PromptId, SessionId)
            // so duplicate views from same session will be prevented at DB level
            var promptView = new PromptView
            {
                Id = Guid.NewGuid(),
                PromptId = @event.PromptId.Value,
                SessionId = @event.ViewerSessionId,
                ViewedAt = DateTime.UtcNow,
                UserId = null, // TODO: Get from HttpContext if user is authenticated
                IpAddress = null, // TODO: Get from HttpContext
                UserAgent = null  // TODO: Get from HttpContext
            };

            await _context.PromptViews.AddAsync(promptView, cancellationToken);
            
            _logger.LogDebug(
                "Created PromptView entry: Id={ViewId}, PromptId={PromptId}, SessionId={SessionId}",
                promptView.Id,
                promptView.PromptId,
                promptView.SessionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create PromptView entry for Prompt {PromptId} and Session {SessionId}",
                @event.PromptId,
                @event.ViewerSessionId);
            
            // Don't throw - we don't want to fail the whole operation if view tracking fails
            // The view counter in Prompt aggregate has already been updated
        }
    }
}
