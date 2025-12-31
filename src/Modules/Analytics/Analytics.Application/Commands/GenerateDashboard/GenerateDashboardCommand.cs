using MediatR;
using Analytics.Domain.ValueObjects;

namespace Analytics.Application.Commands.GenerateDashboard;

public record GenerateDashboardCommand(
    Guid? ProviderId, 
    Guid? UserId, 
    DateTime StartDate, 
    DateTime EndDate, 
    Granularity Granularity) : IRequest<Guid>;
