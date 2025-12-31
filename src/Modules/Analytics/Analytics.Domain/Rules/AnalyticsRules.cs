using BusPlatform.Shared.Domain.Common;
using Analytics.Domain.ValueObjects;

namespace Analytics.Domain.Rules;

public class TimeRangeMustBeValidRule : IBusinessRule
{
    private readonly TimeRange _timeRange;
    public TimeRangeMustBeValidRule(TimeRange timeRange) => _timeRange = timeRange;
    public bool IsBroken() => _timeRange == null || _timeRange.StartDate >= _timeRange.EndDate;
    public string Message => "Start date must be before end date.";
}

public class RefreshFrequencyMustBeValidRule : IBusinessRule
{
    private readonly string _frequency;
    private static readonly string[] Allowed = { "RealTime", "Hourly", "Daily", "Weekly" };
    public RefreshFrequencyMustBeValidRule(string frequency) => _frequency = frequency;
    public bool IsBroken() => !Allowed.Contains(_frequency);
    public string Message => "Invalid refresh frequency.";
}
