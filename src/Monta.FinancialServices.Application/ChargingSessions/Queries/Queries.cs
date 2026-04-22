using MediatR;
using Microsoft.EntityFrameworkCore;
using Monta.FinancialServices.Application.Abstractions;
using Monta.FinancialServices.Domain.Entities;

namespace Monta.FinancialServices.Application.ChargingSessions.Queries;

public sealed record GetChargingSessionByIdQuery(Guid Id) : IRequest<ChargingSession?>;
public sealed record GetInvoicesQuery : IRequest<IReadOnlyList<InvoiceRecord>>;
public sealed record GetLedgerEntriesQuery : IRequest<IReadOnlyList<LedgerEntry>>;
public sealed record GetReconciliationRecordsQuery : IRequest<IReadOnlyList<ReconciliationRecord>>;

public sealed class GetChargingSessionByIdHandler : IRequestHandler<GetChargingSessionByIdQuery, ChargingSession?>
{
    private readonly IAppDbContext _db;
    public GetChargingSessionByIdHandler(IAppDbContext db) => _db = db;

    public Task<ChargingSession?> Handle(GetChargingSessionByIdQuery request, CancellationToken cancellationToken) =>
        _db.ChargingSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
}

public sealed class GetInvoicesHandler : IRequestHandler<GetInvoicesQuery, IReadOnlyList<InvoiceRecord>>
{
    private readonly IAppDbContext _db;
    public GetInvoicesHandler(IAppDbContext db) => _db = db;

    public async Task<IReadOnlyList<InvoiceRecord>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken) =>
        await _db.Invoices.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
}

public sealed class GetLedgerEntriesHandler : IRequestHandler<GetLedgerEntriesQuery, IReadOnlyList<LedgerEntry>>
{
    private readonly IAppDbContext _db;
    public GetLedgerEntriesHandler(IAppDbContext db) => _db = db;

    public async Task<IReadOnlyList<LedgerEntry>> Handle(GetLedgerEntriesQuery request, CancellationToken cancellationToken) =>
        await _db.LedgerEntries.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
}

public sealed class GetReconciliationRecordsHandler : IRequestHandler<GetReconciliationRecordsQuery, IReadOnlyList<ReconciliationRecord>>
{
    private readonly IAppDbContext _db;
    public GetReconciliationRecordsHandler(IAppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ReconciliationRecord>> Handle(GetReconciliationRecordsQuery request, CancellationToken cancellationToken) =>
        await _db.ReconciliationRecords.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
}
