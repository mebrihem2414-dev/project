# 14 — Build status

Last updated: 11 December 2026

## Green

- `dotnet build` clean, `dotnet test` 9/9 passing.
- Vertical slice proven end to end against `FakeErpDataSource`:
  - sales question returns the ERP figure and passes the response verifier
  - a branch outside the user's scope is refused with `SCOPE_DENIED` and audited
  - a missing branch produces a clarifying question
- Hash-chained audit log with `VerifyChainAsync`.
- SSE streaming contract implemented on `/api/v1/conversations/{id}/messages`.

## Built as a port, not yet a real adapter

| Port | Shipped adapter | Next adapter |
|---|---|---|
| `ILlmClient` | `DeterministicLlmClient` (keyword intent, template answer) | `LlamaServerClient` over the OpenAI-compatible endpoint |
| `ISttClient` | none | whisper.cpp sidecar |
| `ITtsClient` | none | Piper sidecar |
| `IErpDataSource` | `FakeErpDataSource` (seeded, deterministic) | `PostgresErpDataSource` once the schema arrives |
| `IKnowledgeIndex` | none | pgvector, hybrid BM25 + vector with ACL filters |

## Known gaps against the spec

1. Auth is header-based and development only. OIDC plus MFA per `docs/04-SECURITY.md` is not built.
2. Persistence uses SQLite for the walking skeleton; the model is written for PostgreSQL with RLS.
3. No Blazor UI beyond the template shell; no SignalR hub yet (the event contract is in place).
4. No eval harness wired to CI, though `docs/09-TESTING-EVALS.md` defines the cases.
5. `VoiceErp.AppHost` (Aspire) is not scaffolded, to keep the build free of workload dependencies.

## Honest statement about "production ready"

This is a correct, tested skeleton that a team can build on. It is not production ready and cannot be
made so in one night: production readiness here means the real ERP adapter, real local models on
target hardware, load and latency budgets, security review, and a pilot with one customer.
