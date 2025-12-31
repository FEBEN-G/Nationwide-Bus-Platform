using MediatR;
using Fraud.Application.DTOs;

namespace Fraud.Application.Commands.DetectFraud;

public record DetectFraudCommand(
    Guid UserId, 
    Guid? BookingId, 
    Guid? PaymentId, 
    decimal Amount, 
    string? IPAddress, 
    string? DeviceId) : IRequest<AnomalyDetectionResultDTO>;
