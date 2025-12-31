using Microsoft.AspNetCore.SignalR;
using Tracking.Infrastructure.Services.Hubs;

namespace Tracking.Infrastructure.Services;

public interface ISignalRService
{
    Task SendLocationUpdateAsync(Guid tripId, object locationUpdate);
}

public class SignalRService : ISignalRService
{
    private readonly IHubContext<TrackingHub> _hubContext;

    public SignalRService(IHubContext<TrackingHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendLocationUpdateAsync(Guid tripId, object locationUpdate)
    {
        await _hubContext.Clients.Group(tripId.ToString()).SendAsync("ReceiveLocationUpdate", locationUpdate);
    }
}
