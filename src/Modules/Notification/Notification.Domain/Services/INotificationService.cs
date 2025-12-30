using Notification.Domain.ValueObjects;

namespace Notification.Domain.Services;

public interface INotificationService
{
    Task SendNotificationAsync(Guid userId, string title, string message, 
        NotificationType type, Guid referenceId, string referenceType, 
        List<NotificationChannel> channels);
}
