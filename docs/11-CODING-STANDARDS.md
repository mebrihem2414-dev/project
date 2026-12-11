# 11 — Coding Standards

- C# 14, nullable enabled, `TreatWarningsAsErrors`, `.editorconfig` enforced, `Roslynator`+`SonarAnalyzer` analyzers.
- Async all the way, `CancellationToken` on every I/O method, no `.Result/.Wait()`.
- Immutable records for DTOs/commands; no business logic in controllers/hubs (thin endpoints → application handlers).
- Result types for expected failures (`ErrorOr`-style); exceptions only for unexpected.
- Dependency injection only; no static state; `TimeProvider` for time; no `DateTime.Now`.
- Options pattern + validation on startup (`ValidateOnStart`).
- Logging: message templates, no string interpolation, no PII; log levels documented.
- SQL: embedded `.sql` files, parameterized, reviewed; naming snake_case; never concatenate input.
- Resilience: Polly v8 pipelines (timeout, retry w/ jitter, circuit breaker, bulkhead) on every outbound call.
- Public API & tools documented with XML docs; Arabic strings in `.resx` (no hardcoded UI text); prompts in versioned files.
- Git: trunk-based, short branches, Conventional Commits, PR template with security checklist, required reviews, signed commits.
- Folder-by-feature inside Application (`Conversations/`, `Tools/`, `Memory/`, `Reports/`).
- Performance: avoid allocations in audio hot path (`Span<T>`, `ArrayPool`, `System.IO.Pipelines`), channels for backpressure (`System.Threading.Channels`).
