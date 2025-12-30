using Support.Application.Commands.OpenDispute;
using Support.Domain.Interfaces.IRepositories;
using Support.Domain.Services;
using Support.Infrastructure.Persistence;
using Support.Infrastructure.Persistence.Repositories;
using Support.Infrastructure.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Support.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSupportModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<SupportDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<IDisputeRepository, DisputeRepository>();
        services.AddScoped<IDisputeResolutionService, DisputeResolutionService>();

        services.AddValidatorsFromAssembly(typeof(OpenDisputeCommandValidator).Assembly);

        return services;
    }
}
