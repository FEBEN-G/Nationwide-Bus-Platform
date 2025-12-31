using Microsoft.AspNetCore.SignalR;

namespace Tracking.Infrastructure.Services.Hubs;

public class TrackingHub : Hub
{
    public async Task JoinTripGroup(string tripId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, tripId);
    }

    public async Task LeaveTripGroup(string tripId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, tripId);
    }
}
