using MediatR;
using Payment.Domain.Interfaces.IRepositories;
using BusPlatform.Shared.Domain.Exceptions;

namespace Payment.Application.Commands.ProcessPayment;

public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand, bool>
{
    private readonly IPaymentRepository _repository;

    public ProcessPaymentCommandHandler(IPaymentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _repository.GetByIdAsync(request.PaymentId);
        if (payment == null)
            throw new NotFoundException($"Payment {request.PaymentId} not found");

        // Simulate processing flow
        payment.Process();
        
        // Simulate Gateway Interaction (Success)
        // In real app, call IPaymentGatewayService
        
        var transactionId = Guid.NewGuid().ToString("N");
        payment.Complete(transactionId);

        await _repository.UpdateAsync(payment);
        
        return true;
    }
}
