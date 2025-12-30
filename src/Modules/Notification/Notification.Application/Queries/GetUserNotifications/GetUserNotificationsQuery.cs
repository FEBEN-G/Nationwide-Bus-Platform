using MediatR;
using Notification.Application.DTOs;

namespace Notification.Application.Queries.GetUserNotifications;

public record GetUserNotificationsQuery(Guid UserId) : IRequest<IEnumerable<NotificationDTO>>;
