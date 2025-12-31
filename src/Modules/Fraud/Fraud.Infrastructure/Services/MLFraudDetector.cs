using Microsoft.Extensions.Logging;
using Microsoft.ML;
using Fraud.Domain.Services;
using Fraud.Domain.ValueObjects;

namespace Fraud.Infrastructure.Services;

public class MLFraudDetector : IFraudDetectionService
{
    private readonly ILogger<MLFraudDetector> _logger;
    // Note: PredictionEngine is not thread-safe for multi-tenant, 
    // but for demo/minimal impl we'll use a simple approach or stub.
    
    public MLFraudDetector(ILogger<MLFraudDetector> logger)
    {
        _logger = logger;
    }

    public async Task<FraudDetectionResult> DetectFraudAsync(Guid userId, Guid? bookingId, Guid? paymentId, decimal amount)
    {
        _logger.LogInformation("Analyzing fraud for user {UserId}, amount {Amount}", userId, amount);

        // STUB: Rule-based logic simulating ML for now unless model file is provided
        var score = 0m;
        var reasons = new List<string>();

        if (amount > 5000)
        {
            score += 40;
            reasons.Add("High transaction amount");
        }

        // Simulating some ML score addition
        var mlScore = new Random().Next(0, 30);
        score += mlScore;

        var isFraud = score > 60;
        
        return new FraudDetectionResult
        {
            IsFraud = isFraud,
            ConfidenceScore = score,
            AlertType = isFraud ? AlertType.SuspiciousActivity() : AlertType.SuspiciousActivity(),
            Severity = score > 80 ? SeverityLevel.Critical() : (score > 60 ? SeverityLevel.High() : SeverityLevel.Low()),
            Reasons = reasons
        };
    }
}
