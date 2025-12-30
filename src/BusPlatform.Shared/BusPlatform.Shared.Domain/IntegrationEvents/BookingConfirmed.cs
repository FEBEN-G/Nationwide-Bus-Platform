
// using BusPlatform.Shared.Infrastructure.Messaging; Removed to fix circular dependency


namespace BusPlatform.Shared.IntegrationEvents;

// Defining in a "Shared Integration Events" namespace/folder within Shared Infrastructure or Domain
// Ideally this should be in a separate contract assembly but we'll put it in Shared for simplicity.

public record BookingConfirmed(Guid BookingId, Guid PassengerId, decimal Amount, string Currency) : IntegrationEvent(Guid.NewGuid(), DateTime.UtcNow);
