using BusPlatform.Shared.Domain.Common;
using Provider.Domain.Entities;
using Provider.Domain.ValueObjects;

namespace Provider.Domain.Aggregates;

public class Provider : BaseAggregateRoot
{
    private readonly List<Bus> _fleet = new();
    private readonly List<Route> _routes = new();

    public string Name { get; private set; } = default!;
    public ContactInfo ContactInfo { get; private set; } = default!;
    public bool IsVerified { get; private set; }
    public Guid OwnerUserId { get; private set; } // Link to Identity User

    public IReadOnlyCollection<Bus> Fleet => _fleet.AsReadOnly();
    public IReadOnlyCollection<Route> Routes => _routes.AsReadOnly();

    private Provider() { }

    public Provider(string name, ContactInfo contactInfo, Guid ownerUserId)
    {
        Name = name;
        ContactInfo = contactInfo;
        OwnerUserId = ownerUserId;
        IsVerified = false; // Requires admin verification
    }

    public void Verify()
    {
        IsVerified = true;
    }

    public void AddBus(Bus bus)
    {
        // Invariant checks
        _fleet.Add(bus);
    }

    public void AddRoute(Route route)
    {
        _routes.Add(route);
    }
}
