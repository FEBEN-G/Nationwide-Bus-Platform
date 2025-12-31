using MediatR;
using Tracking.Domain.Interfaces.IRepositories;

namespace Tracking.Application.Commands.MarkStopDeparted;

public record MarkStopDepartedCommand(Guid TripId, Guid StopId, DateTime DepartureTime) : IRequest;

public class MarkStopDepartedCommandHandler : IRequestHandler<MarkStopDepartedCommand>
{
    private readonly ITripTrackingRepository _repository;
    public MarkStopDepartedCommandHandler(ITripTrackingRepository repository) => _repository = repository;

    public async Task Handle(MarkStopDepartedCommand request, CancellationToken cancellationToken)
    {
        var tracking = await _repository.GetByTripIdAsync(request.TripId);
        if (tracking == null) return;
        tracking.MarkStopDeparted(request.StopId, request.DepartureTime);
        await _repository.UpdateAsync(tracking);
    }
}
