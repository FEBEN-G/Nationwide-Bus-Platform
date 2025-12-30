using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using Notification.Application.Queries.GetUserNotifications;

namespace Notification.API.Endpoints;

public static class NotificationsEndpoints
{
    public static void MapNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications").WithTags("Notifications");

        group.MapGet("/user/{userId}", async (IMediator mediator, Guid userId) =>
        {
            var result = await mediator.Send(new GetUserNotificationsQuery(userId));
            return Results.Ok(result);
        });
    }
}
