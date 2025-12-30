using MediatR;

namespace Identity.Application.Commands.RegisterUser;

public record RegisterUserCommand(string Email, string Password, string FirstName, string LastName, string Role) : IRequest<Guid>;
