using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Support.Application.Commands.OpenDispute;

namespace Support.API.Endpoints;

public static class DisputesEndpoints
{
    public static void MapDisputesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/disputes").WithTags("Disputes");

        group.MapPost("/", async (IMediator mediator, [FromBody] OpenDisputeCommand command) =>
        {
            var result = await mediator.Send(command);
            return Results.Created($"/api/disputes/{result}", result);
        });
    }
}
