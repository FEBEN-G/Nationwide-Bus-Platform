using Support.Domain.ValueObjects;

namespace Support.Domain.Services;

public interface IDisputeResolutionService
{
    Task CreateAutomaticDisputeAsync(Guid bookingId, Guid passengerId, DisputeReason reason, string description);
}
