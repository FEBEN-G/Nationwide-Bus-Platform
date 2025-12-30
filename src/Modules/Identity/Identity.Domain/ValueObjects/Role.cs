using BusPlatform.Shared.Domain.Common;

namespace Identity.Domain.ValueObjects;

// Defining Role as a Smart Enum or simply an Enum wrapped in VO if needed.
// For simplicity and Keycloak integration, let's use a class with static predefined roles.
public class Role : ValueObject
{
    public static Role Passenger => new("Passenger");
    public static Role Provider => new("Provider");
    public static Role Admin => new("Admin");
    public static Role Support => new("Support");

    public string Value { get; private set; } = default!;

    private Role() { }
    private Role(string value) { Value = value; }

    public static Role FromString(string roleString)
    {
        return roleString switch
        {
            "Passenger" => Passenger,
            "Provider" => Provider,
            "Admin" => Admin,
            "Support" => Support,
            _ => throw new ArgumentException($"Unknown role: {roleString}")
        };
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
