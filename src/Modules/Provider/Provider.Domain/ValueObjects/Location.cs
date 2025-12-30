using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Provider.Domain.ValueObjects;

public class Location : ValueObject
{
    public string Name { get; private set; } = default!;
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string Address { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public string State { get; private set; } = default!;

    private Location() { }

    public Location(string name, double latitude, double longitude, string address, string city, string state)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Location name is required");
            
        // Basic lat/long validation
        if (latitude < -90 || latitude > 90)
            throw new DomainException("Invalid latitude");
        if (longitude < -180 || longitude > 180)
            throw new DomainException("Invalid longitude");

        Name = name;
        Latitude = latitude;
        Longitude = longitude;
        Address = address;
        City = city;
        State = state;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Latitude;
        yield return Longitude;
        yield return Address;
        yield return City;
        yield return State;
    }
}
