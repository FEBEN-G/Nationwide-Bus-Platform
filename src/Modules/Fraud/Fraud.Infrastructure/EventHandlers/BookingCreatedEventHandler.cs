using MediatR;
using BusPlatform.Shared.IntegrationEvents;
using Fraud.Application.Commands.DetectFraud;

namespace Fraud.Infrastructure.EventHandlers;

public class BookingCreatedEventHandler : INotificationHandler<BookingCreated>
{
    private readonly ISender _sender;
    public BookingCreatedEventHandler(ISender sender) => _sender = sender;

    public async Task Handle(BookingCreated notification, CancellationToken cancellationToken)
    {
        // Trigger fraud detection for new booking
        await _sender.Send(new DetectFraudCommand(
            notification.PassengerId, 
            notification.BookingId, 
            null, 
            notification.Amount, 
            null, 
            null));
    }
}
