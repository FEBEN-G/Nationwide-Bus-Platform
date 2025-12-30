namespace Notification.Application.DTOs;

public record NotificationDTO(Guid Id, string Title, string Message, string Type, string Status, DateTime CreatedAt);
