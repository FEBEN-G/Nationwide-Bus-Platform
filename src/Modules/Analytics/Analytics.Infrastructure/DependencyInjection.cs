using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Analytics.Domain.Interfaces.IRepositories;
using Analytics.Infrastructure.Persistence;
using Analytics.Infrastructure.Persistence.Repositories;

namespace Analytics.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAnalyticsModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<AnalyticsDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<IAnalyticsDashboardRepository, AnalyticsDashboardRepository>();

        return services;
    }
}
