# 00 — Start Here

## Product in one paragraph
VoiceERP Assistant lets a company owner or branch manager talk (Egyptian Arabic or English) to their ERP: "مبيعات فرع العريش النهارده كام؟". The system transcribes speech, understands intent, calls a vetted Tool that queries the company's data under the user's permissions, then answers by voice, streaming.

## Product principles
1. **Correctness over cleverness** — a wrong financial number stated confidently is the worst possible failure.
2. **Speed first** — first audio byte target < 1.5 s for tool-backed answers on target hardware.
3. **Security by construction** — the model is untrusted; the platform enforces everything.
4. **Local-first AI** — inference on customer premises or private server; no customer data to third-party AI APIs by default.
5. **Modular** — swap model/STT/TTS/DB adapters without rewriting the core.

## Repo layout (target)
```
/src
  VoiceErp.Domain            # entities, value objects, no deps
  VoiceErp.Application       # use-cases, interfaces, tool contracts, orchestration
  VoiceErp.Infrastructure    # EF Core, Dapper, Redis, pgvector, ERP adapters, AI clients
  VoiceErp.Tools             # tool catalog implementations (semantic layer)
  VoiceErp.Api               # ASP.NET Core host: REST, SignalR, auth
  VoiceErp.Web               # Blazor Web App (admin console + assistant UI)
  VoiceErp.Workers           # background: ingestion, scheduled reports, audit export
  VoiceErp.AppHost           # .NET Aspire orchestration (dev)
/sidecars
  stt/                       # whisper.cpp server or faster-whisper (container)
  tts/                       # Piper / alt TTS (container)
  llm/                       # llama.cpp llama-server (container)
/tests
  Unit, Integration, Architecture, Evals, Load, E2E
/docs  /prompts  /deploy  /eval-data
```

## How the human works with you
- The human is the product owner. Ask when blocked. Report progress at each phase gate.
- Phase gates require green CI + demo script + updated docs before moving on.
