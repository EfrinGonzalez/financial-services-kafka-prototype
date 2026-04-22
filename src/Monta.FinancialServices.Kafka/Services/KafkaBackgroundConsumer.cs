using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Contracts.Constants;
using Monta.FinancialServices.Contracts.Events;
using Monta.FinancialServices.Domain.Entities;
using Monta.FinancialServices.Kafka.Configuration;
using System.Text;
using System.Text.Json;

namespace Monta.FinancialServices.Kafka.Services;

public abstract class KafkaBackgroundConsumer : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger _logger;
    private readonly string _consumerGroup;
    private readonly KafkaOptions _options;

    protected KafkaBackgroundConsumer(IServiceProvider serviceProvider, IOptions<KafkaOptions> options, ILogger logger, string consumerGroup)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _consumerGroup = consumerGroup;
        _options = options.Value;
    }

    protected abstract string ConsumerName { get; }
    protected abstract Task HandleAsync(ChargingSessionCompletedEvent message, IAppDbContext db, string correlationId, CancellationToken cancellationToken);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _consumerGroup,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(config).Build();
        consumer.Subscribe(KafkaTopics.ChargingSessionsCompleted);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var cr = consumer.Consume(stoppingToken);
                if (cr is null) continue;

                var evt = JsonSerializer.Deserialize<ChargingSessionCompletedEvent>(cr.Message.Value);
                if (evt is null)
                {
                    consumer.Commit(cr);
                    continue;
                }

                var correlationId = cr.Message.Headers?.TryGetLastBytes("correlation-id", out var bytes) == true
                    ? Encoding.UTF8.GetString(bytes)
                    : evt.CorrelationId;

                using var scope = _serviceProvider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

                var dedupeKey = evt.EventId.ToString();
                var alreadyProcessed = db.ProcessedMessages.Any(x => x.ConsumerName == ConsumerName && x.MessageId == dedupeKey);
                if (alreadyProcessed)
                {
                    consumer.Commit(cr);
                    continue;
                }

                await HandleAsync(evt, db, correlationId, stoppingToken);

                db.ProcessedMessages.Add(new ProcessedMessage
                {
                    Id = Guid.NewGuid(),
                    ConsumerName = ConsumerName,
                    MessageId = dedupeKey,
                    ProcessedAtUtc = DateTimeOffset.UtcNow
                });

                await db.SaveChangesAsync(stoppingToken);
                consumer.Commit(cr);
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error in {ConsumerName}", ConsumerName);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception in {ConsumerName}", ConsumerName);
                await Task.Delay(2000, stoppingToken);
            }
        }
    }
}
