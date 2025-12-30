using Microsoft.EntityFrameworkCore;
using Notification.Domain.Interfaces.IRepositories;

namespace Notification.Infrastructure.Persistence.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Aggregates.Notification?> GetByIdAsync(Guid id)
    {
        return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
    }

    public async Task<IEnumerable<Domain.Aggregates.Notification>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Notifications.Where(n => n.UserId == userId).ToListAsync();
    }
    
    public async Task<IEnumerable<Domain.Aggregates.Notification>> GetPendingNotificationsAsync()
    {
        return await _context.Notifications
            .Where(n => n.Status.Value == "Pending")
            .ToListAsync();
    }

    public async Task AddAsync(Domain.Aggregates.Notification notification)
    {
        await _context.Notifications.AddAsync(notification);
    }

    public async Task UpdateAsync(Domain.Aggregates.Notification notification)
    {
        _context.Notifications.Update(notification);
        await Task.CompletedTask;
    }
}
