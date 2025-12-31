using BusPlatform.Shared.Domain.Common;

namespace Tracking.Domain.ValueObjects;

public class Stop : ValueObject
{
    public Guid StopId { get; private set; }
    public string Name { get; private set; }
    public Location Location { get; private set; }
    public DateTime ScheduledArrivalTime { get; private set; }
    public DateTime? ActualArrivalTime { get; private set; }
    public DateTime? DepartureTime { get; private set; }
    public bool IsCompleted { get; private set; }

    private Stop() { }

    public Stop(Guid stopId, string name, Location location, DateTime scheduledArrivalTime)
    {
        StopId = stopId;
        Name = name;
        Location = location;
        ScheduledArrivalTime = scheduledArrivalTime;
        IsCompleted = false;
    }

    public void MarkArrived(DateTime arrivalTime)
    {
        ActualArrivalTime = arrivalTime;
    }

    public void MarkDeparted(DateTime departureTime)
    {
        DepartureTime = departureTime;
        IsCompleted = true;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StopId;
    }
}
