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

## Local LLM verified on CPU

`LlamaServerClient` was exercised against `Qwen2.5-1.5B-Instruct-Q4_K_M` through llama.cpp:

- correct tool call from an Egyptian Arabic question, answer 18450 EGP, verifier passed
- when the branch was omitted the model invented `branchId`, and the platform turned that into a
  clarifying question instead of querying the ERP

Open issue found by that run: the composer streams token by token, so a number can be split across
chunks. Sentence-level TTS needs a buffer that releases only at a number boundary.

## Built as a port, not yet a real adapter

| Port | Shipped adapter | Next adapter |
|---|---|---|
| `ILlmClient` | `DeterministicLlmClient` (offline) and `LlamaServerClient` (llama.cpp, verified) | a larger model on GPU for the pilot |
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
