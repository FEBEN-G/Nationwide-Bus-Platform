using BusPlatform.Shared.Domain.Events;
using Ticketing.Domain.ValueObjects;

namespace Payment.Domain.DomainEvents;

public record PaymentCreated(Guid PaymentId, Guid BookingId, Guid PassengerId, Money Amount) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(PaymentCreated);
}

public record PaymentProcessing(Guid PaymentId, Guid BookingId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(PaymentProcessing);
}

public record PaymentSucceeded(Guid PaymentId, Guid BookingId, Guid PassengerId, Money Amount) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(PaymentSucceeded);
}

public record PaymentFailed(Guid PaymentId, Guid BookingId, Guid PassengerId, string Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(PaymentFailed);
}

public record RefundRequested(Guid PaymentId, Guid RefundRequestId, Money Amount, string Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(RefundRequested);
}

public record RefundIssued(Guid PaymentId, Guid RefundRequestId, Money Amount) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(RefundIssued);
}
