using Notification.Domain.Aggregates;
using Notification.Domain.Interfaces.IRepositories;
using Notification.Domain.Services;
using Notification.Domain.ValueObjects;

namespace Notification.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task SendNotificationAsync(Guid userId, string title, string message, 
        NotificationType type, Guid referenceId, string referenceType, 
        List<NotificationChannel> channels)
    {
        var notification = new Domain.Aggregates.Notification(
            userId, title, message, type, referenceId, referenceType, channels);

        // In a real app, we might check user preferences here to filter channels.
        
        await _repository.AddAsync(notification);
        
        // We don't save changes here usually if strictly following Unit of Work in CommandHandler, 
        // but if this is called from Event Handler which executes independently, we might need to.
        // Assuming UnitOfWork is handled by the caller/pipeline.
    }
}
