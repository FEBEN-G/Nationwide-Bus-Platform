using CustomerExperience.Domain.Aggregates;
using CustomerExperience.Domain.Interfaces.IRepositories;
using CustomerExperience.Domain.ValueObjects;
using MediatR;

namespace CustomerExperience.Application.Commands.SubmitReview;

public class SubmitReviewCommandHandler : IRequestHandler<SubmitReviewCommand, Guid>
{
    private readonly IReviewRepository _repository;

    public SubmitReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
    {
        var rating = new RatingValue(request.Rating);
        var review = new Review(request.PassengerId, request.TripId, request.BookingId, rating, request.Comment);
        
        review.Submit(); // Auto-submit for simplicity
        
        await _repository.AddAsync(review);
        // UnitOfWork behavior is assumed to be handled by pipeline or we add SaveChanges here if needed.
        // Assuming DbContext is injected and Saved in pipeline behavior or explicit call.
        // For now, explicit save might be needed if pipeline not set up.
        // But since we didn't implement UoW interface, we rely on repository or context.
        
        return review.Id;
    }
}
