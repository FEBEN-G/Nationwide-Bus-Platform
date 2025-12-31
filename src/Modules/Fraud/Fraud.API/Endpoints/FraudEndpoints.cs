using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Fraud.Application.Commands.DetectFraud;

namespace Fraud.API.Endpoints;

public static class FraudEndpoints
{
    public static void MapFraudEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/fraud");

        group.MapPost("/check", async (DetectFraudCommand command, ISender sender) =>
        {
            var result = await sender.Send(command);
            return Results.Ok(result);
        });

        group.MapGet("/alerts", async (ISender sender) =>
        {
            // Placeholder for GetFraudAlertsQuery handler
            return Results.Ok(new List<object>());
        });
    }
}
