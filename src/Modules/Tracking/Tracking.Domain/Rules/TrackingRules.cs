using BusPlatform.Shared.Domain.Common;
using Tracking.Domain.ValueObjects;

namespace Tracking.Domain.Rules;

public class TripTrackingMustHaveValidLocationRule : IBusinessRule
{
    private readonly Location _location;
    public TripTrackingMustHaveValidLocationRule(Location location) => _location = location;
    public bool IsBroken() => _location == null;
    public string Message => "Initial location is required.";
}

public class TripTrackingMustHaveFutureETARule : IBusinessRule
{
    private readonly DateTime _eta;
    public TripTrackingMustHaveFutureETARule(DateTime eta) => _eta = eta;
    public bool IsBroken() => _eta <= DateTime.UtcNow;
    public string Message => "Initial ETA must be in the future.";
}

public class LocationUpdateMustBeValidRule : IBusinessRule
{
    private readonly Location _newLocation;
    private readonly DateTime _lastUpdated;
    
    public LocationUpdateMustBeValidRule(Location newLocation, DateTime lastUpdated)
    {
        _newLocation = newLocation;
        _lastUpdated = lastUpdated;
    }
    
    public bool IsBroken()
    {
        // Allow updates only if at least 10 seconds have passed (Relaxed from 30 for testing/demo)
        return (DateTime.UtcNow - _lastUpdated).TotalSeconds < 10;
    }
    
    public string Message => "Location update frequency is too high. Minimum 10 seconds interval.";
}

public class SpeedMustBeRealisticRule : IBusinessRule
{
    private readonly decimal _speed;
    public SpeedMustBeRealisticRule(decimal speed) => _speed = speed;
    public bool IsBroken() => _speed < 0 || _speed > 150; // 0-150 km/h
    public string Message => "Speed must be between 0 and 150 km/h.";
}
