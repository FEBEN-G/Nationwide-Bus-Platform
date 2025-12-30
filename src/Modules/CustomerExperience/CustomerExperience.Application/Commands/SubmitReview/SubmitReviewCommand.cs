using MediatR;
using CustomerExperience.Domain.ValueObjects;
using FluentValidation;

namespace CustomerExperience.Application.Commands.SubmitReview;

public record SubmitReviewCommand(Guid PassengerId, Guid TripId, Guid BookingId, int Rating, string Comment) : IRequest<Guid>;

public class SubmitReviewCommandValidator : AbstractValidator<SubmitReviewCommand>
{
    public SubmitReviewCommandValidator()
    {
        RuleFor(x => x.PassengerId).NotEmpty();
        RuleFor(x => x.TripId).NotEmpty();
        RuleFor(x => x.BookingId).NotEmpty();
        RuleFor(x => x.Rating).InclusiveBetween(1, 5);
        RuleFor(x => x.Comment).NotEmpty().MaximumLength(1000);
    }
}
