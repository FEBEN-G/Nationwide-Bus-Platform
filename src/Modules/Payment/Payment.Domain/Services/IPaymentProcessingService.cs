using Ticketing.Domain.ValueObjects;

namespace Payment.Domain.Services;

public interface IPaymentProcessingService
{
    Task CreatePaymentForBookingAsync(Guid bookingId, Guid passengerId, Money amount);
    Task ProcessPaymentsAsync(); // Background job hook if needed
}
