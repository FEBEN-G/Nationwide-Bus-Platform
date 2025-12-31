using Tracking.Domain.Aggregates;

namespace Tracking.Domain.Interfaces.IRepositories;

public interface ITripTrackingRepository
{
    Task<TripTracking?> GetByIdAsync(Guid id);
    Task<TripTracking?> GetByTripIdAsync(Guid tripId);
    Task AddAsync(TripTracking tracking);
    Task UpdateAsync(TripTracking tracking);
}
