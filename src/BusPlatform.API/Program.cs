using CustomerExperience.API.Endpoints;
using CustomerExperience.Infrastructure;
using Notification.API.Endpoints;
using Identity.API.Endpoints;
using Provider.API.Endpoints;
using Ticketing.API.Endpoints;
using Payment.API.Endpoints;
using Notification.Infrastructure;
using Support.API.Endpoints;
using Support.Infrastructure;
using Identity.Infrastructure;
using Provider.Infrastructure;
using Ticketing.Infrastructure;
using Payment.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Action<DbContextOptionsBuilder> dbOptions = options =>
{
    if (string.IsNullOrEmpty(connectionString) || connectionString == "InMemory")
        options.UseInMemoryDatabase("BusPlatformDb");
    else
        options.UseNpgsql(connectionString);
};

// Register Modules
builder.Services.AddIdentityModule(builder.Configuration, dbOptions);
builder.Services.AddProviderModule(builder.Configuration, dbOptions);
builder.Services.AddTicketingModule(builder.Configuration, dbOptions);
builder.Services.AddPaymentModule(builder.Configuration, dbOptions);
builder.Services.AddCustomerExperienceModule(builder.Configuration, dbOptions);
builder.Services.AddSupportModule(builder.Configuration, dbOptions);
builder.Services.AddNotificationModule(builder.Configuration, dbOptions);

// Consolidated MediatR Registration to avoid overrides
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(Identity.Application.Commands.RegisterUser.RegisterUserCommand).Assembly,
    typeof(CustomerExperience.Application.Commands.SubmitReview.SubmitReviewCommand).Assembly,
    typeof(Support.Application.Commands.OpenDispute.OpenDisputeCommand).Assembly,
    typeof(Notification.Application.Queries.GetUserNotifications.GetUserNotificationsQuery).Assembly
    // Add others as needed
));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Map Module Endpoints
app.MapIdentityEndpoints();
app.MapProviderEndpoints();
app.MapTicketingEndpoints();
app.MapPaymentEndpoints();
app.MapReviewsEndpoints();
app.MapDisputesEndpoints();
app.MapNotificationsEndpoints();

app.Run();

public partial class Program { }
