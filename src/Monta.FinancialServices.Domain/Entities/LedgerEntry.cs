namespace Monta.FinancialServices.Domain.Entities;

public sealed class LedgerEntry
{
    public Guid Id { get; set; }
    public Guid ChargingSessionId { get; set; }
    public string AccountCode { get; set; } = "CHARGING_REVENUE";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}
