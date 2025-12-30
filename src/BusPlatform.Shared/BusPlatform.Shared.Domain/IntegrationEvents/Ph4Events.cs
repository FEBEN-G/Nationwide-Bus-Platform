namespace BusPlatform.Shared.IntegrationEvents;

public record TripCompleted(Guid TripId, DateTime CompletedAt) : IntegrationEvent(Guid.NewGuid(), DateTime.UtcNow);

public record PaymentFailed(Guid PaymentId, Guid BookingId, Guid PassengerId, string FailureReason, decimal Amount) : IntegrationEvent(Guid.NewGuid(), DateTime.UtcNow);
