using BusPlatform.Shared.Domain.Common;

namespace Tracking.Domain.ValueObjects;

public class TripStatus : ValueObject
{
    public string Value { get; private set; }

    private TripStatus() { }

    private TripStatus(string value)
    {
        Value = value;
    }

    public static TripStatus Scheduled() => new("Scheduled");
    public static TripStatus InProgress() => new("InProgress");
    public static TripStatus Delayed() => new("Delayed");
    public static TripStatus Arrived() => new("Arrived");
    public static TripStatus Cancelled() => new("Cancelled");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
