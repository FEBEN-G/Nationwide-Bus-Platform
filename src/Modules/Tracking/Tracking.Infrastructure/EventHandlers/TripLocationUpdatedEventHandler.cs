using MediatR;
using Tracking.Domain.DomainEvents;
using Tracking.Infrastructure.Services;

namespace Tracking.Infrastructure.EventHandlers;

public class TripLocationUpdatedEventHandler : INotificationHandler<TripLocationUpdated>
{
    private readonly ISignalRService _signalRService;
    public TripLocationUpdatedEventHandler(ISignalRService signalRService) => _signalRService = signalRService;

    public async Task Handle(TripLocationUpdated notification, CancellationToken cancellationToken)
    {
        await _signalRService.SendLocationUpdateAsync(notification.TripId, new
        {
            notification.TripId,
            notification.NewLocation.Latitude,
            notification.NewLocation.Longitude,
            notification.Speed,
            notification.ETA
        });
    }
}
