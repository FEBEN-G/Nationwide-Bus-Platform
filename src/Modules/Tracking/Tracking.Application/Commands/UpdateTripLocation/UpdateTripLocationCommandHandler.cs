using MediatR;
using Tracking.Domain.Interfaces.IRepositories;
using Tracking.Domain.ValueObjects;

namespace Tracking.Application.Commands.UpdateTripLocation;

public class UpdateTripLocationCommandHandler : IRequestHandler<UpdateTripLocationCommand>
{
    private readonly ITripTrackingRepository _repository;

    public UpdateTripLocationCommandHandler(ITripTrackingRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(UpdateTripLocationCommand request, CancellationToken cancellationToken)
    {
        var tracking = await _repository.GetByTripIdAsync(request.TripId);
        if (tracking == null)
        {
            // In a real system, we'd either fail or initialize tracking if missing.
            // For now, if missing, we can't update.
            return;
        }

        var newLocation = new Location(request.Latitude, request.Longitude);
        tracking.UpdateLocation(newLocation, request.Speed, request.Altitude, request.Heading, request.Accuracy);
        
        await _repository.UpdateAsync(tracking);
    }
}
