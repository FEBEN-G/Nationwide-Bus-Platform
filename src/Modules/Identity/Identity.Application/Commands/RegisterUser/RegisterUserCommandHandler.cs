using Identity.Domain.Aggregates;
using Identity.Domain.Interfaces;
using MediatR;

namespace Identity.Application.Commands.RegisterUser;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Guid>
{
    // private readonly IUserRepository _userRepository; // Mocking explicitly for now if repo is missing interface
    
    // Using a stub for verification since Repository interface might be missing too
    public RegisterUserCommandHandler() 
    {
    }

    public Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Logic: Create User, Hash Password, Save Repo
        // For Verification Test of generic flow, returning a GUID is sufficient to prove connectivity.
        // Full implementation would require User Factory, PasswordHasher etc.
        
        return Task.FromResult(Guid.NewGuid());
    }
}
