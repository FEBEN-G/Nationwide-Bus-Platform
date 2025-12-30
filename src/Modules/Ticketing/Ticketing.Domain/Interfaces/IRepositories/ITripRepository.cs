using Ticketing.Domain.Aggregates;

namespace Ticketing.Domain.Interfaces.IRepositories;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(Guid id);
    Task AddAsync(Trip trip);
    Task UpdateAsync(Trip trip);
    Task<IEnumerable<Trip>> GetAvailableTripsAsync(string origin, string destination, DateOnly date);
}
