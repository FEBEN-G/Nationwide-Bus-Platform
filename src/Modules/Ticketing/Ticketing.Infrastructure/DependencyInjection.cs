using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticketing.Infrastructure.Persistence;

namespace Ticketing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTicketingModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<TicketingDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        // services.AddMediatR(...) 

        return services;
    }
}
