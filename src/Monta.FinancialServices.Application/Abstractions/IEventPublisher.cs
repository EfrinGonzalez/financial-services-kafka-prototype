namespace Monta.FinancialServices.Application.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, string key, T payload, IDictionary<string, string>? headers, CancellationToken cancellationToken);
}
