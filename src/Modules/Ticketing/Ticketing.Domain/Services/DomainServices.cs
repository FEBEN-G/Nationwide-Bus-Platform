using Ticketing.Domain.Aggregates;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.Services;

public interface IBookingService
{
    Task<Booking> CreateBookingAsync(Guid customerId, Guid tripId, List<SeatNumber> seats);
}

public class SeatAllocationService
{
    // Domain service for complex seat allocation logic if needed
    // E.g. finding adjacent seats, etc.
    public bool AreSeatsAvailable(Trip trip, IEnumerable<SeatNumber> seats)
    {
        // Implementation logic
        return true; 
    }
}
