using MediatR;

namespace Tracking.Application.Commands.UpdateTripLocation;

public record UpdateTripLocationCommand(
    Guid TripId, 
    decimal Latitude, 
    decimal Longitude, 
    decimal Speed,
    decimal? Altitude = null,
    decimal? Heading = null,
    decimal? Accuracy = null) : IRequest;
