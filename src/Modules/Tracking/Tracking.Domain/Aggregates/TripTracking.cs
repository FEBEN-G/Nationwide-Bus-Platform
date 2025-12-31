using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Tracking.Domain.DomainEvents;
using Tracking.Domain.Rules;
using Tracking.Domain.ValueObjects;

namespace Tracking.Domain.Aggregates;

public class TripTracking : BaseAggregateRoot
{
    public Guid TripId { get; private set; }
    public Location CurrentLocation { get; private set; } = default!;
    public TripStatus Status { get; private set; } = default!;
    public DateTime LastUpdated { get; private set; }
    public DateTime ETA { get; private set; }
    public DateTime OriginalETA { get; private set; }
    public decimal Speed { get; private set; } // km/h
    public decimal DistanceCovered { get; private set; } // km
    public decimal TotalDistance { get; private set; } // km
    public Stop? NextStop { get; private set; }
    public TimeSpan Delay { get; private set; }
    public bool IsOnTime { get; private set; }
    
    private readonly List<TrackingPoint> _trackingHistory = new();
    private readonly List<Stop> _stops = new();
    
    public IReadOnlyCollection<TrackingPoint> TrackingHistory => _trackingHistory.AsReadOnly();
    public IReadOnlyCollection<Stop> Stops => _stops.AsReadOnly();
    
    private TripTracking() { }
    
    public TripTracking(Guid tripId, Location initialLocation, DateTime originalETA, 
                       decimal totalDistance, List<Stop> stops)
    {
        CheckRule(new TripTrackingMustHaveValidLocationRule(initialLocation));
        CheckRule(new TripTrackingMustHaveFutureETARule(originalETA));
        
        Id = Guid.NewGuid();
        TripId = tripId;
        CurrentLocation = initialLocation;
        Status = TripStatus.Scheduled();
        LastUpdated = DateTime.UtcNow;
        ETA = originalETA;
        OriginalETA = originalETA;
        TotalDistance = totalDistance;
        Speed = 0;
        DistanceCovered = 0;
        Delay = TimeSpan.Zero;
        IsOnTime = true;
        _stops.AddRange(stops);
        NextStop = _stops.FirstOrDefault();
        
        AddDomainEvent(new TripTrackingCreated(Id, tripId, initialLocation));
    }
    
    public void UpdateLocation(Location newLocation, decimal speed, decimal? altitude = null, 
                              decimal? heading = null, decimal? accuracy = null)
    {
        CheckRule(new LocationUpdateMustBeValidRule(newLocation, LastUpdated));
        CheckRule(new SpeedMustBeRealisticRule(speed));
        
        var previousLocation = CurrentLocation;
        CurrentLocation = newLocation;
        Speed = speed;
        LastUpdated = DateTime.UtcNow;
        
        // Calculate distance covered
        var distanceIncrement = previousLocation.DistanceTo(newLocation);
        DistanceCovered += distanceIncrement;
        
        // Add to history
        var trackingPoint = new TrackingPoint(LastUpdated, newLocation, speed, altitude, heading, accuracy);
        _trackingHistory.Add(trackingPoint);
        
        // Update status if moving
        if (speed > 0 && Status.Value == "Scheduled")
        {
            Status = TripStatus.InProgress();
        }
        
        // Calculate ETA
        RecalculateETA();
        
        // Check for delays
        CheckForDelays();
        
        // Check if approaching next stop
        CheckApproachingStop(newLocation);
        
        MarkAsUpdated();
        
        AddDomainEvent(new TripLocationUpdated(Id, TripId, newLocation, speed, ETA));
        
        // If delay > 15 minutes, raise alert
        if (Delay.TotalMinutes > 15 && IsOnTime)
        {
            IsOnTime = false;
            AddDomainEvent(new TripDelayed(Id, TripId, Delay));
        }
    }
    
    public void MarkStopArrived(Guid stopId, DateTime arrivalTime)
    {
        var stop = _stops.FirstOrDefault(s => s.StopId == stopId);
        if (stop == null)
            throw new DomainException($"Stop {stopId} not found");
        
        stop.MarkArrived(arrivalTime);
        NextStop = _stops.FirstOrDefault(s => !s.IsCompleted && s.StopId != stopId);
        
        MarkAsUpdated();
        
        AddDomainEvent(new StopArrived(Id, TripId, stopId, arrivalTime));
        
        // If this is the final destination
        if (NextStop == null && _stops.All(s => s.ActualArrivalTime != null))
        {
            Status = TripStatus.Arrived();
            AddDomainEvent(new TripArrived(Id, TripId, DateTime.UtcNow));
        }
    }
    
    public void MarkStopDeparted(Guid stopId, DateTime departureTime)
    {
        var stop = _stops.FirstOrDefault(s => s.StopId == stopId);
        if (stop == null)
            throw new DomainException($"Stop {stopId} not found");
        
        stop.MarkDeparted(departureTime);
        NextStop = _stops.FirstOrDefault(s => !s.IsCompleted);
        
        MarkAsUpdated();
        
        AddDomainEvent(new StopDeparted(Id, TripId, stopId, departureTime));
    }
    
    private void RecalculateETA()
    {
        if (TotalDistance == 0 || DistanceCovered >= TotalDistance)
            return;
        
        var remainingDistance = TotalDistance - DistanceCovered;
        if (Speed > 5 && remainingDistance > 0) // Use speed if moving fast enough
        {
            var remainingTimeHours = remainingDistance / Speed;
            ETA = DateTime.UtcNow.AddHours((double)remainingTimeHours);
        }
    }
    
    private void CheckForDelays()
    {
        if (ETA > OriginalETA)
        {
            Delay = ETA - OriginalETA;
        }
        else
        {
            Delay = TimeSpan.Zero;
        }
    }
    
    private void CheckApproachingStop(Location currentLocation)
    {
        if (NextStop == null) return;
        
        var distanceToStop = currentLocation.DistanceTo(NextStop.Location);
        if (distanceToStop < 1.0m) // Within 1 km
        {
            AddDomainEvent(new ApproachingStop(Id, TripId, NextStop.StopId, distanceToStop));
        }
    }
}
