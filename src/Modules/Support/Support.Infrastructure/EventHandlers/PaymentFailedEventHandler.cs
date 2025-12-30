using BusPlatform.Shared.Infrastructure.Messaging;
using BusPlatform.Shared.IntegrationEvents;
using Support.Domain.Services;
using Support.Domain.ValueObjects;

namespace Support.Infrastructure.EventHandlers;

public class PaymentFailedEventHandler : IIntegrationEventHandler<PaymentFailed>
{
    private readonly IDisputeResolutionService _disputeService;

    public PaymentFailedEventHandler(IDisputeResolutionService disputeService)
    {
        _disputeService = disputeService;
    }

    public async Task Handle(PaymentFailed @event)
    {
        await _disputeService.CreateAutomaticDisputeAsync(
            @event.BookingId,
            @event.PassengerId,
            DisputeReason.PaymentIssue(),
            $"Payment failed: {@event.FailureReason}. Amount: {@event.Amount}");
    }
}
