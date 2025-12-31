using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Fraud.Domain.Interfaces.IRepositories;
using Fraud.Domain.Services;
using Fraud.Infrastructure.Persistence;
using Fraud.Infrastructure.Persistence.Repositories;
using Fraud.Infrastructure.Services;

namespace Fraud.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFraudModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<FraudDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<IFraudAlertRepository, FraudAlertRepository>();
        services.AddScoped<IFraudDetectionService, MLFraudDetector>();

        return services;
    }
}
