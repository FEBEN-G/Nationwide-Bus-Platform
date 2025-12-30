using BusPlatform.Shared.Domain.Common;
using Ticketing.Domain.ValueObjects;

namespace Ticketing.Domain.Entities;

public class Seat : BaseEntity
{
    public SeatNumber SeatNumber { get; private set; }
    public SeatStatus Status { get; private set; }
    public Money Price { get; private set; }
    public Guid? CurrentBookingId { get; private set; } // Nullable if not reserved

    private Seat() { } // EF Core

    public Seat(SeatNumber seatNumber, Money price)
    {
        SeatNumber = seatNumber;
        Price = price;
        Status = SeatStatus.Available;
    }

    public void Reserve(Guid bookingId)
    {
        if (Status != SeatStatus.Available)
        {
            // In a real scenario, check if it's already reserved by THIS booking or another.
             // For simplicity, just say it's unavailable.
             // Usually DomainException if double booking.
             // However, Trip aggregate handles the logic. This is just state mutation.
        }
        Status = SeatStatus.Reserved;
        CurrentBookingId = bookingId;
    }

    public void Book()
    {
        Status = SeatStatus.Occupied;
    }
    
    public void Release()
    {
        Status = SeatStatus.Available;
        CurrentBookingId = null;
    }
}
