using BusPlatform.Shared.IntegrationEvents;
using BusPlatform.Shared.Domain.Events;
using Support.Domain.ValueObjects;

namespace Support.Domain.DomainEvents;

public record DisputeOpened(Guid DisputeId, Guid BookingId, Guid PassengerId, DisputeReason Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeOpened);
}

public record DisputeMessageAdded(Guid DisputeId, Guid MessageId, SenderRole Sender) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeMessageAdded);
}

public record DisputeResolved(Guid DisputeId, Guid BookingId, Guid PassengerId, string Resolution) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeResolved);
}

public record DisputeRejected(Guid DisputeId, Guid BookingId, Guid PassengerId, string Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeRejected);
}

public record DisputeEscalated(Guid DisputeId, Guid BookingId, Guid PassengerId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeEscalated);
}

public record DisputeReopened(Guid DisputeId, Guid BookingId, Guid PassengerId, string Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(DisputeReopened);
}

// Integration Event Trigger (Internal Domain Event acting as trigger if needed, or direct Integration Event)
// Here we are reusing the Shared Kernel's Integration Event for Refund, 
// OR we should define a NEW Domain Event that the Infrastructure Layer listens to and then publishes the Integration Event.
// Ideally: Domain Event -> Handler -> Integration Event
// For simplicity in this prompt's context, we'll assume the Aggregate adds a RefundRequested Domain Event
// (We need to define RefundRequested in Support Domain or reuse if possible, but better to define local event mapping).

public record RefundTriggered(Guid DisputeId, Guid BookingId, Guid PassengerId, DisputeReason Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(RefundTriggered);
}
