using CustomerExperience.Domain.Aggregates;
using CustomerExperience.Domain.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace CustomerExperience.Infrastructure.Persistence.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly CustomerExperienceDbContext _context;

    public ReviewRepository(CustomerExperienceDbContext context)
    {
        _context = context;
    }

    public async Task<Review?> GetByIdAsync(Guid id)
    {
        return await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<IEnumerable<Review>> GetByTripIdAsync(Guid tripId)
    {
        return await _context.Reviews.Where(r => r.TripId == tripId).ToListAsync();
    }
    
    public async Task<IEnumerable<Review>> GetByProviderIdAsync(Guid providerId)
    {
        // Placeholder: Needs ProviderId in Review logic or Trip linkage
        // For now returning empty or we would add logic here
        return await Task.FromResult(new List<Review>());
    }

    public async Task AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Review review)
    {
        _context.Reviews.Update(review);
        await Task.CompletedTask;
    }
}
