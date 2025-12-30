using Payment.Domain.Aggregates;

namespace Payment.Domain.Interfaces.IRepositories;

public interface IPaymentRepository
{
    Task<PaymentTransaction?> GetByIdAsync(Guid id);
    Task<IEnumerable<PaymentTransaction>> GetByBookingIdAsync(Guid bookingId);
    Task AddAsync(PaymentTransaction payment);
    Task UpdateAsync(PaymentTransaction payment);
}
