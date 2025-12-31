using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tracking.Domain.Interfaces.IRepositories;
using Tracking.Infrastructure.Persistence;
using Tracking.Infrastructure.Persistence.Repositories;
using Tracking.Infrastructure.Services;

namespace Tracking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTrackingModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<TrackingDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<ITripTrackingRepository, TripTrackingRepository>();
        services.AddScoped<ISignalRService, SignalRService>();

        return services;
    }
}
