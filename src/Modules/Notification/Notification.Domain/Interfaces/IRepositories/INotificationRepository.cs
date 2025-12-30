using NotificationAggregate = Notification.Domain.Aggregates.Notification;

namespace Notification.Domain.Interfaces.IRepositories;

public interface INotificationRepository
{
    Task<NotificationAggregate?> GetByIdAsync(Guid id);
    Task<IEnumerable<NotificationAggregate>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<NotificationAggregate>> GetPendingNotificationsAsync();
    Task AddAsync(NotificationAggregate notification);
    Task UpdateAsync(NotificationAggregate notification);
}
