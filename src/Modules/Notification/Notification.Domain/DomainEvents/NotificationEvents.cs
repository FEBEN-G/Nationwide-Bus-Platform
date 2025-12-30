using BusPlatform.Shared.Domain.Events;
using Notification.Domain.ValueObjects;

namespace Notification.Domain.DomainEvents;

public record NotificationCreated(Guid NotificationId, Guid UserId, NotificationType Type, Guid ReferenceId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(NotificationCreated);
}

public record NotificationSent(Guid NotificationId, Guid UserId, NotificationType Type, List<NotificationChannel> Channels) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(NotificationSent);
}

public record NotificationResent(Guid NotificationId, Guid UserId) : IDomainEvent
{
    public Guid EventId => Guid.NewGuid();
    public DateTime OccurredOn => DateTime.UtcNow;
    public string EventType => nameof(NotificationResent);
}
