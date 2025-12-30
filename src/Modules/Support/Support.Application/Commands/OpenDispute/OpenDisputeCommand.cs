using MediatR;
using Support.Domain.ValueObjects;
using FluentValidation;

namespace Support.Application.Commands.OpenDispute;

public record OpenDisputeCommand(Guid BookingId, Guid PassengerId, string Reason, string Description) : IRequest<Guid>;

public class OpenDisputeCommandValidator : AbstractValidator<OpenDisputeCommand>
{
    public OpenDisputeCommandValidator()
    {
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.PassengerId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
    }
}
