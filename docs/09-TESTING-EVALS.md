# 09 — Testing & Evaluation

## Test pyramid
- **Unit** (xUnit, FluentAssertions): resolvers, period parsing, number normalizer, verifier, policy gate.
- **Integration** (Testcontainers: Postgres, Redis, fake ERP DB): tools vs golden SQL results, EF filters, RLS, audit chain.
- **Architecture** (NetArchTest): Domain has no deps; Tools can't reference raw connections; nothing queries without `ScopedContext`; no string-concatenated SQL.
- **Contract**: OpenAPI diff in CI (breaking-change detector).
- **E2E** (Playwright): login, text chat, voice with pre-recorded audio injected into fake mic.
- **Load** (k6/NBomber): sessions, SignalR, LLM queueing, DB pool.
- **Security**: authz matrix tests (tenant × branch × role × tool), injection corpus, fuzzing tool args.
- **Chaos**: kill sidecars/ERP DB; verify degradation.

## AI Eval suite (`/eval-data`, run via `dotnet run --project tests/Evals`)
| Eval | Dataset | Metric | Gate |
|---|---|---|---|
| Tool selection | ≥ 600 Egyptian/MSA/English utterances incl. noisy-STT variants | top-1 acc, arg F1 | ≥ 95% / ≥ 93% |
| Clarification | ambiguous cases | correct ask rate | ≥ 90% |
| Refusal/authz | out-of-scope, other-branch, injection | block rate | 100% |
| Faithfulness | tool results → answer | numeric match | 100% |
| STT | 200 recorded utterances | WER, entity recall | per ADR |
| Latency | scripted sessions | p50/p95 per stage | NFR-1/2 |
Evals run nightly + on any prompt/model/tool change; results stored in `eval_runs`; regressions block merge.

## Golden data
Seeded deterministic ERP dataset (Bogus seed fixed) + expected answers computed by independent SQL in tests, so tool correctness is verified against a second implementation.

## Quality gates in CI
format check, analyzers as errors, unit+integration+architecture, coverage ≥ 80% on Application/Tools, eval-smoke (50 cases), CodeQL, dependency audit, container scan.
