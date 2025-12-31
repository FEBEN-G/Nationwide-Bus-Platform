using Microsoft.EntityFrameworkCore;
using Fraud.Domain.Aggregates;
using Fraud.Domain.Interfaces.IRepositories;

namespace Fraud.Infrastructure.Persistence.Repositories;

public class FraudAlertRepository : IFraudAlertRepository
{
    private readonly FraudDbContext _context;
    public FraudAlertRepository(FraudDbContext context) => _context = context;

    public async Task<FraudAlert?> GetByIdAsync(Guid id) => await _context.FraudAlerts.FindAsync(id);
    public async Task AddAsync(FraudAlert alert) { await _context.FraudAlerts.AddAsync(alert); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(FraudAlert alert) { _context.FraudAlerts.Update(alert); await _context.SaveChangesAsync(); }
}
