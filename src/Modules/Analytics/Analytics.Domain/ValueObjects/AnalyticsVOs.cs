using BusPlatform.Shared.Domain.Common;

namespace Analytics.Domain.ValueObjects;

public class TimeRange : ValueObject
{
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public Granularity Granularity { get; private set; }

    private TimeRange() { }

    public TimeRange(DateTime startDate, DateTime endDate, Granularity granularity)
    {
        StartDate = startDate;
        EndDate = endDate;
        Granularity = granularity;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return StartDate;
        yield return EndDate;
        yield return Granularity;
    }
}

public enum Granularity
{
    Hourly,
    Daily,
    Weekly,
    Monthly
}

public class DataPoint : ValueObject
{
    public DateTime Timestamp { get; private set; }
    public decimal Value { get; private set; }
    public string Label { get; private set; }
    public Dictionary<string, string> Metadata { get; private set; }

    private DataPoint() { Metadata = new(); }

    public DataPoint(DateTime timestamp, decimal value, string label, Dictionary<string, string>? metadata = null)
    {
        Timestamp = timestamp;
        Value = value;
        Label = label;
        Metadata = metadata ?? new();
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Timestamp;
        yield return Value;
        yield return Label;
    }
}
