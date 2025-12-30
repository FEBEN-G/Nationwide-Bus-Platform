using BusPlatform.Shared.Infrastructure.Messaging;
using BusPlatform.Shared.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Payment.Domain.Services;
using Ticketing.Domain.ValueObjects;

namespace Payment.Infrastructure.EventHandlers;

public class BookingConfirmedEventHandler : IIntegrationEventHandler<BookingConfirmed>
{
    private readonly IPaymentProcessingService _paymentService;
    private readonly ILogger<BookingConfirmedEventHandler> _logger;
    
    public BookingConfirmedEventHandler(
        IPaymentProcessingService paymentService,
        ILogger<BookingConfirmedEventHandler> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }
    
    public async Task Handle(BookingConfirmed @event)
    {
        _logger.LogInformation("Processing payment for booking {BookingId}", @event.BookingId);
        
        // Create payment transaction for the booking
        var money = new Ticketing.Domain.ValueObjects.Money(@event.Amount, @event.Currency);
        await _paymentService.CreatePaymentForBookingAsync(
            @event.BookingId,
            @event.PassengerId,
            money);
    }
}
