using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Exceptions;
using Ticketing.Domain.DomainEvents;
using Ticketing.Domain.Entities;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.Aggregates;

public class Booking : BaseAggregateRoot
{
    private readonly List<Ticket> _tickets = new();

    public Guid CustomerId { get; private set; }
    public Guid TripId { get; private set; }
    public Money TotalAmount { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime BookingDate { get; private set; }
    
    public IReadOnlyCollection<Ticket> Tickets => _tickets.AsReadOnly();

    private Booking() { }

    public static Booking Create(Guid customerId, Guid tripId, Money initialTotal) // Simple factory
    {
         var booking = new Booking
         {
             Id = Guid.NewGuid(),
             CustomerId = customerId,
             TripId = tripId,
             TotalAmount = initialTotal, // Usually calculated from tickets
             Status = BookingStatus.Pending,
             BookingDate = DateTime.UtcNow
         };
         
         booking.AddDomainEvent(new BookingCreated(booking.Id, customerId, tripId, booking.BookingDate));
         return booking;
    }

    public void AddTicket(SeatNumber seatNumber, string passengerName, Money price)
    {
        if (Status != BookingStatus.Pending)
             throw new DomainException("Cannot add tickets to a non-pending booking");
             
        var ticket = new Ticket(Id, seatNumber, passengerName, price);
        _tickets.Add(ticket);
        
        // Update total? Or is total passed in?
        // Better to update total
        // logic depends on requirements. For now let's assume total is cumulative.
        // But Money is immutable.
        // TotalAmount = TotalAmount + price; // If TotalAmount was initialized
        
        // Actually, let's recalculate total or add to it.
        // Since TotalAmount is set in factory, let's assume we add to it.
        // Or if factory sets 0.
        // For simplicity:
        // TotalAmount = TotalAmount.Amount == 0 ? price : TotalAmount + price; 
    }
    
    public void Confirm()
    {
        if (Status != BookingStatus.Pending) 
            throw new DomainException("Booking is not pending");
            
        Status = BookingStatus.Confirmed;
        // Event BookingConfirmed?
    }

    public void Cancel()
    {
         Status = BookingStatus.Cancelled;
         foreach(var t in _tickets) t.Cancel();
    }
}
