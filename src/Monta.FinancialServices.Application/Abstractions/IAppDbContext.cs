using Microsoft.EntityFrameworkCore;
using Monta.FinancialServices.Domain.Entities;

namespace Monta.FinancialServices.Application.Abstractions;

public interface IAppDbContext
{
    DbSet<ChargingSession> ChargingSessions { get; }
    DbSet<InvoiceRecord> Invoices { get; }
    DbSet<LedgerEntry> LedgerEntries { get; }
    DbSet<ReconciliationRecord> ReconciliationRecords { get; }
    DbSet<ProcessedMessage> ProcessedMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
