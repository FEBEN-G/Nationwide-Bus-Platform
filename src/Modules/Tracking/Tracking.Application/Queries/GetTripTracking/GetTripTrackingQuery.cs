using MediatR;
using Tracking.Application.DTOs;
using Tracking.Domain.Interfaces.IRepositories;

namespace Tracking.Application.Queries.GetTripTracking;

public record GetTripTrackingQuery(Guid TripId) : IRequest<TripTrackingDTO?>;

public class GetTripTrackingQueryHandler : IRequestHandler<GetTripTrackingQuery, TripTrackingDTO?>
{
    private readonly ITripTrackingRepository _repository;
    public GetTripTrackingQueryHandler(ITripTrackingRepository repository) => _repository = repository;

    public async Task<TripTrackingDTO?> Handle(GetTripTrackingQuery request, CancellationToken cancellationToken)
    {
        var t = await _repository.GetByTripIdAsync(request.TripId);
        if (t == null) return null;

        return new TripTrackingDTO(
            t.TripId,
            t.CurrentLocation.Latitude,
            t.CurrentLocation.Longitude,
            t.Status.Value,
            t.ETA,
            t.Speed,
            (t.TotalDistance > 0 ? (t.DistanceCovered / t.TotalDistance) * 100 : 0),
            t.TrackingHistory.Select(h => new TrackingPointDTO(h.Timestamp, h.Location.Latitude, h.Location.Longitude, h.Speed)).ToList(),
            t.Stops.Select(s => new StopDTO(s.StopId, s.Name, s.Location.Latitude, s.Location.Longitude, s.ScheduledArrivalTime, s.ActualArrivalTime, s.IsCompleted)).ToList()
        );
    }
}
