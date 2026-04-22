namespace Monta.FinancialServices.Domain.Entities;

public sealed class InvoiceRecord
{
    public Guid Id { get; set; }
    public Guid ChargingSessionId { get; set; }
    public string UserAccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}
