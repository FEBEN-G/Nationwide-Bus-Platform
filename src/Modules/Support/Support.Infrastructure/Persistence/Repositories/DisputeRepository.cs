using Microsoft.EntityFrameworkCore;
using Support.Domain.Aggregates;
using Support.Domain.Interfaces.IRepositories;

namespace Support.Infrastructure.Persistence.Repositories;

public class DisputeRepository : IDisputeRepository
{
    private readonly SupportDbContext _context;

    public DisputeRepository(SupportDbContext context)
    {
        _context = context;
    }

    public async Task<Dispute?> GetByIdAsync(Guid id)
    {
        return await _context.Disputes
            .Include(d => d.Messages)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<IEnumerable<Dispute>> GetByPassengerIdAsync(Guid passengerId)
    {
        return await _context.Disputes
            .Where(d => d.PassengerId == passengerId)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Dispute>> GetOpenDisputesAsync()
    {
        return await _context.Disputes
            .Where(d => d.Status.Value == "Opened" || d.Status.Value == "InReview" || d.Status.Value == "Reopened" || d.Status.Value == "Escalated")
            .ToListAsync();
    }

    public async Task AddAsync(Dispute dispute)
    {
        await _context.Disputes.AddAsync(dispute);
    }

    public async Task UpdateAsync(Dispute dispute)
    {
        _context.Disputes.Update(dispute);
        await Task.CompletedTask;
    }
}
