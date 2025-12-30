using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Provider.Domain.ValueObjects;

namespace Provider.Domain.Entities;

public class Bus : BaseEntity
{
    public string RegistrationNumber { get; private set; } = default!;
    public BusType Type { get; private set; } = default!;
    public bool IsActive { get; private set; }
    public Guid ProviderId { get; private set; }

    private Bus() { }

    public Bus(string registrationNumber, BusType type, Guid providerId)
    {
        if(string.IsNullOrWhiteSpace(registrationNumber))
            throw new DomainException("Registration number is required");

        RegistrationNumber = registrationNumber.ToUpper();
        Type = type;
        ProviderId = providerId;
        IsActive = true;
    }
    
    public void Deactivate() 
    {
        IsActive = false; 
    }
}
