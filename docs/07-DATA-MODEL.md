# 07 — System Data Model (PostgreSQL; EF Core migrations)

Every table: `id (uuid v7)`, `tenant_id`, `created_at`, `updated_at`, `row_version`. RLS enabled on `tenant_id`.

| Table | Purpose |
|---|---|
| tenants | company, plan, timezone, locale, fiscal settings, data-residency mode |
| branches | tenant branches + mapping to ERP branch ids/names + aliases (Arabic/English/dialect) |
| users / roles / user_roles / permissions / user_branch_scopes | identity & scopes |
| connectors | ERP connection descriptors (encrypted), type, read-only login, health |
| tool_settings | per-tenant tool enable/disable, limits |
| entity_aliases | product/customer/employee alias → ERP id (learned + admin-edited) |
| conversations / turns | utterance, transcript, tool calls, answer, verifier result, timings |
| memory_items | preferences/facts (editable/deletable by user) |
| knowledge_documents / knowledge_chunks | RAG docs, chunks, `vector(…)`, ACL (roles/branches) |
| reports / report_schedules / report_runs | templates, schedules, outputs |
| pending_actions | Phase 6 proposed actions, state machine, confirmation proof |
| audit_log | append-only, hash-chained |
| eval_runs / eval_results | stored regression results |
| feature_flags | per-tenant flags |

Indexes: (tenant_id, created_at) on logs; HNSW on embeddings; GIN trigram on aliases.
Retention jobs: transcripts, audio, audit (configurable, legal hold support).

## ERP side (customer DB)
Accessed ONLY through `IErpDataSource` + tools. A **canonical model** (Sales, SaleLines, Products, Stock, Invoices, Payments, Expenses, Employees, Branches, Customers, Suppliers) is defined in `Application/Erp/Canonical`; each ERP gets a mapping adapter + SQL pack. **Blocked until ERP schema provided — see `13-OPEN-QUESTIONS.md`.** Meanwhile ship `FakeErp` (seeded realistic Egyptian retail data via Bogus) and a Postgres test schema.
