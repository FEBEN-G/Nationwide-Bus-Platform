using Tracking.Domain.ValueObjects;

namespace Tracking.Domain.Services;

public interface ITrackingService
{
    Task ProcessLocationUpdateAsync(Guid tripId, Location location, decimal speed);
}

public interface IETACalculationService
{
    DateTime CalculateETA(Location current, Location destination, decimal currentSpeed);
}
