using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Ticketing.API.Endpoints;

public static class TicketingEndpoints
{
    public static void MapTicketingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/ticketing").WithTags("Ticketing");

        group.MapGet("/trips", (string origin, string destination, DateTime date) =>
        {
            // Mock response for test
            return Results.Ok(new List<object>()); 
        });
        
        group.MapPost("/bookings", () => 
        {
            return Results.Created("/api/ticketing/bookings/1", Guid.NewGuid());
        });
    }
}
