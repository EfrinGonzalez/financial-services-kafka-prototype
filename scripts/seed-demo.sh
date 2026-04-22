#!/usr/bin/env bash
set -euo pipefail

BASE_URL="${1:-http://localhost:5000}"
CORRELATION_ID="demo-$(date +%s)"

curl -sS -X POST "$BASE_URL/api/charging-sessions/complete" \
  -H 'Content-Type: application/json' \
  -H "x-correlation-id: $CORRELATION_ID" \
  -d '{
    "cpoId":"DK-MONTA-01",
    "evseId":"EVSE-1001",
    "userAccountId":"acct-9911",
    "energyKwh":44.6,
    "pricePerKwh":0.39,
    "startedAtUtc":"2026-04-21T10:00:00Z",
    "completedAtUtc":"2026-04-21T11:12:00Z"
  }'

echo
echo "Submitted demo command with correlation id: $CORRELATION_ID"
