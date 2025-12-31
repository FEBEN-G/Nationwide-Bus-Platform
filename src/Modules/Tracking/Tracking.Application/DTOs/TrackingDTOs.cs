namespace Tracking.Application.DTOs;

public record TrackingPointDTO(DateTime Timestamp, decimal Latitude, decimal Longitude, decimal Speed);

public record StopDTO(Guid StopId, string Name, decimal Latitude, decimal Longitude, DateTime ScheduledArrivalTime, DateTime? ActualArrivalTime, bool IsCompleted);

public record TripTrackingDTO(
    Guid TripId, 
    decimal CurrentLatitude, 
    decimal CurrentLongitude, 
    string Status, 
    DateTime ETA, 
    decimal Speed, 
    decimal ProgressPercentage,
    IReadOnlyCollection<TrackingPointDTO> TrackingHistory,
    IReadOnlyCollection<StopDTO> Stops);

public record ETADTO(Guid TripId, DateTime ETA, TimeSpan Delay, bool IsOnTime);
