namespace Monta.FinancialServices.Contracts.Events;

public sealed record ChargingSessionCompletedEvent(
    Guid EventId,
    string CorrelationId,
    Guid ChargingSessionId,
    string UserAccountId,
    string CpoId,
    string EvseId,
    decimal EnergyKwh,
    decimal PricePerKwh,
    decimal TotalAmount,
    string Currency,
    DateTimeOffset CompletedAtUtc,
    DateTimeOffset OccurredAtUtc);
