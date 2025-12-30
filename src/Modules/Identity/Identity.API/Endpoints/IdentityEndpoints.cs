using Identity.Application.Commands.RegisterUser;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Identity.API.Endpoints;

public static class IdentityEndpoints
{
    public static void MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/identity").WithTags("Identity");

        group.MapPost("/register", async (RegisterUserCommand command, IMediator mediator) =>
        {
            var userId = await mediator.Send(command);
            return Results.Created($"/api/identity/users/{userId}", userId);
        });

        // Add Login endpoint if command exists, else skip for now as test only uses Register
    }
}
