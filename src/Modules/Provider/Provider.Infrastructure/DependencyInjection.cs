using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Provider.Infrastructure.Persistence;
// using Provider.Application.Commands...; // Add when verified

namespace Provider.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddProviderModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<ProviderDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        // Register MediatR if Application layer exists with commands. 
        // For now, minimal registration to support DB Context.
        // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateProviderCommand).Assembly));

        return services;
    }
}
