# 04 — Security & Threat Model

## Trust boundaries
Untrusted: user input, transcripts, **LLM output**, documents ingested, data returned from ERP (may contain injected text), audio.
Trusted: platform code, policy engine, DB constraints.

## Threats → Controls
| Threat | Control |
|---|---|
| Prompt injection (user, docs, DB text fields) | Tools return typed data; free-text fields wrapped as data and never executed as instructions; system prompt has no secrets; tool allow-list per user; output verifier |
| LLM tries unauthorized tool/args | `PolicyGate` re-validates args server-side against `TenantContext`; deny-by-default; audit denials |
| Cross-tenant/branch leakage | Mandatory scoping injected by Tool base class; EF global filters + Postgres RLS; architecture tests; per-tenant connection |
| SQL injection | Parameterized queries only; analyzer bans string-concatenated SQL; Advanced Mode uses parser allow-list |
| Data exfiltration via verbose answers | Row/field caps; sensitive-field masking by role (salary, cost price) |
| Hallucinated numbers | `ResponseVerifier` + provenance on every figure |
| Voice spoofing / replay | Authenticated session, short-lived tokens, optional speaker verification as *non-sole* factor; sensitive actions require click/PIN confirmation |
| Unintended action execution | Phase 6: propose→confirm→execute; idempotency keys; amount thresholds; dual approval option |
| Credential theft | Secrets in vault/env; connection strings envelope-encrypted; rotation; least-privilege DB user |
| DoS / cost abuse | Rate limiting per user/tenant, concurrency limits on LLM/STT, query timeouts, max audio length |
| Log leakage | Scrubbers; no transcript text in logs unless tenant enables with retention |
| Supply chain | Pin versions, Dependabot, SBOM, container scan (Trivy), license check |
| Model/weights tampering | Verify SHA256 of model files at startup |

## Authorization model
RBAC permissions (e.g., `sales.read`, `finance.read`, `hr.salary.read`, `actions.invoice.create`) + ABAC scopes (`branchIds`, `dateLimit`). A Tool declares `RequiredPermissions` and `ScopeKind`. The `PolicyGate` computes allowed scope; Tools receive an already-restricted `ScopedQuery` object, not raw connection access.

## Audit
Append-only table, hash-chained (`prev_hash`), fields: id, ts, tenant, user, session, channel, utterance_hash (+ optional encrypted text), tool, args (redacted), decision, row_count, duration_ms, verifier_result, ip, device. Export to SIEM. Admin viewer. Retention configurable.

## Privacy
Data minimization, per-tenant retention, tenant export/delete job, audio not stored by default (opt-in with retention), GDPR-style subject requests supported; Egyptian PDPL (Law 151/2020) considerations — flag for legal review.

## Security checklist (every PR touching data/AI/auth)
- [ ] Any new query goes through Tool base + scoping? parameterized?
- [ ] New permission added to catalog + seeded + documented?
- [ ] Negative authorization tests added (other tenant, other branch, no permission)?
- [ ] Audit event emitted?
- [ ] No sensitive data in logs/telemetry?
- [ ] Timeouts, cancellation, row caps present?
- [ ] Injection test cases added to eval set?

## Pre-release gates
SAST (CodeQL), dependency + container scan, secret scan, DAST (ZAP) on staging, third-party pen test before first paying customer, threat model review per phase.
