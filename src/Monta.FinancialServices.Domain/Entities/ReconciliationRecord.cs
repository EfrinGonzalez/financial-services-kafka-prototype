namespace Monta.FinancialServices.Domain.Entities;

public sealed class ReconciliationRecord
{
    public Guid Id { get; set; }
    public Guid ChargingSessionId { get; set; }
    public decimal ExpectedAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string CorrelationId { get; set; } = string.Empty;
}
