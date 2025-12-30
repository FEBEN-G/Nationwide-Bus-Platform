using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Ticketing.Domain.DomainEvents;
using Ticketing.Domain.Entities;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.Aggregates;

public class Trip : BaseAggregateRoot
{
    private readonly List<Seat> _seats = new();
    
    public string Origin { get; private set; }
    public string Destination { get; private set; }
    public TravelDateTime Departure { get; private set; }
    public TravelDateTime Arrival { get; private set; }
    public Guid BusId { get; private set; }
    public TripStatus Status { get; private set; }
    public IReadOnlyCollection<Seat> Seats => _seats.AsReadOnly();

    private Trip() { }

    public Trip(string origin, string destination, TravelDateTime departure, TravelDateTime arrival, Guid busId, List<Seat> seats)
    {
        if (departure.DateTime >= arrival.DateTime)
            throw new DomainException("Arrival must be after departure");

        Origin = origin;
        Destination = destination;
        Departure = departure;
        Arrival = arrival;
        BusId = busId;
        _seats = seats;
        Status = TripStatus.Scheduled;

        AddDomainEvent(new TripScheduled(Id, Origin, Destination, Departure.DateTime));
    }

    public void ReserveSeat(SeatNumber seatNumber, Guid bookingId)
    {
        var seat = _seats.FirstOrDefault(s => s.SeatNumber == seatNumber);
        if (seat == null)
            throw new DomainException($"Seat {seatNumber} does not exist on this trip");

        if (seat.Status != SeatStatus.Available)
            throw new DomainException($"Seat {seatNumber} is not available");

        seat.Reserve(bookingId);
        AddDomainEvent(new SeatReserved(Id, seatNumber.Value, bookingId));
    }
}
