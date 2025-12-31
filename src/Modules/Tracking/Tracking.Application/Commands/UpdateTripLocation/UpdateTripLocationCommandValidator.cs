using FluentValidation;

namespace Tracking.Application.Commands.UpdateTripLocation;

public class UpdateTripLocationCommandValidator : AbstractValidator<UpdateTripLocationCommand>
{
    public UpdateTripLocationCommandValidator()
    {
        RuleFor(x => x.TripId).NotEmpty();
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.Speed).GreaterThanOrEqualTo(0);
    }
}
