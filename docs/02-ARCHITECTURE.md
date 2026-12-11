# 02 — Architecture

## Style
**Modular monolith** (ASP.NET Core) + **AI sidecars** (STT/TTS/LLM as containers). Clean Architecture / Hexagonal. CQRS-lite with MediatR-free explicit handlers (or Wolverine/Mediator source-gen). No microservices until proven necessary.

## Logical diagram
```
Client (Blazor/PWA: mic, VAD, wake word, audio player)
   │  WebSocket/SignalR (PCM 16k chunks ↔ events/audio)
   ▼
API Gateway layer (ASP.NET Core): AuthN/AuthZ, rate limit, tenancy resolution
   ▼
Conversation Orchestrator (Application)
   ├─ STT Port ──► whisper sidecar
   ├─ Intent/Tool Planner ──► LLM Port ──► llama-server sidecar (OpenAI-compatible)
   ├─ Tool Executor (policy gate → validator → tool → result)
   │        └─ Semantic Layer/Tools ──► IErpDataSource ──► ERP DB (read-only user)
   ├─ Response Composer (LLM) ─► ResponseVerifier (numbers/units/period)
   ├─ Memory (conversation, prefs, RAG via pgvector)
   └─ TTS Port ──► piper/alt sidecar (sentence-level streaming)
Cross-cutting: Audit, Telemetry (OpenTelemetry), Feature flags, Config, Secrets
System DB: PostgreSQL (+pgvector)   Cache/pubsub: Redis   Files: object storage/disk
```

## Request lifecycle (voice)
1. Client VAD detects speech → streams PCM chunks.
2. STT streams partial/final transcript → `TranscriptFinal` event.
3. Orchestrator builds context: user, role, tenant, branches, locale, conversation window, tool catalog **filtered by permissions**.
4. LLM returns tool call(s) JSON (grammar-constrained / JSON-schema). Missing args → clarification turn.
5. `ToolExecutor`: schema-validate args → `PolicyGate` (RBAC/branch/tenant/rate) → run tool (timeout, row cap) → `ToolResult` (data + provenance).
6. Composer LLM receives **only** tool results + style guide; streams text.
7. Sentence splitter → TTS → audio chunks streamed; barge-in cancels pipeline via `CancellationToken`.
8. `ResponseVerifier` runs per sentence buffer before TTS release (numbers, dates, units).
9. Audit record committed; metrics emitted.

## Key components
| Component | Responsibility | Notes |
|---|---|---|
| `TenantContext` | tenant, user, roles, branches, locale | immutable, set at edge, flows via DI scope |
| `ILlmClient` | chat + tool-calling + streaming | Microsoft.Extensions.AI; impls: LlamaServer, Ollama, (optional) remote |
| `ISttClient` / `ITtsClient` | streaming speech | impls per sidecar; fakes for tests |
| `IToolCatalog` | list tools w/ JSON schema, required permissions | per-tenant enable flags |
| `IErpDataSource` | typed query access to ERP | impls: PostgresErp, SqlServerErp, Fake |
| `PolicyGate` | RBAC + ABAC (branch/tenant/time) | deny-by-default |
| `ResponseVerifier` | numeric faithfulness | regex+tokenization on AR/EN digits |
| `ConversationStore` | turns, summaries | PostgreSQL |
| `KnowledgeIndex` | RAG | pgvector, hybrid BM25+vector, ACL filters |
| `ReportEngine` | KPI → PDF/XLSX | QuestPDF, ClosedXML |
| `AuditLog` | append-only | hash-chained records |

## Deployment topologies
- **A. On-prem (default)**: docker compose on a customer server (CPU or GPU). ERP DB local.
- **B. Private cloud SaaS**: K8s, GPU node pool for LLM/STT, per-tenant encryption keys, VPN/agent to reach ERP DB (or ERP exposes read API).
- **C. Hybrid**: UI + orchestration in cloud; **Data Agent** (small .NET worker) on-prem executes tool queries and returns results over outbound-only mTLS tunnel.
Design all code against C's boundary (`IErpDataSource` may be remote) so A and B come free.

## Failure modes & degradation
LLM down → keyword/menu fallback ("اختار: مبيعات / مخزون / فواتير"). STT down → text input. TTS down → text only. ERP DB down → clear message, no cached numbers presented as live (cache shows age).
