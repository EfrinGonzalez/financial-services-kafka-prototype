namespace Monta.FinancialServices.Api.Models;

public sealed record RegisterCompletedChargingSessionRequest(
    string CpoId,
    string EvseId,
    string UserAccountId,
    decimal EnergyKwh,
    decimal PricePerKwh,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc);
