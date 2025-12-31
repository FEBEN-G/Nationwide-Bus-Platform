using Microsoft.EntityFrameworkCore;
using Analytics.Domain.Aggregates;
using Analytics.Domain.Interfaces.IRepositories;

namespace Analytics.Infrastructure.Persistence.Repositories;

public class AnalyticsDashboardRepository : IAnalyticsDashboardRepository
{
    private readonly AnalyticsDbContext _context;
    public AnalyticsDashboardRepository(AnalyticsDbContext context) => _context = context;

    public async Task<AnalyticsDashboard?> GetByIdAsync(Guid id) => await _context.Dashboards.Include(x => x.Metrics).FirstOrDefaultAsync(x => x.Id == id);
    public async Task AddAsync(AnalyticsDashboard dashboard) { await _context.Dashboards.AddAsync(dashboard); await _context.SaveChangesAsync(); }
}
