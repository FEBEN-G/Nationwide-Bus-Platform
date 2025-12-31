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
using Tracking.Infrastructure;
using Analytics.Infrastructure;
using Fraud.Infrastructure;
using Tracking.API.Endpoints;
using Analytics.API.Endpoints;
using Fraud.API.Endpoints;
using Tracking.Infrastructure.Services.Hubs;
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
builder.Services.AddTrackingModule(builder.Configuration, dbOptions);
builder.Services.AddAnalyticsModule(builder.Configuration, dbOptions);
builder.Services.AddFraudModule(builder.Configuration, dbOptions);

builder.Services.AddSignalR();

// Consolidated MediatR Registration to avoid overrides
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
    typeof(Identity.Application.Commands.RegisterUser.RegisterUserCommand).Assembly,
    typeof(CustomerExperience.Application.Commands.SubmitReview.SubmitReviewCommand).Assembly,
    typeof(Support.Application.Commands.OpenDispute.OpenDisputeCommand).Assembly,
    typeof(Notification.Application.Queries.GetUserNotifications.GetUserNotificationsQuery).Assembly,
    typeof(Tracking.Application.Commands.UpdateTripLocation.UpdateTripLocationCommand).Assembly,
    typeof(Analytics.Application.Commands.GenerateDashboard.GenerateDashboardCommand).Assembly,
    typeof(Fraud.Application.Commands.DetectFraud.DetectFraudCommand).Assembly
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
app.MapTrackingEndpoints();
app.MapAnalyticsEndpoints();
app.MapFraudEndpoints();

app.MapHub<TrackingHub>("/hubs/tracking");

app.Run();

public partial class Program { }
