using Microsoft.EntityFrameworkCore;
using Tracking.Domain.Aggregates;
using Tracking.Domain.Interfaces.IRepositories;

namespace Tracking.Infrastructure.Persistence.Repositories;

public class TripTrackingRepository : ITripTrackingRepository
{
    private readonly TrackingDbContext _context;
    public TripTrackingRepository(TrackingDbContext context) => _context = context;

    public async Task<TripTracking?> GetByIdAsync(Guid id) => await _context.TripTrackings.FindAsync(id);
    public async Task<TripTracking?> GetByTripIdAsync(Guid tripId) => await _context.TripTrackings.FirstOrDefaultAsync(x => x.TripId == tripId);
    public async Task AddAsync(TripTracking tracking) { await _context.TripTrackings.AddAsync(tracking); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(TripTracking tracking) { _context.TripTrackings.Update(tracking); await _context.SaveChangesAsync(); }
}
