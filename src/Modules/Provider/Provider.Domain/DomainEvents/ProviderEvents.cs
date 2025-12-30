using BusPlatform.Shared.Domain.Events;
using Provider.Domain.ValueObjects;

namespace Provider.Domain.DomainEvents;

public record BusRegistered(Guid ProviderId, Guid BusId, string RegistrationNumber) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(BusRegistered);
}

public record RouteCreated(Guid ProviderId, Guid RouteId, string Name, Location Origin, Location Destination) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(RouteCreated);
}
