namespace Fraud.Application.DTOs;

public record FraudAlertDTO(
    Guid AlertId, 
    Guid UserId, 
    string AlertType, 
    string Severity, 
    string Description, 
    DateTime DetectedAt, 
    string Status, 
    decimal ConfidenceScore);

public record FraudPatternDTO(Guid PatternId, string Name, string Description, decimal RiskWeight, bool IsActive);

public record AnomalyDetectionResultDTO(bool IsFraud, decimal ConfidenceScore, string AlertType, string Severity, List<string> Reasons);

public record FraudStatsDTO(int TotalAlerts, int ResolvedFraud, int FalsePositives, decimal AverageConfidence);
