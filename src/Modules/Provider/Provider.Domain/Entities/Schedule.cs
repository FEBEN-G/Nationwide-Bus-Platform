using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace Provider.Domain.Entities;

public class Schedule : BaseEntity
{
    public Guid RouteId { get; private set; }
    public Guid BusId { get; private set; }
    public DayOfWeek[] OperatingDays { get; private set; } = Array.Empty<DayOfWeek>();
    public TimeOnly DepartureTime { get; private set; }
    public TimeOnly ArrivalTime { get; private set; }
    public bool IsActive { get; private set; }

    private Schedule() { }

    public Schedule(Guid routeId, Guid busId, DayOfWeek[] operatingDays, TimeOnly departureTime, TimeOnly arrivalTime)
    {
        RouteId = routeId;
        BusId = busId;
        OperatingDays = operatingDays;
        DepartureTime = departureTime;
        ArrivalTime = arrivalTime;
        IsActive = true;
    }
    
    // Logic to generate trips based on this schedule would likely be in a Domain Service or Cron Job
}
