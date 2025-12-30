using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;

namespace CustomerExperience.Domain.ValueObjects;

public class RatingValue : ValueObject
{
    public int Value { get; private set; }

    private RatingValue() { }

    public RatingValue(int value)
    {
        if (value < 1 || value > 5)
            throw new DomainException("Rating must be between 1 and 5 stars.");
            
        Value = value;
    }

    public static RatingValue Of(int value) => new(value);

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
