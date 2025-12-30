using CustomerExperience.Domain.Aggregates;

namespace CustomerExperience.Domain.Interfaces.IRepositories;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(Guid id);
    Task<IEnumerable<Review>> GetByTripIdAsync(Guid tripId);
    Task<IEnumerable<Review>> GetByProviderIdAsync(Guid providerId); // Might need ProviderId in Review or Link
    Task AddAsync(Review review);
    Task UpdateAsync(Review review);
}
