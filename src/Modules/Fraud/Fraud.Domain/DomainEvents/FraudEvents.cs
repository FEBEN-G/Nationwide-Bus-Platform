using BusPlatform.Shared.Domain.Common;
using BusPlatform.Shared.Domain.Events;
using Fraud.Domain.ValueObjects;

namespace Fraud.Domain.DomainEvents;

public record FraudAlertRaised(Guid AlertId, Guid UserId, Guid? BookingId, Guid? PaymentId, AlertType AlertType, SeverityLevel Severity) : DomainEvent;
public record FraudAlertInvestigated(Guid AlertId, Guid InvestigatorId) : DomainEvent;
public record FraudAlertResolved(Guid AlertId, bool IsConfirmedFraud, Guid ResolvedBy) : DomainEvent;
public record FraudAlertEscalated(Guid AlertId, SeverityLevel NewSeverity) : DomainEvent;
public record FraudConfirmed(Guid AlertId, Guid UserId, Guid? BookingId, Guid? PaymentId) : DomainEvent;
public record FraudAlertFalsePositive(Guid AlertId, Guid ResolvedBy) : DomainEvent;
