using MediatR;
using Tracking.Application.DTOs;
using Tracking.Domain.Interfaces.IRepositories;

namespace Tracking.Application.Queries.GetTripETA;

public record GetTripETAQuery(Guid TripId) : IRequest<ETADTO?>;

public class GetTripETAQueryHandler : IRequestHandler<GetTripETAQuery, ETADTO?>
{
    private readonly ITripTrackingRepository _repository;
    public GetTripETAQueryHandler(ITripTrackingRepository repository) => _repository = repository;

    public async Task<ETADTO?> Handle(GetTripETAQuery request, CancellationToken cancellationToken)
    {
        var t = await _repository.GetByTripIdAsync(request.TripId);
        if (t == null) return null;

        return new ETADTO(t.TripId, t.ETA, t.Delay, t.IsOnTime);
    }
}
