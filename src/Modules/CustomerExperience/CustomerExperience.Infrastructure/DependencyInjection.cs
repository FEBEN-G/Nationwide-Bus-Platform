using CustomerExperience.Application.Commands.SubmitReview;
using CustomerExperience.Domain.Interfaces.IRepositories;
using CustomerExperience.Infrastructure.Persistence;
using CustomerExperience.Infrastructure.Persistence.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerExperience.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCustomerExperienceModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<CustomerExperienceDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<IReviewRepository, ReviewRepository>();


        services.AddValidatorsFromAssembly(typeof(SubmitReviewCommandValidator).Assembly);

        return services;
    }
}
