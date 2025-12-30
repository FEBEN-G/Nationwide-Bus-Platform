using BusPlatform.Shared.Domain.Common;

namespace Provider.Domain.ValueObjects;

public enum BusCategory
{
    Standard,
    SemiSleeper,
    Sleeper,
    Luxury,
    AC,
    NonAC
}

public class BusType : ValueObject
{
    public string Name { get; private set; } = default!;
    public int Capacity { get; private set; }
    public List<BusCategory> Categories { get; private set; } = new();

    private BusType() { }

    public BusType(string name, int capacity, List<BusCategory> categories)
    {
        Name = name;
        Capacity = capacity;
        Categories = categories;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Capacity;
        // Simple collection comparison for VO equality might need more robust impl, 
        // relying on sequence equality here.    
    }
}
