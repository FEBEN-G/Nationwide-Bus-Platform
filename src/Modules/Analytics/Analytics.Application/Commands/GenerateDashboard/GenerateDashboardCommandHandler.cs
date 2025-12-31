using MediatR;
using Analytics.Domain.Aggregates;
using Analytics.Domain.Interfaces.IRepositories;
using Analytics.Domain.ValueObjects;

namespace Analytics.Application.Commands.GenerateDashboard;

public class GenerateDashboardCommandHandler : IRequestHandler<GenerateDashboardCommand, Guid>
{
    private readonly IAnalyticsDashboardRepository _repository;

    public GenerateDashboardCommandHandler(IAnalyticsDashboardRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(GenerateDashboardCommand request, CancellationToken cancellationToken)
    {
        var timeRange = new TimeRange(request.StartDate, request.EndDate, request.Granularity);
        var dashboard = new AnalyticsDashboard(request.ProviderId, request.UserId, timeRange);
        
        // In a real system, we'd trigger metric calculation here.
        // For now, we'll just save the dashboard shell.
        
        await _repository.AddAsync(dashboard);
        return dashboard.Id;
    }
}
