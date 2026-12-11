# 10 — Roadmap (agent works on ONE phase at a time; tick boxes as done)

Each phase ends with a **gate**: green CI, demo script, docs/ADRs updated, human sign-off.

## Phase 0 — Foundations & Bake-offs
- [ ] Solution skeleton (Clean Arch projects, Directory.Build.props, editorconfig, analyzers, central package mgmt)
- [ ] Aspire AppHost + docker compose (Postgres+pgvector, Redis, llama-server, whisper, tts)
- [ ] CI pipeline with all gates stubs
- [ ] Observability baseline (OTel, Serilog, health checks)
- [ ] Benchmark harness: LLM tool-selection, STT WER, TTS latency; record results + ADRs
- [ ] **Gate**: model/STT/TTS chosen by data; reference hardware spec defined
Acceptance: `docker compose up` / Aspire run gives healthy stack in one command.

## Phase 1 — Platform Core
- [ ] Tenancy (context, EF filters, RLS) + architecture tests
- [ ] Identity/OIDC, RBAC+ABAC, MFA for admins
- [ ] Audit log (hash-chained) + viewer API
- [ ] Config/secrets/feature flags
- [ ] Admin console skeleton (Blazor, RTL)
- [ ] `IErpDataSource` + `FakeErp` + seeded dataset (+ real ERP adapter if schema supplied)
- [ ] Tool framework: contract, catalog, ScopeInjector, PolicyGate, ToolExecutor, EntityResolver, PeriodResolver
- [ ] **Gate**: authz matrix tests green; zero cross-tenant leaks

## Phase 2 — Text Assistant (brain)
- [ ] `ILlmClient` (llama-server), JSON-schema constrained tool calling, prompts under `/prompts` (versioned)
- [ ] Orchestrator: planning, clarification, multi-tool, conversation memory
- [ ] Composer + ResponseVerifier + provenance/explain
- [ ] 8 MVP tools with golden tests + eval set (≥ 300 utterances)
- [ ] Streaming over SignalR/SSE; chat UI
- [ ] **Gate**: tool selection ≥ 95%, faithfulness 100%, p95 text latency met

## Phase 3 — Voice
- [ ] STT/TTS clients, streaming, VAD, endpointing, normalizer (numbers→Arabic words), sentence streaming
- [ ] Barge-in, filler acks, push-to-talk, PWA audio worklet
- [ ] Wake word (client-side) optional
- [ ] Degradation paths
- [ ] **Gate (MVP)**: acceptance test in `01-PRD-SRS.md §5`; latency NFR-2

## Phase 4 — Memory & Knowledge (RAG)
- [ ] Ingestion worker (PDF/DOCX/TXT/XLSX), chunking, embeddings (local multilingual model), pgvector hybrid search with ACL
- [ ] User memory CRUD + privacy controls
- [ ] **Gate**: retrieval eval (recall@5 ≥ 90%), ACL leak tests

## Phase 5 — Analytics & Reports
- [ ] KPI engine, period comparisons, anomaly notes
- [ ] Report templates → PDF (QuestPDF) / XLSX (ClosedXML), scheduler, delivery (email/in-app)
- [ ] Proactive daily briefing ("ملخص الصبح")
- [ ] **Gate**: report numbers reconcile with ERP reports

## Phase 6 — Actions with Confirmation
- [ ] Action framework: propose → confirm (voice phrase + click/PIN) → execute via ERP API → audit; idempotency, expiry, limits, dual approval
- [ ] 3 pilot actions (e.g., create reminder, approve purchase request, send invoice reminder)
- [ ] **Gate**: security review + abuse tests

## Phase 7 — Adapters & Advanced Mode
- [ ] SQL Server/MySQL/Oracle adapters; REST adapter; Excel/CSV adapter
- [ ] Schema discovery + human-reviewed semantic mapping UI
- [ ] Advanced NL→SQL (guarded) with promote-to-tool workflow
- [ ] **Gate**: onboarding a new ERP < 2 days with documented process

## Phase 8 — Production Hardening & Launch
- [ ] Load/perf tuning (LLM batching, caching, connection pools), chaos tests
- [ ] Pen test + fixes, backup/restore drills, DR runbook
- [ ] Installer/Helm charts, update channel, model manager, license/tenant provisioning, billing hooks
- [ ] User docs (AR/EN), admin guide, runbooks, SLOs/alerts
- [ ] Pilot with 2–3 real companies; feedback loop into eval set
- [ ] **Gate**: launch checklist signed
