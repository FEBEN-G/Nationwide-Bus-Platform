using BusPlatform.Shared.Domain.Events;
using CustomerExperience.Domain.ValueObjects;

namespace CustomerExperience.Domain.DomainEvents;

public record ReviewCreated(Guid ReviewId, Guid PassengerId, Guid TripId, Guid BookingId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(ReviewCreated);
}

public record ReviewSubmitted(Guid ReviewId, Guid PassengerId, Guid TripId, RatingValue Rating) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(ReviewSubmitted);
}

public record ReviewPublished(Guid ReviewId, Guid PassengerId, Guid TripId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(ReviewPublished);
}

public record ReviewUpdated(Guid ReviewId, Guid PassengerId, Guid TripId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(ReviewUpdated);
}

public record ReviewReported(Guid ReviewId, Guid PassengerId, Guid TripId, string Reason) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(ReviewReported);
}
