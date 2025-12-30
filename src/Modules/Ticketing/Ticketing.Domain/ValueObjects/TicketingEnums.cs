namespace Ticketing.Domain.ValueObjects;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled,
    Refunded
}

public enum TripStatus
{
    Scheduled,
    InProgress,
    Completed,
    Cancelled,
    Delayed
}

public enum SeatStatus
{
    Available,
    Reserved,
    Occupied,
    Out_Of_Service // Using underscores or PascalCase if preferred, but C# enums usually PascalCase
}

public enum TicketStatus
{
    Issued,
    Used,
    Cancelled,
    Refunded
}
