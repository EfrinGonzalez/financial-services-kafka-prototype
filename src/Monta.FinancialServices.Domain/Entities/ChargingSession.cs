namespace Monta.FinancialServices.Domain.Entities;

public sealed class ChargingSession
{
    public Guid Id { get; set; }
    public string CpoId { get; set; } = string.Empty;
    public string EvseId { get; set; } = string.Empty;
    public string UserAccountId { get; set; } = string.Empty;
    public decimal EnergyKwh { get; set; }
    public decimal PricePerKwh { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset CompletedAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
