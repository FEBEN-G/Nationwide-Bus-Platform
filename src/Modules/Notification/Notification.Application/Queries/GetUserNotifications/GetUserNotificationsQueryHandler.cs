using MediatR;
using Notification.Application.DTOs;
using Notification.Domain.Interfaces.IRepositories;

namespace Notification.Application.Queries.GetUserNotifications;

public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, IEnumerable<NotificationDTO>>
{
    private readonly INotificationRepository _repository;

    public GetUserNotificationsQueryHandler(INotificationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<NotificationDTO>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _repository.GetByUserIdAsync(request.UserId);
        return notifications.Select(n => new NotificationDTO(n.Id, n.Title, n.Message, n.Type.Value, n.Status.Value, n.CreatedAt));
    }
}
