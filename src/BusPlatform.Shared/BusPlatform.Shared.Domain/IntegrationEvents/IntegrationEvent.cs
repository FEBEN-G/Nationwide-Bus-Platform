namespace BusPlatform.Shared.IntegrationEvents;

public record IntegrationEvent(Guid Id, DateTime OccurredOn)
{
    // Common properties for all integration events
    // Id usually matches the Domain Event Id or is new
}
