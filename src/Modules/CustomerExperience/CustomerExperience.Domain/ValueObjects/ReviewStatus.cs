using BusPlatform.Shared.Domain.Common;

namespace CustomerExperience.Domain.ValueObjects;

public class ReviewStatus : ValueObject
{
    public string Value { get; private set; }

    private ReviewStatus() { }

    private ReviewStatus(string value)
    {
        Value = value;
    }

    public static ReviewStatus Draft() => new("Draft");
    public static ReviewStatus Submitted() => new("Submitted");
    public static ReviewStatus Published() => new("Published");
    public static ReviewStatus Reported() => new("Reported");
    public static ReviewStatus Removed() => new("Removed");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
