using BusPlatform.Shared.Infrastructure.Outbox;
using System.Text.Json;
using Payment.Domain.Aggregates;
using Payment.Domain.DomainEvents;
using Payment.Domain.Interfaces.IRepositories;
using Payment.Domain.Services;
using Payment.Domain.ValueObjects;
using Ticketing.Domain.ValueObjects;

namespace Payment.Infrastructure.Services;

public class PaymentApplicationService : IPaymentProcessingService
{
    private readonly IPaymentRepository _repository;
    private readonly IOutboxRepository _outboxRepository;

    public PaymentApplicationService(IPaymentRepository repository, IOutboxRepository outboxRepository)
    {
        _repository = repository;
        _outboxRepository = outboxRepository;
    }

    public async Task CreatePaymentForBookingAsync(Guid bookingId, Guid passengerId, Money amount)
    {
        // For now, create a dummy payment with default method (Integration Test flow)
        // In real world, this might be triggered by UI ensuring method is selected, 
        // OR here we create "Pending" transaction waiting for user to pay.
        
        var paymentMethod = new PaymentMethod("CreditCard", "Stripe", "1234");
        var transaction = new PaymentTransaction(bookingId, passengerId, amount, paymentMethod, "REF-" + Guid.NewGuid());
        
        // Save Transaction
        await _repository.AddAsync(transaction);
        
        // Save Domain Events to Outbox
        foreach (var @event in transaction.DomainEvents)
        {
            var content = JsonSerializer.Serialize(@event, @event.GetType());
            var outboxMessage = new OutboxMessage(@event.GetType().FullName!, content);
            await _outboxRepository.AddAsync(outboxMessage);
        }
        
        await _outboxRepository.SaveChangesAsync();
    }

    public Task ProcessPaymentsAsync()
    {
        // Placeholder for background processing or batch jobs
        return Task.CompletedTask;
    }
}
