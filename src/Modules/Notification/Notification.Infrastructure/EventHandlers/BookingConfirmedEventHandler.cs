using BusPlatform.Shared.Infrastructure.Messaging;
using BusPlatform.Shared.IntegrationEvents; // For BookingConfirmed
using Notification.Domain.Services;
using Notification.Domain.ValueObjects;

namespace Notification.Infrastructure.EventHandlers;

public class BookingConfirmedEventHandler : IIntegrationEventHandler<BookingConfirmed>
{
    private readonly INotificationService _notificationService;

    public BookingConfirmedEventHandler(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task Handle(BookingConfirmed @event)
    {
        var title = "Booking Confirmed!";
        var message = $"Your booking {@event.BookingId} has been confirmed. Amount: {@event.Amount} {@event.Currency}";
        
        await _notificationService.SendNotificationAsync(
            @event.PassengerId,
            title,
            message,
            NotificationType.BookingConfirmed(),
            @event.BookingId,
            "Booking",
            new List<NotificationChannel> { NotificationChannel.Email(), NotificationChannel.InApp() }
        );
    }
}
