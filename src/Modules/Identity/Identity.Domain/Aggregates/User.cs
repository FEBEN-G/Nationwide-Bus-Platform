using BusPlatform.Shared.Domain.Common;
using Identity.Domain.ValueObjects;

namespace Identity.Domain.Aggregates;

public class User : BaseAggregateRoot
{
    public required Email Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required Role Role { get; set; }
    public bool IsActive { get; private set; }
    public Guid? ExternalIdentityId { get; private set; } // Keycloak ID

    private User() { }

    public User(Email email, string firstName, string lastName, Role role, Guid? externalIdentityId = null)
    {
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        IsActive = true;
        ExternalIdentityId = externalIdentityId;
        
        // Add Domain Event: UserRegistered
    }
    
    public void UpdateProfile(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
        MarkAsUpdated();
    }
    
    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }
    
    public void LinkExternalIdentity(Guid externalId)
    {
        ExternalIdentityId = externalId;
        MarkAsUpdated();
    }
}
