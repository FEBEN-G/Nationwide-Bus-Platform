using Fraud.Domain.ValueObjects;

namespace Fraud.Domain.Services;

public record FraudDetectionResult
{
    public bool IsFraud { get; init; }
    public decimal ConfidenceScore { get; init; }
    public AlertType AlertType { get; init; } = AlertType.SuspiciousActivity();
    public SeverityLevel Severity { get; init; } = SeverityLevel.Low();
    public List<string> Reasons { get; init; } = new();
    
    public static FraudDetectionResult None() => new() { IsFraud = false, ConfidenceScore = 0 };
}

public interface IFraudDetectionService
{
    Task<FraudDetectionResult> DetectFraudAsync(Guid userId, Guid? bookingId, Guid? paymentId, decimal amount);
}
