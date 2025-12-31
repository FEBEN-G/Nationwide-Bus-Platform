using BusPlatform.Shared.Domain.Common;

namespace Tracking.Domain.ValueObjects;

public class TrackingPoint : ValueObject
{
    public DateTime Timestamp { get; private set; }
    public Location Location { get; private set; }
    public decimal Speed { get; private set; }
    public decimal? Altitude { get; private set; }
    public decimal? Heading { get; private set; }
    public decimal? Accuracy { get; private set; }

    private TrackingPoint() { }

    public TrackingPoint(DateTime timestamp, Location location, decimal speed, 
                        decimal? altitude = null, decimal? heading = null, decimal? accuracy = null)
    {
        Timestamp = timestamp;
        Location = location;
        Speed = speed;
        Altitude = altitude;
        Heading = heading;
        Accuracy = accuracy;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Timestamp;
        yield return Location;
        yield return Speed;
    }
}
