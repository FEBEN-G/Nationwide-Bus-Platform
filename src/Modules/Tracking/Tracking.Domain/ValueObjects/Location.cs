using BusPlatform.Shared.Domain.Common;

namespace Tracking.Domain.ValueObjects;

public class Location : ValueObject
{
    public decimal Latitude { get; private set; }
    public decimal Longitude { get; private set; }
    public string? Address { get; private set; }

    private Location() { }

    public Location(decimal latitude, decimal longitude, string? address = null)
    {
        Latitude = latitude;
        Longitude = longitude;
        Address = address;
    }

    public decimal DistanceTo(Location other)
    {
        // Haversine formula simplified for calculation
        var d1 = (double)Latitude * (Math.PI / 180.0);
        var num1 = (double)Longitude * (Math.PI / 180.0);
        var d2 = (double)other.Latitude * (Math.PI / 180.0);
        var num2 = (double)other.Longitude * (Math.PI / 180.0) - num1;
        var d3 = Math.Pow(Math.Sin((d2 - d1) / 2.0), 2.0) + Math.Cos(d1) * Math.Cos(d2) * Math.Pow(Math.Sin(num2 / 2.0), 2.0);
        
        return (decimal)(6376.5 * (2.0 * Math.Atan2(Math.Sqrt(d3), Math.Sqrt(1.0 - d3))));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
}
