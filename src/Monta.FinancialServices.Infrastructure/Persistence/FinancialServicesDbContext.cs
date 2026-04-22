using Microsoft.EntityFrameworkCore;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Domain.Entities;

namespace Monta.FinancialServices.Infrastructure.Persistence;

public sealed class FinancialServicesDbContext : DbContext, IAppDbContext
{
    public FinancialServicesDbContext(DbContextOptions<FinancialServicesDbContext> options) : base(options) { }

    public DbSet<ChargingSession> ChargingSessions => Set<ChargingSession>();
    public DbSet<InvoiceRecord> Invoices => Set<InvoiceRecord>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<ReconciliationRecord> ReconciliationRecords => Set<ReconciliationRecord>();
    public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChargingSession>().HasKey(x => x.Id);
        modelBuilder.Entity<InvoiceRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<LedgerEntry>().HasKey(x => x.Id);
        modelBuilder.Entity<ReconciliationRecord>().HasKey(x => x.Id);
        modelBuilder.Entity<ProcessedMessage>().HasKey(x => x.Id);

        modelBuilder.Entity<ProcessedMessage>()
            .HasIndex(x => new { x.ConsumerName, x.MessageId })
            .IsUnique();
    }
}
