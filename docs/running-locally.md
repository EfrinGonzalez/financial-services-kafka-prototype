# Running locally

## 1. Start Kafka infrastructure

```bash
docker compose up -d
```

Services:
- Kafka broker on `localhost:9092`
- Kafka UI on `http://localhost:8085`

## 2. Run API

```bash
dotnet run --project src/Monta.FinancialServices.Api
```

Swagger should be available at `http://localhost:5000/swagger`.

## 3. Trigger scenario

```bash
bash scripts/seed-demo.sh
```

## 4. Verify results

```bash
curl http://localhost:5000/api/invoices
curl http://localhost:5000/api/ledger
curl http://localhost:5000/api/reconciliation
```

## 5. Inspect Kafka messages

Open Kafka UI and inspect topic `charging.sessions.completed`.
Observe key, value, headers (including correlation-id).

## 6. Docker runtime diagram

```mermaid
graph TD
  Client --> API[ASP.NET Core API]
  API --> SQLite[(SQLite file)]
  API --> Kafka[(Kafka broker:9092)]
  Kafka --> KUI[Kafka UI:8085]
  API --> C1[Invoice Consumer Group]
  API --> C2[Ledger Consumer Group]
  API --> C3[Reconciliation Consumer Group]
```
