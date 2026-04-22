# Architecture

## Clean Architecture boundaries

- **Domain**: entities (`ChargingSession`, `InvoiceRecord`, etc.).
- **Application**: CQRS commands/queries, validators, orchestration, abstractions (`IEventPublisher`, `IAppDbContext`).
- **Infrastructure**: EF Core + SQLite persistence implementation.
- **Kafka**: producer and consumer adapters.
- **API**: transport layer with minimal APIs, Swagger, health checks.

## CQRS structure

- Command: `RegisterCompletedChargingSessionCommand`
- Queries:
  - `GetChargingSessionByIdQuery`
  - `GetInvoicesQuery`
  - `GetLedgerEntriesQuery`
  - `GetReconciliationRecordsQuery`

## Kafka integration responsibilities

- Producer in `KafkaEventPublisher`.
- Three background consumers, each with dedicated consumer group.
- Shared base consumer handles:
  - poll + deserialize
  - correlation-id extraction
  - idempotency check using `ProcessedMessages`
  - retry delay on exception

## Project responsibilities

```mermaid
graph LR
  API[Monta.FinancialServices.Api] --> APP[Monta.FinancialServices.Application]
  APP --> DOMAIN[Monta.FinancialServices.Domain]
  API --> INFRA[Monta.FinancialServices.Infrastructure]
  API --> KAFKA[Monta.FinancialServices.Kafka]
  KAFKA --> CONTRACTS[Monta.FinancialServices.Contracts]
  APP --> CONTRACTS
  INFRA --> DOMAIN
```
