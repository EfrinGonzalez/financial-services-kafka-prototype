# Event Flows

## 1) Charging completion flow

```mermaid
sequenceDiagram
  participant Client
  participant API
  participant App as Application Handler
  participant DB as SQLite
  participant Kafka

  Client->>API: POST /api/charging-sessions/complete
  API->>App: RegisterCompletedChargingSessionCommand
  App->>DB: Save ChargingSession
  App->>Kafka: Publish ChargingSessionCompletedEvent
  API-->>Client: 202 Accepted + session id
```

## 2) Consumer processing flow

```mermaid
flowchart LR
  Topic[(charging.sessions.completed)] --> G1[Invoice Consumer Group]
  Topic --> G2[Ledger Consumer Group]
  Topic --> G3[Reconciliation Consumer Group]

  G1 --> INV[(InvoiceRecord)]
  G2 --> LED[(LedgerEntry)]
  G3 --> REC[(ReconciliationRecord)]
```

## 3) Retry/error flow (simplified)

```mermaid
flowchart TD
  A[Consume event] --> B{Valid payload?}
  B -- No --> C[Commit offset and skip]
  B -- Yes --> D{Already processed?}
  D -- Yes --> E[Commit offset]
  D -- No --> F[Process + persist projection]
  F --> G[Persist ProcessedMessage]
  G --> H[Commit offset]
  F -->|Exception| I[Log and delay]
  I --> A
```
