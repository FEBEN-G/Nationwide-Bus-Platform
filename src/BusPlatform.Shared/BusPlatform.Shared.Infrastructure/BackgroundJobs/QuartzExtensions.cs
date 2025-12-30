using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace BusPlatform.Shared.Infrastructure.BackgroundJobs;

public static class QuartzExtensions
{
    public static IServiceCollection AddQuartzInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IOutboxPublisher, OutboxPublisher>();

        services.AddQuartz(q =>
        {
            q.UseMicrosoftDependencyInjectionJobFactory();

            var jobKey = new JobKey("OutboxPublisherJob");
            q.AddJob<OutboxPublisherJob>(opts => opts.WithIdentity(jobKey));

            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity("OutboxPublisherJob-trigger")
                .WithSimpleSchedule(x => x
                    .WithIntervalInSeconds(30)
                    .RepeatForever()));
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
