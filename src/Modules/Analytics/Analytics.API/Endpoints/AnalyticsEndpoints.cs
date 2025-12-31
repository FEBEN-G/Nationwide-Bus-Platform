using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Analytics.Application.Commands.GenerateDashboard;

namespace Analytics.API.Endpoints;

public static class AnalyticsEndpoints
{
    public static void MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/analytics");

        group.MapPost("/dashboards", async (GenerateDashboardCommand command, ISender sender) =>
        {
            var id = await sender.Send(command);
            return Results.CreatedAtRoute("GetDashboard", new { id }, id);
        });

        group.MapGet("/dashboards/{id}", async (Guid id, ISender sender) =>
        {
            // Placeholder for GetDashboardQuery handler
            return Results.Ok(new { Id = id, Message = "Dashboard data placeholder" });
        }).WithName("GetDashboard");
    }
}
