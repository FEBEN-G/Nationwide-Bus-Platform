using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Analytics.Domain.Entities;
using Analytics.Domain.ValueObjects;
using Analytics.Domain.Rules;
using Analytics.Domain.DomainEvents;

namespace Analytics.Domain.Aggregates;

public class AnalyticsDashboard : BaseAggregateRoot
{
    public Guid? ProviderId { get; private set; }
    public Guid? UserId { get; private set; }
    public TimeRange TimeRange { get; private set; } = default!;
    public DateTime GeneratedAt { get; private set; }
    public string RefreshFrequency { get; private set; } = default!;
    public bool IsPublic { get; private set; }
    public string? AccessKey { get; private set; }
    
    private readonly List<Metric> _metrics = new();
    private readonly List<Guid> _sharedWithUsers = new();
    private readonly List<DataPoint> _dataPoints = new();
    
    public IReadOnlyCollection<Metric> Metrics => _metrics.AsReadOnly();
    public IReadOnlyCollection<Guid> SharedWithUsers => _sharedWithUsers.AsReadOnly();
    public IReadOnlyCollection<DataPoint> DataPoints => _dataPoints.AsReadOnly();
    
    private AnalyticsDashboard() { }
    
    public AnalyticsDashboard(Guid? providerId, Guid? userId, TimeRange timeRange, 
                            string refreshFrequency = "Daily", bool isPublic = false)
    {
        CheckRule(new TimeRangeMustBeValidRule(timeRange));
        CheckRule(new RefreshFrequencyMustBeValidRule(refreshFrequency));
        
        Id = Guid.NewGuid();
        ProviderId = providerId;
        UserId = userId;
        TimeRange = timeRange;
        GeneratedAt = DateTime.UtcNow;
        RefreshFrequency = refreshFrequency;
        IsPublic = isPublic;
        
        if (!isPublic && providerId == null && userId == null)
        {
            throw new DomainException("Private dashboard must have owner (Provider or User)");
        }
        
        AddDomainEvent(new AnalyticsDashboardCreated(Id, providerId, userId, timeRange));
    }
    
    public void AddMetric(string name, decimal value, string unit, string category, 
                         string? dimension = null, string calculationMethod = "Sum")
    {
        var metric = new Metric(Id, name, value, unit, category, dimension, calculationMethod);
        _metrics.Add(metric);
        MarkAsUpdated();
    }
    
    public void AddDataPoint(DateTime timestamp, decimal value, string label, 
                           Dictionary<string, string>? metadata = null)
    {
        var dataPoint = new DataPoint(timestamp, value, label, metadata ?? new());
        _dataPoints.Add(dataPoint);
        MarkAsUpdated();
    }
    
    public void Refresh()
    {
        GeneratedAt = DateTime.UtcNow;
        foreach (var metric in _metrics)
        {
            metric.CalculateTrend();
        }
        MarkAsUpdated();
        AddDomainEvent(new DashboardRefreshed(Id));
    }
    
    public void ShareWith(Guid userId)
    {
        if (!_sharedWithUsers.Contains(userId))
        {
            _sharedWithUsers.Add(userId);
            MarkAsUpdated();
        }
    }
    
    public void MakePublic(string? accessKey = null)
    {
        IsPublic = true;
        AccessKey = accessKey;
        MarkAsUpdated();
    }
}
