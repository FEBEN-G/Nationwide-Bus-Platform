using Microsoft.EntityFrameworkCore;

namespace BusPlatform.Shared.Infrastructure.Outbox;

public class EntityFrameworkOutboxRepository : IOutboxRepository
{
    private readonly OutboxDbContext _dbContext;

    public EntityFrameworkOutboxRepository(OutboxDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(OutboxMessage message)
    {
        await _dbContext.OutboxMessages.AddAsync(message);
    }

    public async Task<IEnumerable<OutboxMessage>> GetUnprocessedMessagesAsync(int batchSize = 20)
    {
        return await _dbContext.OutboxMessages
            .Where(m => m.ProcessedOn == null)
            .OrderBy(m => m.OccurredOn)
            .Take(batchSize)
            .ToListAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
