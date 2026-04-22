using MediatR;

namespace Monta.FinancialServices.Application.ChargingSessions.Commands;

public sealed record RegisterCompletedChargingSessionCommand(
    string CpoId,
    string EvseId,
    string UserAccountId,
    decimal EnergyKwh,
    decimal PricePerKwh,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    string? CorrelationId) : IRequest<Guid>;
