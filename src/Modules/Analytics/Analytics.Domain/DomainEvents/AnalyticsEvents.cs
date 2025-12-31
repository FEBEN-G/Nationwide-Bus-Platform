using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Events;
using Analytics.Domain.ValueObjects;

namespace Analytics.Domain.DomainEvents;

public record AnalyticsDashboardCreated(Guid DashboardId, Guid? ProviderId, Guid? UserId, TimeRange TimeRange) : DomainEvent;
public record AnalyticsUpdated(Guid DashboardId, Guid? ProviderId, int MetricsCount) : DomainEvent;
public record DashboardRefreshed(Guid DashboardId) : DomainEvent;
