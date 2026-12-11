# 03 — Architecture Decision Records (living; append new ones)

## ADR-001 .NET 10 LTS / ASP.NET Core
Decision: ASP.NET Core on .NET 10 (LTS), C# 14, nullable enabled, warnings as errors. Why: owner's choice, strong perf, mature tooling.

## ADR-002 Modular monolith + sidecars
Decision: single deployable API + workers; AI engines as containerized sidecars over HTTP/gRPC/WebSocket. Why: ML ecosystem is Python/C++; keep .NET for orchestration, security, business logic.

## ADR-003 Tool-calling, not free Text-to-SQL
Decision: LLM selects typed tools. Free SQL only in "Advanced Mode" (Phase 7) behind: SQL parser (allow-list SELECT), table/column allow-list, mandatory tenant predicate injection, EXPLAIN cost cap, row cap, read-only login, admin opt-in. Why: accuracy, security, auditability.

## ADR-004 LLM runtime
Decision: `llama-server` (llama.cpp) serving GGUF Q4_K_M/Q5, OpenAI-compatible API, grammar/JSON-schema constrained output for tool calls. Candidate models benchmarked in Phase 0 (Qwen3/Qwen2.5 3B–8B-instruct class, Gemma, Llama, Jais-family for Arabic). Selection by eval, **and license check for commercial use**. Behind `ILlmClient` so vLLM/Ollama/remote can replace.

## ADR-005 STT
Decision: whisper.cpp server or faster-whisper container; model size chosen by Egyptian-Arabic WER bake-off (tiny is expected to be insufficient; evaluate small/medium/large-v3-turbo + any Arabic fine-tunes). Streaming via chunked decode with VAD endpointing. Domain vocabulary biasing via initial prompt (branch names, product names).

## ADR-006 TTS
Decision: bake-off between Piper (Arabic voice quality must be tested), and alternatives (e.g., open-source multilingual models). Requirement: sentence-level streaming, < 300 ms first chunk. Behind `ITtsClient`.

## ADR-007 Data stack
System DB: PostgreSQL 17 + pgvector. EF Core for system data (migrations). **Dapper** (or raw ADO) for ERP read queries inside Tools (explicit SQL, parameterized). Redis for cache, rate limiting, SignalR backplane.

## ADR-008 Realtime transport
SignalR (WebSockets) with binary audio frames; JSON control events. Fallback SSE for text-only.

## ADR-009 Auth
ASP.NET Core Identity + **OpenIddict** (OIDC) for first-party; support external OIDC (Entra ID/Keycloak) later. Short-lived JWT + refresh rotation. MFA (TOTP) for admin roles. Device-bound voice sessions.

## ADR-010 Multi-tenancy
Shared system DB with `TenantId` on every row + EF global query filters + PostgreSQL Row-Level Security as defense-in-depth. ERP data stays in each customer's own DB (never merged). Per-tenant encryption of secrets (connection strings) using envelope encryption.

## ADR-011 Observability
OpenTelemetry (traces/metrics/logs) → OTLP → Grafana stack or Seq/Jaeger. Serilog structured logs with PII scrubbing. Every LLM/STT/TTS call is a span with latency + token counts.

## ADR-012 Frontend
Blazor Web App (Interactive Server + WASM where useful) with JS interop for AudioWorklet/VAD; RTL-first; PWA installable. MudBlazor or Fluent UI Blazor for components.

## ADR-013 Dev orchestration & CI
.NET Aspire AppHost for local multi-container dev; GitHub Actions (or Azure DevOps) CI; Testcontainers for integration.

## ADR-014 Libraries (initial approved list)
Microsoft.Extensions.AI, EF Core, Npgsql, Dapper, FluentValidation, Polly (resilience), Serilog, OpenTelemetry, Hangfire or Quartz (scheduling), QuestPDF, ClosedXML, Testcontainers, xUnit, FluentAssertions, NetArchTest, Bogus, Playwright, k6, NBomber. Anything else needs a new ADR.
