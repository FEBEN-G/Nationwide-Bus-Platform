using Ticketing.Domain.Aggregates;

namespace Ticketing.Domain.Interfaces.IRepositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
}
