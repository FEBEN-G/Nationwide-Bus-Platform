using Support.Domain.Aggregates;

namespace Support.Domain.Interfaces.IRepositories;

public interface IDisputeRepository
{
    Task<Dispute?> GetByIdAsync(Guid id);
    Task<IEnumerable<Dispute>> GetByPassengerIdAsync(Guid passengerId);
    Task<IEnumerable<Dispute>> GetOpenDisputesAsync();
    Task AddAsync(Dispute dispute);
    Task UpdateAsync(Dispute dispute);
}
