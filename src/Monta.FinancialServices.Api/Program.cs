using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Monta.FinancialServices.Api.Models;
using Monta.FinancialServices.Application.ChargingSessions.Commands;
using Monta.FinancialServices.Application.ChargingSessions.Queries;
using Monta.FinancialServices.Application.Common;
using Monta.FinancialServices.Infrastructure;
using Monta.FinancialServices.Infrastructure.Persistence;
using Monta.FinancialServices.Kafka;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) => cfg.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddKafka(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddKafka(setup =>
    {
        setup.BootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? "localhost:9092";
    }, name: "kafka");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FinancialServicesDbContext>();
    await db.Database.EnsureCreatedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/api/health");

app.MapPost("/api/charging-sessions/complete", async (
    RegisterCompletedChargingSessionRequest request,
    IMediator mediator,
    IValidator<RegisterCompletedChargingSessionCommand> validator,
    HttpContext httpContext,
    CancellationToken ct) =>
{
    var command = new RegisterCompletedChargingSessionCommand(
        request.CpoId,
        request.EvseId,
        request.UserAccountId,
        request.EnergyKwh,
        request.PricePerKwh,
        request.StartedAtUtc,
        request.CompletedAtUtc,
        httpContext.Request.Headers["x-correlation-id"].FirstOrDefault());

    var validation = await validator.ValidateAsync(command, ct);
    if (!validation.IsValid)
    {
        return Results.ValidationProblem(validation.ToDictionary());
    }

    var id = await mediator.Send(command, ct);
    return Results.Accepted($"/api/charging-sessions/{id}", new { chargingSessionId = id });
});

app.MapGet("/api/charging-sessions/{id:guid}", async (Guid id, IMediator mediator, CancellationToken ct) =>
{
    var session = await mediator.Send(new GetChargingSessionByIdQuery(id), ct);
    return session is null ? Results.NotFound() : Results.Ok(session);
});

app.MapGet("/api/invoices", async (IMediator mediator, CancellationToken ct) => Results.Ok(await mediator.Send(new GetInvoicesQuery(), ct)));
app.MapGet("/api/ledger", async (IMediator mediator, CancellationToken ct) => Results.Ok(await mediator.Send(new GetLedgerEntriesQuery(), ct)));
app.MapGet("/api/reconciliation", async (IMediator mediator, CancellationToken ct) => Results.Ok(await mediator.Send(new GetReconciliationRecordsQuery(), ct)));

app.Run();
