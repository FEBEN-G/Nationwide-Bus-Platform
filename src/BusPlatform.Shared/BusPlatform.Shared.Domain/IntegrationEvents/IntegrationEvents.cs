namespace BusPlatform.Shared.IntegrationEvents;

public record BookingCreated(Guid BookingId, Guid PassengerId, decimal Amount, DateTime CreatedAt) : IntegrationEvent(Guid.NewGuid(), DateTime.UtcNow);

public record PaymentCompleted(Guid PaymentId, Guid BookingId, decimal Amount, DateTime CompletedAt) : IntegrationEvent(Guid.NewGuid(), DateTime.UtcNow);
