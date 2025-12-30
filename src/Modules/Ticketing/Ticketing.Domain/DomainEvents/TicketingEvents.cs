using BusPlatform.Shared.Domain.Events;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.DomainEvents;

public record BookingCreated(Guid BookingId, Guid CustomerId, Guid TripId, DateTime CreatedAt) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(BookingCreated);
}

public record SeatReserved(Guid TripId, string SeatNumber, Guid BookingId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(SeatReserved);
}

public record TicketIssued(Guid TicketId, Guid BookingId, string SeatNumber) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(TicketIssued);
}

public record TripScheduled(Guid TripId, string Origin, string Destination, DateTime DepartureTime) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(TripScheduled);
}
