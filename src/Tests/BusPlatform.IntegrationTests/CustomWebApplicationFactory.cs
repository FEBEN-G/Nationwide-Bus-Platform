using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Identity.Infrastructure.Persistence;
using Provider.Infrastructure.Persistence;
using Ticketing.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence;
using CustomerExperience.Infrastructure.Persistence;
using Support.Infrastructure.Persistence;
using Notification.Infrastructure.Persistence;
using Microsoft.AspNetCore.TestHost;
using BusPlatform.Shared.Infrastructure.Outbox;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace BusPlatform.IntegrationTests;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "InMemory"
            });
        });
    }

    private void SwapDbContext<TContext>(IServiceCollection services) where TContext : DbContext
    {
        services.RemoveAll(typeof(DbContextOptions<TContext>));
        services.RemoveAll(typeof(TContext));

        services.AddDbContext<TContext>(options =>
        {
            options.UseInMemoryDatabase($"InMemoryDbForTesting_{typeof(TContext).Name}");
        });
    }
}
