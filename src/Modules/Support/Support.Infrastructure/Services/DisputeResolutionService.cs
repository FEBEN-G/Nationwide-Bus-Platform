using Support.Domain.Aggregates;
using Support.Domain.Interfaces.IRepositories;
using Support.Domain.Services;
using Support.Domain.ValueObjects;

namespace Support.Infrastructure.Services;

public class DisputeResolutionService : IDisputeResolutionService
{
    private readonly IDisputeRepository _repository;

    public DisputeResolutionService(IDisputeRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAutomaticDisputeAsync(Guid bookingId, Guid passengerId, DisputeReason reason, string description)
    {
        var dispute = new Dispute(bookingId, passengerId, reason, description);
        
        // Add a system note
        dispute.AddMessage(SenderRole.System(), "System auto-created this dispute due to failure event.", isInternal: true);
        
        await _repository.AddAsync(dispute);
    }
}
