using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Contracts.Events;
using Monta.FinancialServices.Domain.Entities;
using Monta.FinancialServices.Kafka.Configuration;

namespace Monta.FinancialServices.Kafka.Services;

public sealed class InvoiceConsumer : KafkaBackgroundConsumer
{
    public InvoiceConsumer(IServiceProvider serviceProvider, IOptions<KafkaOptions> options, ILogger<InvoiceConsumer> logger)
        : base(serviceProvider, options, logger, options.Value.InvoiceConsumerGroup) { }

    protected override string ConsumerName => "invoice-consumer";

    protected override Task HandleAsync(ChargingSessionCompletedEvent message, IAppDbContext db, string correlationId, CancellationToken cancellationToken)
    {
        db.Invoices.Add(new InvoiceRecord
        {
            Id = Guid.NewGuid(),
            ChargingSessionId = message.ChargingSessionId,
            UserAccountId = message.UserAccountId,
            Amount = message.TotalAmount,
            Currency = message.Currency,
            CorrelationId = correlationId,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });

        return Task.CompletedTask;
    }
}

public sealed class LedgerConsumer : KafkaBackgroundConsumer
{
    public LedgerConsumer(IServiceProvider serviceProvider, IOptions<KafkaOptions> options, ILogger<LedgerConsumer> logger)
        : base(serviceProvider, options, logger, options.Value.LedgerConsumerGroup) { }

    protected override string ConsumerName => "ledger-consumer";

    protected override Task HandleAsync(ChargingSessionCompletedEvent message, IAppDbContext db, string correlationId, CancellationToken cancellationToken)
    {
        db.LedgerEntries.Add(new LedgerEntry
        {
            Id = Guid.NewGuid(),
            ChargingSessionId = message.ChargingSessionId,
            Debit = 0m,
            Credit = message.TotalAmount,
            CorrelationId = correlationId,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        return Task.CompletedTask;
    }
}

public sealed class ReconciliationConsumer : KafkaBackgroundConsumer
{
    public ReconciliationConsumer(IServiceProvider serviceProvider, IOptions<KafkaOptions> options, ILogger<ReconciliationConsumer> logger)
        : base(serviceProvider, options, logger, options.Value.ReconciliationConsumerGroup) { }

    protected override string ConsumerName => "reconciliation-consumer";

    protected override Task HandleAsync(ChargingSessionCompletedEvent message, IAppDbContext db, string correlationId, CancellationToken cancellationToken)
    {
        db.ReconciliationRecords.Add(new ReconciliationRecord
        {
            Id = Guid.NewGuid(),
            ChargingSessionId = message.ChargingSessionId,
            ExpectedAmount = message.TotalAmount,
            Status = "Matched",
            CorrelationId = correlationId,
            CreatedAtUtc = DateTimeOffset.UtcNow
        });
        return Task.CompletedTask;
    }
}
