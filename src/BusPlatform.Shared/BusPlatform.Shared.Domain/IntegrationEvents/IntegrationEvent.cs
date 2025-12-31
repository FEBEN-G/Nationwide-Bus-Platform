using MediatR;

namespace BusPlatform.Shared.IntegrationEvents;

public record IntegrationEvent(Guid Id, DateTime OccurredOn) : INotification
{
    // Common properties for all integration events
    // Id usually matches the Domain Event Id or is new
}
