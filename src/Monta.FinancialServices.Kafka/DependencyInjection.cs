using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Kafka.Configuration;
using Monta.FinancialServices.Kafka.Services;

namespace Monta.FinancialServices.Kafka;

public static class DependencyInjection
{
    public static IServiceCollection AddKafka(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<KafkaOptions>(configuration.GetSection("Kafka"));
        services.AddSingleton<IEventPublisher, KafkaEventPublisher>();
        services.AddHostedService<InvoiceConsumer>();
        services.AddHostedService<LedgerConsumer>();
        services.AddHostedService<ReconciliationConsumer>();
        return services;
    }
}
