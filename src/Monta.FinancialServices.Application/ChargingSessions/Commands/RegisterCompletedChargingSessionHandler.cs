using MediatR;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Contracts.Constants;
using Monta.FinancialServices.Contracts.Events;
using Monta.FinancialServices.Domain.Entities;

namespace Monta.FinancialServices.Application.ChargingSessions.Commands;

public sealed class RegisterCompletedChargingSessionHandler : IRequestHandler<RegisterCompletedChargingSessionCommand, Guid>
{
    private readonly IAppDbContext _db;
    private readonly IEventPublisher _eventPublisher;

    public RegisterCompletedChargingSessionHandler(IAppDbContext db, IEventPublisher eventPublisher)
    {
        _db = db;
        _eventPublisher = eventPublisher;
    }

    public async Task<Guid> Handle(RegisterCompletedChargingSessionCommand request, CancellationToken cancellationToken)
    {
        var sessionId = Guid.NewGuid();
        var correlationId = string.IsNullOrWhiteSpace(request.CorrelationId) ? Guid.NewGuid().ToString("N") : request.CorrelationId!;
        var totalAmount = Math.Round(request.EnergyKwh * request.PricePerKwh, 2, MidpointRounding.AwayFromZero);

        var session = new ChargingSession
        {
            Id = sessionId,
            CpoId = request.CpoId,
            EvseId = request.EvseId,
            UserAccountId = request.UserAccountId,
            EnergyKwh = request.EnergyKwh,
            PricePerKwh = request.PricePerKwh,
            TotalAmount = totalAmount,
            StartedAtUtc = request.StartedAtUtc,
            CompletedAtUtc = request.CompletedAtUtc,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        _db.ChargingSessions.Add(session);
        await _db.SaveChangesAsync(cancellationToken);

        var integrationEvent = new ChargingSessionCompletedEvent(
            Guid.NewGuid(),
            correlationId,
            session.Id,
            session.UserAccountId,
            session.CpoId,
            session.EvseId,
            session.EnergyKwh,
            session.PricePerKwh,
            session.TotalAmount,
            "EUR",
            session.CompletedAtUtc,
            DateTimeOffset.UtcNow);

        var headers = new Dictionary<string, string>
        {
            ["correlation-id"] = correlationId,
            ["event-type"] = nameof(ChargingSessionCompletedEvent)
        };

        await _eventPublisher.PublishAsync(KafkaTopics.ChargingSessionsCompleted, session.CpoId, integrationEvent, headers, cancellationToken);

        return sessionId;
    }
}
