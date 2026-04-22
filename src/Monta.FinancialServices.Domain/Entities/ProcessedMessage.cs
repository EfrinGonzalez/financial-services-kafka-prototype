namespace Monta.FinancialServices.Domain.Entities;

public sealed class ProcessedMessage
{
    public Guid Id { get; set; }
    public string ConsumerName { get; set; } = string.Empty;
    public string MessageId { get; set; } = string.Empty;
    public DateTimeOffset ProcessedAtUtc { get; set; }
}
