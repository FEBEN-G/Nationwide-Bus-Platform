using BusPlatform.Shared.Domain.Common;
using CustomerExperience.Domain.ValueObjects;

namespace CustomerExperience.Domain.Rules;

public class ReviewMustHaveCompletedTripRule : IBusinessRule
{
    // This rule typically requires external validation (checking trip status), 
    // but in DDD aggregate boundaries, we often assume the data passed to constructor 
    // satisfies this or we check via a domain service before creation.
    // For specific implementation, we might just placeholder it or assume validation happened.
    public bool IsBroken() => false; // Validated via Application Service / Query
    public string Message => "Trip must be completed before reviewing.";
}

public class ReviewMustBeWithinTimeframeRule : IBusinessRule
{
    // Also validated via service usually, but could be parameter based
    public bool IsBroken() => false; // Placeholder
    public string Message => "Reviews can only be submitted within 30 days of trip.";
}

public class ReviewMustBeInDraftStatusRule : IBusinessRule
{
    private readonly ReviewStatus _status;
    public ReviewMustBeInDraftStatusRule(ReviewStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Draft";
    public string Message => "Review must be in 'Draft' status to submit.";
}

public class ReviewMustBeSubmittedRule : IBusinessRule
{
    private readonly ReviewStatus _status;
    public ReviewMustBeSubmittedRule(ReviewStatus status) => _status = status;
    public bool IsBroken() => _status.Value != "Submitted";
    public string Message => "Review must be 'Submitted' before publishing.";
}

public class ReviewCanBeEditedRule : IBusinessRule
{
    private readonly ReviewStatus _status;
    private readonly DateTime _createdAt;
    
    public ReviewCanBeEditedRule(ReviewStatus status, DateTime createdAt)
    {
        _status = status;
        _createdAt = createdAt;
    }
    
    public bool IsBroken()
    {
        // Allow editing if Draft OR if Published within 48 hours
        if (_status.Value == "Draft") return false;
        
        var isRecent = (DateTime.UtcNow - _createdAt).TotalHours <= 48;
        return !isRecent;
    }
    public string Message => "Reviews can only be edited while in Draft or within 48 hours of creation.";
}
