using ProviderAggregate = Provider.Domain.Aggregates.Provider;

namespace Provider.Domain.Interfaces;

public interface IProviderRepository
{
    Task<ProviderAggregate> GetByIdAsync(Guid id);
    Task<ProviderAggregate?> GetByOwnerIdAsync(Guid ownerId);
    Task AddAsync(ProviderAggregate provider);
    Task UpdateAsync(ProviderAggregate provider);
}
