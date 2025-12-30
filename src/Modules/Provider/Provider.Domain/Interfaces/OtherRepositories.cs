using Provider.Domain.Entities;

namespace Provider.Domain.Interfaces;

public interface IBusRepository
{
    Task<Bus?> GetByIdAsync(Guid id);
    Task AddAsync(Bus bus);
    Task<IEnumerable<Bus>> GetByProviderIdAsync(Guid providerId);
}

public interface IRouteRepository
{
    Task<Route?> GetByIdAsync(Guid id);
    Task AddAsync(Route route);
    Task<IEnumerable<Route>> GetByProviderIdAsync(Guid providerId);
}
