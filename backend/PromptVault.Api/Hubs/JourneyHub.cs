using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using PromptVault.Contracts.JourneyTracking;

namespace PromptVault.Api.Hubs;

/// <summary>
/// SignalR hub for real-time journey tracking updates
/// v1.5: Real-time Dashboard Enhancement (Nov 8, 2025)
/// </summary>
[Authorize(Policy = "AdminOnly")]
public class JourneyHub : Hub
{
    private readonly ILogger<JourneyHub> _logger;

    public JourneyHub(ILogger<JourneyHub> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Called when a client connects
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Admin connected to JourneyHub: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Admin disconnected from JourneyHub: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Broadcast a new journey event to all connected admins
    /// </summary>
    public async Task BroadcastEvent(JourneyEventResponse eventData)
    {
        await Clients.All.SendAsync("ReceiveEvent", eventData);
    }

    /// <summary>
    /// Broadcast updated metrics to all connected admins
    /// </summary>
    public async Task BroadcastMetrics(object metrics)
    {
        await Clients.All.SendAsync("ReceiveMetrics", metrics);
    }
}
