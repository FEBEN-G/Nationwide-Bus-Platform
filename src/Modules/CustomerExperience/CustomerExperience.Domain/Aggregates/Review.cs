using BusPlatform.Shared.Domain.Common;
using CustomerExperience.Domain.DomainEvents;
using CustomerExperience.Domain.Rules;
using CustomerExperience.Domain.ValueObjects;

namespace CustomerExperience.Domain.Aggregates;

public class Review : BaseAggregateRoot
{
    public Guid PassengerId { get; private set; }
    public Guid TripId { get; private set; }
    public Guid BookingId { get; private set; }
    public RatingValue Rating { get; private set; } = default!;
    public string Comment { get; private set; } = default!;
    public ReviewStatus Status { get; private set; } = default!;
    public bool IsVerified { get; private set; }
    public int HelpfulCount { get; private set; }
    
    private Review() { }
    
    public Review(Guid passengerId, Guid tripId, Guid bookingId, 
                 RatingValue rating, string comment)
    {
        CheckRule(new ReviewMustHaveCompletedTripRule()); 
        CheckRule(new ReviewMustBeWithinTimeframeRule()); 
        
        Id = Guid.NewGuid();
        PassengerId = passengerId;
        TripId = tripId;
        BookingId = bookingId;
        Rating = rating;
        Comment = comment;
        Status = ReviewStatus.Draft();
        CreatedAt = DateTime.UtcNow;
        IsVerified = false;
        HelpfulCount = 0;
        
        AddDomainEvent(new ReviewCreated(Id, passengerId, tripId, bookingId));
    }
    
    public void Submit()
    {
        CheckRule(new ReviewMustBeInDraftStatusRule(Status));
        
        Status = ReviewStatus.Submitted();
        MarkAsUpdated();
        
        AddDomainEvent(new ReviewSubmitted(Id, PassengerId, TripId, Rating));
    }
    
    public void Publish()
    {
        CheckRule(new ReviewMustBeSubmittedRule(Status));
        
        Status = ReviewStatus.Published();
        MarkAsUpdated();
        
        AddDomainEvent(new ReviewPublished(Id, PassengerId, TripId));
    }
    
    public void Edit(RatingValue newRating, string newComment)
    {
        CheckRule(new ReviewCanBeEditedRule(Status, CreatedAt));
        
        Rating = newRating;
        Comment = newComment;
        MarkAsUpdated();
        
        AddDomainEvent(new ReviewUpdated(Id, PassengerId, TripId));
    }
    
    public void Verify()
    {
        IsVerified = true;
        MarkAsUpdated();
    }
    
    public void Report(string reason)
    {
        Status = ReviewStatus.Reported();
        MarkAsUpdated();
        
        AddDomainEvent(new ReviewReported(Id, PassengerId, TripId, reason));
    }
    
    public void MarkHelpful()
    {
        HelpfulCount++;
        MarkAsUpdated();
    }
}
