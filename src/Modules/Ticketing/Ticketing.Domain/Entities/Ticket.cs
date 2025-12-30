using BusPlatform.Shared.Domain.Common;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.Entities;

public class Ticket : BaseEntity
{
    public Guid BookingId { get; private set; }
    public SeatNumber SeatNumber { get; private set; }
    public string PassengerName { get; private set; }
    public Money Price { get; private set; }
    public TicketStatus Status { get; private set; }

    private Ticket() { }

    public Ticket(Guid bookingId, SeatNumber seatNumber, string passengerName, Money price)
    {
        BookingId = bookingId;
        SeatNumber = seatNumber;
        PassengerName = passengerName;
        Price = price;
        Status = TicketStatus.Issued;
    }
    
    public void Cancel()
    {
        Status = TicketStatus.Cancelled;
    }
}
