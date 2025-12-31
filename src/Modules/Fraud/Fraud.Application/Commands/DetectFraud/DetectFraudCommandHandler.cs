using MediatR;
using Fraud.Application.DTOs;
using Fraud.Domain.Aggregates;
using Fraud.Domain.Interfaces.IRepositories;
using Fraud.Domain.ValueObjects;
using Fraud.Domain.Services;

namespace Fraud.Application.Commands.DetectFraud;

public class DetectFraudCommandHandler : IRequestHandler<DetectFraudCommand, AnomalyDetectionResultDTO>
{
    private readonly IFraudAlertRepository _repository;
    private readonly IFraudDetectionService _detectionService;

    public DetectFraudCommandHandler(IFraudAlertRepository repository, IFraudDetectionService detectionService)
    {
        _repository = repository;
        _detectionService = detectionService;
    }

    public async Task<AnomalyDetectionResultDTO> Handle(DetectFraudCommand request, CancellationToken cancellationToken)
    {
        // Call Domain Service (which might use ML model in Infrastructure)
        var result = await _detectionService.DetectFraudAsync(request.UserId, request.BookingId, request.PaymentId, request.Amount);

        if (result.IsFraud)
        {
            var alert = new FraudAlert(
                request.UserId, 
                request.BookingId, 
                request.PaymentId, 
                result.AlertType, 
                result.Severity, 
                string.Join(", ", result.Reasons), 
                result.ConfidenceScore);
            
            await _repository.AddAsync(alert);
        }

        return new AnomalyDetectionResultDTO(
            result.IsFraud, 
            result.ConfidenceScore, 
            result.AlertType.Value, 
            result.Severity.Value, 
            result.Reasons);
    }
}
