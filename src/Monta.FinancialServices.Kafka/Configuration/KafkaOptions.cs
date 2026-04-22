namespace Monta.FinancialServices.Kafka.Configuration;

public sealed class KafkaOptions
{
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string InvoiceConsumerGroup { get; set; } = "finance.invoice.v1";
    public string LedgerConsumerGroup { get; set; } = "finance.ledger.v1";
    public string ReconciliationConsumerGroup { get; set; } = "finance.recon.v1";
}
