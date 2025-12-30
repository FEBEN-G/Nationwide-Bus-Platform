using MediatR;
using FluentValidation;

namespace Payment.Application.Commands.ProcessPayment;

public record ProcessPaymentCommand(Guid PaymentId) : IRequest<bool>;

public class ProcessPaymentCommandValidator : AbstractValidator<ProcessPaymentCommand>
{
    public ProcessPaymentCommandValidator()
    {
        RuleFor(x => x.PaymentId).NotEmpty();
    }
}
