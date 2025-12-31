using BusPlatform.Shared.Domain.Common;

namespace Analytics.Domain.Entities;

public class Metric : BaseEntity
{
    public Guid DashboardId { get; private set; }
    public string Name { get; private set; }
    public decimal Value { get; private set; }
    public string Unit { get; private set; }
    public string Category { get; private set; }
    public string? Dimension { get; private set; }
    public string CalculationMethod { get; private set; }
    public decimal? PreviousValue { get; private set; }
    public decimal? Trend { get; private set; } // Percentage change

    private Metric() { }

    public Metric(Guid dashboardId, string name, decimal value, string unit, string category, 
                  string? dimension = null, string calculationMethod = "Sum")
    {
        Id = Guid.NewGuid();
        DashboardId = dashboardId;
        Name = name;
        Value = value;
        Unit = unit;
        Category = category;
        Dimension = dimension;
        CalculationMethod = calculationMethod;
    }

    public void UpdateValue(decimal newValue)
    {
        PreviousValue = Value;
        Value = newValue;
        CalculateTrend();
    }

    public void CalculateTrend()
    {
        if (PreviousValue.HasValue && PreviousValue.Value != 0)
        {
            Trend = ((Value - PreviousValue.Value) / PreviousValue.Value) * 100;
        }
        else
        {
            Trend = 0;
        }
    }
}
