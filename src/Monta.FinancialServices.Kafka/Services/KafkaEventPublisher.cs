using Confluent.Kafka;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Kafka.Configuration;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Monta.FinancialServices.Kafka.Services;

public sealed class KafkaEventPublisher : IEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;

    public KafkaEventPublisher(IOptions<KafkaOptions> options)
    {
        var config = new ProducerConfig { BootstrapServers = options.Value.BootstrapServers, Acks = Acks.All, EnableIdempotence = true };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishAsync<T>(string topic, string key, T payload, IDictionary<string, string>? headers, CancellationToken cancellationToken)
    {
        var messageHeaders = new Headers();
        if (headers is not null)
        {
            foreach (var kv in headers)
            {
                messageHeaders.Add(kv.Key, System.Text.Encoding.UTF8.GetBytes(kv.Value));
            }
        }

        var message = new Message<string, string>
        {
            Key = key,
            Value = JsonSerializer.Serialize(payload),
            Headers = messageHeaders
        };

        await _producer.ProduceAsync(topic, message, cancellationToken);
    }

    public void Dispose() => _producer.Dispose();
}
