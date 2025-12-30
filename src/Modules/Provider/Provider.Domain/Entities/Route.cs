using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Provider.Domain.ValueObjects;

namespace Provider.Domain.Entities;

public class Route : BaseEntity
{
    private readonly List<Location> _stops = new();

    public string Name { get; private set; } = default!;
    public Location Origin { get; private set; } = default!;
    public Location Destination { get; private set; } = default!;
    public TimeSpan EstimatedDuration { get; private set; }
    public double DistanceKm { get; private set; }
    public Guid ProviderId { get; private set; }
    
    public IReadOnlyCollection<Location> Stops => _stops.AsReadOnly();

    private Route() { }

    public Route(string name, Location origin, Location destination, TimeSpan estimatedDuration, double distanceKm, Guid providerId)
    {
        if(string.IsNullOrWhiteSpace(name)) throw new DomainException("Route name is required");
        if(estimatedDuration.TotalMinutes <= 0) throw new DomainException("Duration must be positive");

        Name = name;
        Origin = origin;
        Destination = destination;
        EstimatedDuration = estimatedDuration;
        DistanceKm = distanceKm;
        ProviderId = providerId;
    }

    public void AddStop(Location location)
    {
        if (_stops.Any(s => s == location)) return; // Prevent duplicates
        _stops.Add(location);
    }
}
