namespace Analytics.Application.DTOs;

public record MetricDTO(string Name, decimal Value, string Unit, decimal? Trend, string Category);

public record AnalyticsDashboardDTO(
    Guid DashboardId,
    Guid? ProviderId,
    DateTime GeneratedAt,
    DateTime StartDate,
    DateTime EndDate,
    IReadOnlyCollection<MetricDTO> Metrics);

public record RevenueReportDTO(decimal TotalRevenue, decimal AverageTicketPrice, int TotalBookings, DateTime Period);
