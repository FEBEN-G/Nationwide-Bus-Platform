using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Infrastructure.Persistence;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<PaymentDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        // services.AddMediatR(...)

        return services;
    }
}
