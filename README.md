# Monta Financial Services Kafka Prototype (.NET 8)

Production-style local prototype showing how Monta Financial Services can use Apache Kafka to decouple EV charging completion from downstream finance operations.

## Purpose

This repository demonstrates a realistic, event-driven workflow:

1. Charging session completes.
2. API registers the session and calculates billable amount.
3. Application publishes `ChargingSessionCompletedEvent` to Kafka.
4. Three independent consumers process the same event in separate consumer groups:
   - Invoice projection
   - Ledger/audit entry
   - Reconciliation record

## Tech stack

- .NET 8, ASP.NET Core Web API
- Clean Architecture + CQRS + MediatR
- FluentValidation
- EF Core + SQLite
- Apache Kafka (Docker, KRaft mode)
- Serilog
- Swagger/OpenAPI
- xUnit tests

## Solution structure

- `src/Monta.FinancialServices.Api` – HTTP endpoints and startup composition.
- `src/Monta.FinancialServices.Application` – commands, queries, handlers, validation, abstraction ports.
- `src/Monta.FinancialServices.Domain` – core entities.
- `src/Monta.FinancialServices.Infrastructure` – EF Core DbContext and persistence composition.
- `src/Monta.FinancialServices.Contracts` – Kafka event contracts and topic constants.
- `src/Monta.FinancialServices.Kafka` – producer + hosted consumers + idempotency handling.
- `tests/*` – unit and integration test projects.

## Prerequisites

- Docker + Docker Compose
- .NET 8 SDK

## Running locally

```bash
make up
make run
```

- API Swagger: http://localhost:5000/swagger
- Health: http://localhost:5000/api/health
- Kafka UI: http://localhost:8085

## Sample flow

```bash
make seed
```

Then inspect:

- `GET /api/invoices`
- `GET /api/ledger`
- `GET /api/reconciliation`

## How to test

```bash
make test
```

## Topics and consumer groups

- `charging.sessions.completed`
- `finance.billing.events` (reserved for extension)
- DLQ topic `finance.dlq` (extension point)

Consumer groups:

- `finance.invoice.v1`
- `finance.ledger.v1`
- `finance.recon.v1`

Each group receives the same event independently.

## Outbox extension path

Current implementation publishes to Kafka after DB save in command handler for brevity.

To harden production behavior:

1. Persist integration events into `OutboxMessages` table in same transaction as `ChargingSession` write.
2. Add background outbox dispatcher to publish unprocessed outbox rows to Kafka.
3. Mark outbox rows as dispatched only on producer ack.
4. Keep existing consumer-side idempotency for effectively-once end-to-end processing.

## Azure Event Hubs mapping

This design maps naturally to Azure Event Hubs Kafka endpoint:

- Replace Kafka bootstrap servers with Event Hubs namespace host.
- Use SASL/SSL auth in Confluent configs.
- Keep topic/event contracts/consumer groups semantics (Event Hubs uses event hubs + consumer groups).

See docs:

- `docs/architecture.md`
- `docs/event-flows.md`
- `docs/kafka-explained.md`
- `docs/running-locally.md`
