using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Tracking.Application.Commands.UpdateTripLocation;
using Tracking.Application.Queries.GetTripTracking;

namespace Tracking.API.Endpoints;

public static class TrackingEndpoints
{
    public static void MapTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tracking");

        group.MapPost("/location", async (UpdateTripLocationCommand command, ISender sender) =>
        {
            await sender.Send(command);
            return Results.Ok();
        });

        group.MapGet("/{tripId}", async (Guid tripId, ISender sender) =>
        {
            var result = await sender.Send(new GetTripTrackingQuery(tripId));
            return result != null ? Results.Ok(result) : Results.NotFound();
        });
    }
}
