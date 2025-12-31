using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Events;

namespace Tracking.Domain.DomainEvents;

public record TripTrackingCreated(Guid TrackingId, Guid TripId, ValueObjects.Location InitialLocation) : DomainEvent;
public record TripLocationUpdated(Guid TrackingId, Guid TripId, ValueObjects.Location NewLocation, decimal Speed, DateTime ETA) : DomainEvent;
public record TripDelayed(Guid TrackingId, Guid TripId, TimeSpan Delay) : DomainEvent;
public record TripArrived(Guid TrackingId, Guid TripId, DateTime ArrivedAt) : DomainEvent;
public record StopArrived(Guid TrackingId, Guid TripId, Guid StopId, DateTime ArrivalTime) : DomainEvent;
public record StopDeparted(Guid TrackingId, Guid TripId, Guid StopId, DateTime DepartureTime) : DomainEvent;
public record ApproachingStop(Guid TrackingId, Guid TripId, Guid StopId, decimal DistanceToStop) : DomainEvent;
