# 01 — PRD & SRS

## 1. Users & roles
| Role | Scope | Typical questions |
|---|---|---|
| Owner / CEO | whole tenant, all branches | cross-branch comparison, profit, cash |
| Branch Manager | assigned branches | today's sales, low stock, staff performance |
| Finance Manager | financial data, all/assigned branches | overdue invoices, expenses, receivables |
| Employee | own-role data only | own tasks/targets |
| Tenant Admin | config, users, connectors | manage users, tools enabled |
| Platform Admin (vendor) | no tenant data access | onboarding, health |

## 2. Functional requirements (FR)
**FR-1 Conversation**: text + voice, Arabic (Egyptian/MSA) + English, multi-turn context, follow-ups ("وفرع بورسعيد؟").
**FR-2 Intent→Tool**: map utterance to one or more catalog tools with validated arguments; ask clarifying question when args missing/ambiguous (branch, date range).
**FR-3 Data answers**: sales, inventory, invoices (overdue/paid), expenses, profit, employees performance, branch comparison, customers/suppliers balances (catalog grows by phase).
**FR-4 Voice**: VAD, streaming STT, streaming TTS, barge-in (interrupt), wake word (client-side, optional), push-to-talk fallback.
**FR-5 Streaming**: partial transcript, tool progress, token stream, audio chunks.
**FR-6 Reports**: on-demand and scheduled (daily/weekly), export PDF/Excel, deliver by email/in-app.
**FR-7 Analytics**: KPIs, period-over-period deltas, anomaly notes ("المبيعات أقل 18% من متوسط الأسبوع").
**FR-8 Memory**: conversation memory; user preferences; org knowledge (PDF/DOCX/TXT/XLSX) via RAG with per-tenant/per-role ACL; edit/delete.
**FR-9 Actions (Phase 6)**: propose → explicit voice/click confirmation → execute via ERP API → audit.
**FR-10 Admin console**: tenants, users, roles, branch mapping, tool enable/disable, connector config, audit viewer, eval dashboard.
**FR-11 Data connectors**: v1 = the owner's ERP DB (PostgreSQL or SQL Server — see open questions). Later adapters via `IErpDataSource` + schema discovery (Phase 7).
**FR-12 Explainability**: user can ask "منين جبت الرقم ده؟" → shows tool, filters, time range, source.

## 3. Non-functional requirements (NFR)
| ID | Requirement | Target (verify by test) |
|---|---|---|
| NFR-1 | Tool-backed answer, text first token | p95 < 1.2 s (tool query < 300 ms) |
| NFR-2 | Voice: end-of-speech → first audio | p95 < 2.0 s on reference HW |
| NFR-3 | Tool-selection accuracy (Egyptian eval set) | ≥ 95% top-1, ≥ 99% when clarifying counts |
| NFR-4 | Numeric faithfulness | 100% of numbers traceable to tool output |
| NFR-5 | Availability (SaaS) | 99.5% ; on-prem: graceful degradation to text/no-LLM menu |
| NFR-6 | Tenant isolation | 0 cross-tenant leaks in test + pen test |
| NFR-7 | Security | OWASP ASVS L2 |
| NFR-8 | Scalability | 200 concurrent sessions/node (text), 40 voice |
| NFR-9 | Observability | traces, metrics, structured logs, audit |
| NFR-10 | i18n | RTL, Arabic digits in/out, dialect handling |
| NFR-11 | Privacy | no PII in logs; retention policies; export/delete per tenant |
| NFR-12 | Offline AI | works with no internet after install (on-prem mode) |

## 4. Out of scope (v1)
Free-form SQL for end-users, direct DB writes, training foundation models, phone-call (telephony) channel, mobile native apps (PWA acceptable).

## 5. Acceptance (MVP = end of Phase 3)
Manager asks 30 scripted questions by voice in Egyptian Arabic; ≥ 28 correct tool+args; all numbers match the ERP report; unauthorized branch request denied and audited; p95 latency targets met on reference HW.
