using Microsoft.EntityFrameworkCore;
using Payment.Domain.Aggregates;
using Payment.Domain.Interfaces.IRepositories;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure.Persistence.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly PaymentDbContext _context;

    public PaymentRepository(PaymentDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PaymentTransaction payment)
    {
        await _context.PaymentTransactions.AddAsync(payment);
        await _context.SaveChangesAsync();
    }

    public async Task<PaymentTransaction?> GetByIdAsync(Guid id)
    {
        return await _context.PaymentTransactions
            .Include(p => p.RefundRequests)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<PaymentTransaction>> GetByBookingIdAsync(Guid bookingId)
    {
        return await _context.PaymentTransactions
            .Where(p => p.BookingId == bookingId)
            .Include(p => p.RefundRequests)
            .ToListAsync();
    }

    public async Task UpdateAsync(PaymentTransaction payment)
    {
        _context.PaymentTransactions.Update(payment);
        await _context.SaveChangesAsync();
    }
}
