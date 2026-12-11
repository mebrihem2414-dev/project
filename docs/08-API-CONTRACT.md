# 08 — API Contract (v1)

Conventions: REST under `/api/v1`, JSON, RFC 7807 problem details, `Idempotency-Key` on POST actions, pagination via cursor, OpenAPI published, versioned, correlation id `X-Request-Id`.

## Auth
`POST /connect/token` (OIDC), `POST /api/v1/auth/mfa/verify`

## Assistant
- `POST /api/v1/conversations` → create
- `POST /api/v1/conversations/{id}/messages` (text) → SSE stream of events
- `GET /api/v1/conversations/{id}` / `DELETE`
- `GET /api/v1/answers/{turnId}/provenance`

## Realtime (SignalR hub `/hubs/assistant`)
Client→Server: `StartSession(locale, voice)`, `AudioChunk(bytes)`, `EndUtterance`, `Interrupt`, `SendText(text)`, `Confirm(actionId, proof)`.
Server→Client events: `TranscriptPartial`, `TranscriptFinal`, `ToolStarted`, `ToolFinished(summary)`, `ClarifyingQuestion`, `TextDelta`, `AudioChunk`, `AnswerCompleted(provenanceId)`, `ActionProposed`, `Error(code)`.

## Admin
Tenants, users, roles, branches+aliases, connectors (test connection), tools settings, audit query/export, memory & knowledge CRUD, report templates/schedules, eval dashboard, health (`/health/live`, `/health/ready`, per-dependency).

## Error codes
`AUTH_DENIED`, `SCOPE_DENIED`, `TOOL_ARGS_INVALID`, `AMBIGUOUS_ENTITY`, `ERP_UNAVAILABLE`, `LLM_UNAVAILABLE`, `VERIFY_FAILED`, `RATE_LIMITED`, `ACTION_EXPIRED`.
