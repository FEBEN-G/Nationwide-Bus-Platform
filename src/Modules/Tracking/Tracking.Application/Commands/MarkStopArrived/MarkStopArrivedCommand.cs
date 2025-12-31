using MediatR;
using Tracking.Domain.Interfaces.IRepositories;

namespace Tracking.Application.Commands.MarkStopArrived;

public record MarkStopArrivedCommand(Guid TripId, Guid StopId, DateTime ArrivalTime) : IRequest;

public class MarkStopArrivedCommandHandler : IRequestHandler<MarkStopArrivedCommand>
{
    private readonly ITripTrackingRepository _repository;
    public MarkStopArrivedCommandHandler(ITripTrackingRepository repository) => _repository = repository;

    public async Task Handle(MarkStopArrivedCommand request, CancellationToken cancellationToken)
    {
        var tracking = await _repository.GetByTripIdAsync(request.TripId);
        if (tracking == null) return;
        tracking.MarkStopArrived(request.StopId, request.ArrivalTime);
        await _repository.UpdateAsync(tracking);
    }
}
