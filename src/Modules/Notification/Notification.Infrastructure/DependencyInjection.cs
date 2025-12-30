using Notification.Application.Queries.GetUserNotifications;
using Notification.Domain.Interfaces.IRepositories;
using Notification.Domain.Services;
using Notification.Infrastructure.Persistence;
using Notification.Infrastructure.Persistence.Repositories;
using Notification.Infrastructure.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Notification.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationModule(this IServiceCollection services, IConfiguration configuration, Action<DbContextOptionsBuilder>? dbOptions = null)
    {
        services.AddDbContext<NotificationDbContext>(dbOptions ?? (options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"))));

        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationService, NotificationService>();


        // Add Validators if any (Placeholder for future)
        // services.AddValidatorsFromAssembly(...);

        return services;
    }
}
