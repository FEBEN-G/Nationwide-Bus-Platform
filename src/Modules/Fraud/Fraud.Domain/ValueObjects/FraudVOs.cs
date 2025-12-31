using BusPlatform.Shared.Domain.Common;

using BusPlatform.Shared.Domain.Common;

namespace Fraud.Domain.ValueObjects;

public class AlertType : ValueObject
{
    public string Value { get; private set; }
    private AlertType(string value) => Value = value;
    public static AlertType SuspiciousActivity() => new("SuspiciousActivity");
    public static AlertType MultipleBookings() => new("MultipleBookings");
    public static AlertType FailedPaymentPattern() => new("FailedPaymentPattern");
    public static AlertType RefundAbuse() => new("RefundAbuse");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}

public class SeverityLevel : ValueObject
{
    public string Value { get; private set; }
    public int Level { get; private set; }
    private SeverityLevel(string value, int level) { Value = value; Level = level; }
    public static SeverityLevel Low() => new("Low", 1);
    public static SeverityLevel Medium() => new("Medium", 2);
    public static SeverityLevel High() => new("High", 3);
    public static SeverityLevel Critical() => new("Critical", 4);
    
    public SeverityLevel Escalate() => Level switch {
        1 => Medium(),
        2 => High(),
        _ => Critical()
    };
    
    public bool RequiresImmediateAction() => Level >= 3;
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}

public class AlertStatus : ValueObject
{
    public string Value { get; private set; }
    private AlertStatus(string value) => Value = value;
    public static AlertStatus Active() => new("Active");
    public static AlertStatus Investigating() => new("Investigating");
    public static AlertStatus Resolved() => new("Resolved");
    public static AlertStatus FalsePositive() => new("FalsePositive");
    protected override IEnumerable<object> GetEqualityComponents() { yield return Value; }
}
