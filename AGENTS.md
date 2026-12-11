# AGENTS.md — Master Instructions for the Coding Agent

You are the lead engineer building **VoiceERP Assistant**: a production-grade, Arabic (Egyptian dialect) voice + text AI assistant that sits on top of an ERP for SMEs. Managers ask questions by voice; the system answers with **real, permission-scoped numbers** from the company database.

Read in this order BEFORE writing any code:
1. `docs/00-START-HERE.md`
2. `docs/01-PRD-SRS.md`
3. `docs/02-ARCHITECTURE.md`
4. `docs/03-ADRs.md`
5. `docs/04-SECURITY.md`
6. `docs/10-ROADMAP.md` (find the current phase, work only on it)

## Non-negotiable rules (violating any = task failed)
1. **The LLM never writes free-form SQL in production paths.** It selects a *Tool* from the catalog (`docs/05-TOOLS-SEMANTIC-LAYER.md`) and supplies typed arguments. Tools run vetted, parameterized queries.
2. **All numbers in an answer come from tool results.** The `ResponseVerifier` must reject/regenerate any answer containing a number not present in tool output.
3. **Authorization is enforced in code, never in prompts.** Every query is scoped by `TenantId` + allowed `BranchIds` + role permissions, injected by the platform, not by the model.
4. **Tenant isolation is absolute.** No query path may run without a `TenantContext`. Add architecture tests that fail the build if violated.
5. **Read-only by default.** The assistant's DB login is read-only. Write actions (Phase 6) go through the ERP's API with explicit user confirmation + idempotency key, never direct DB writes.
6. **Everything is audited** (who, what was asked, which tools, which args, row counts, duration, outcome). No raw PII in logs.
7. **Every module is replaceable behind an interface** (LLM, STT, TTS, Vector store, ERP data source).
8. **No secrets in the repo.** Use user-secrets / env vars / Key Vault style provider.
9. **No feature without tests.** See `docs/09-TESTING-EVALS.md`. Build must be green: format, analyzers (warnings as errors), unit, integration, architecture, eval-smoke.
10. **Never invent ERP schema.** If `docs/13-OPEN-QUESTIONS.md` lists something as unresolved, build against the `IErpDataSource` abstraction with a documented fake and ask the human.

## Working protocol
- Work in **small vertical slices**; one PR-sized change at a time, each with tests and docs updates.
- Before each task: restate the goal, list files to touch, list acceptance criteria from the roadmap.
- After each task: run `dotnet build -warnaserror && dotnet test`, update `docs/10-ROADMAP.md` checkboxes and add an ADR in `docs/03-ADRs.md` for any decision that deviates from docs.
- If a requirement is ambiguous or blocked, **stop and ask**; don't guess on security, money, or tenancy.
- Prefer boring, well-supported technology. No new dependency without an ADR entry (name, license, why, alternatives).
- Keep Arabic UX first: RTL, Arabic numerals handling, Egyptian phrasing, currency "جنيه".

## Definition of Done (per task)
Code + tests + docs + telemetry (logs/metrics/traces) + audit hooks + security review checklist (`docs/04-SECURITY.md` §Checklist) + roadmap updated.
