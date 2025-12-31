using Analytics.Domain.Aggregates;

namespace Analytics.Domain.Interfaces.IRepositories;

public interface IAnalyticsDashboardRepository
{
    Task<AnalyticsDashboard?> GetByIdAsync(Guid id);
    Task AddAsync(AnalyticsDashboard dashboard);
}
