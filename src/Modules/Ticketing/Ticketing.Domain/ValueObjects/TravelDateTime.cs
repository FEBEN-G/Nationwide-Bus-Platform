using BusPlatform.Shared.Domain.Common;

namespace Ticketing.Domain.ValueObjects;

public class TravelDateTime : ValueObject
{
    public DateOnly Date { get; }
    public TimeOnly Time { get; }
    
    public DateTime DateTime => new(Date.Year, Date.Month, Date.Day, Time.Hour, Time.Minute, Time.Second);
    
    private TravelDateTime() { }
    
    public TravelDateTime(DateOnly date, TimeOnly time)
    {
        Date = date;
        Time = time;
    }
    
    public TravelDateTime(DateTime dateTime)
    {
        Date = DateOnly.FromDateTime(dateTime);
        Time = TimeOnly.FromDateTime(dateTime);
    }
    
    public bool IsInFuture()
    {
        return DateTime > DateTime.UtcNow;
    }
    
    public TravelDateTime AddHours(int hours)
    {
        var newDateTime = DateTime.AddHours(hours);
        return new TravelDateTime(newDateTime);
    }
    
    public override string ToString()
    {
        return $"{Date:yyyy-MM-dd} {Time:HH:mm}";
    }
    
    public string ToString(string format)
    {
        return DateTime.ToString(format);
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Date;
        yield return Time;
    }
}
