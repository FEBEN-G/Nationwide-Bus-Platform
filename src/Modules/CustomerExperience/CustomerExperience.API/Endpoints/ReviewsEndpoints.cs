using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Mvc;
using CustomerExperience.Application.Commands.SubmitReview;

namespace CustomerExperience.API.Endpoints;

public static class ReviewsEndpoints
{
    public static void MapReviewsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reviews").WithTags("Reviews");

        group.MapPost("/", async (IMediator mediator, [FromBody] SubmitReviewCommand command) =>
        {
            try 
            {
                var result = await mediator.Send(command);
                return Results.Created($"/api/reviews/{result}", result);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message + " | " + ex.InnerException?.Message);
            }
        });
    }
}
