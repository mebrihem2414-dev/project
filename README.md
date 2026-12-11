# VoiceERP Assistant

Talk to your ERP. Egyptian Arabic or English in, a spoken answer backed by a vetted tool call out.

> Status: **walking skeleton, build green, tests green.** The vertical slice works end to end with a
> fake ERP and an offline planner. The local LLM, STT and TTS sidecars are wired as ports with
> stub adapters, and the real ERP adapter is blocked on the customer schema (see `docs/13-OPEN-QUESTIONS.md`).

## What works today

- `POST /api/v1/conversations` then `POST /api/v1/conversations/{id}/messages` streams SSE events:
  `TranscriptFinal` → `ToolStarted` → `ToolFinished` → `TextDelta` → `AnswerCompleted`.
- Two tools in the semantic layer: `get_branch_sales`, `get_low_stock`.
- Policy gate: deny by default, per-tool permission plus branch scope.
- Response verifier: every number spoken must exist in the tool result.
- Hash-chained audit log, tamper evident.
- 9 tests, including the orchestrator end to end against the seeded fake ERP.

## Local model, actually running

`scripts/fetch-model.sh` pulls **Qwen2.5-1.5B-Instruct Q4_K_M** (~1.1 GB, runs on CPU).
`scripts/run-llm.sh` starts llama.cpp's OpenAI-compatible server. Set `Llm__Mode=LlamaServer`
and the API uses it instead of the offline stub.

Verified end to end against the real model on CPU:

```
> مبيعات فرع العريش النهاردة كام؟
  planner -> {"tool":"get_branch_sales","arguments":{"branchId":"arish","period":"day"}}
  answer  -> 18450 EGP   (response verifier: verified)

> المبيعات كام النهاردة؟
  planner -> invented a branch id
  platform -> ClarifyingQuestion, the invented branch never reached the ERP
```

That second case is the whole design in one line: the model is untrusted, the platform enforces.

## Speed

`Llm__Mode=Hybrid` puts a deterministic router in front of the model. Measured on this CPU box:

| Path | Sales question | Stock question |
|---|---|---|
| Model only (1.5B Q4) | 15.9 s | 13.1 s |
| Hybrid | 0.40 s | 0.02 s |

Known shapes never touch the model; the tail still does. A 0.5B model was tried and rejected, it was
faster but got the branch wrong.

## What is deliberately not here yet

| Missing | Why |
|---|---|
| Real LLM planning | done, `LlamaServerClient` verified against Qwen2.5-1.5B on CPU |
| STT / TTS | ports exist, sidecar containers are placeholders |
| Real ERP adapter | needs the customer schema; `FakeErpDataSource` ships instead |
| Voice transport | the orchestrator already emits the event stream SignalR will carry |
| Auth | development header identity only, OIDC is the production path |

## Run it

```bash
dotnet build
dotnet test
cd src/VoiceErp.Api && dotnet run
```

Then:

```bash
CONV=$(curl -s -X POST localhost:5000/api/v1/conversations \
  -H 'X-Tenant-Id: 11111111-1111-1111-1111-111111111111' \
  -H 'X-User-Id: 22222222-2222-2222-2222-222222222222' \
  -H 'X-Permissions: sales.read,stock.read,branch:ARISH' | jq -r .id)

curl -N -X POST localhost:5000/api/v1/conversations/$CONV/messages \
  -H 'X-Tenant-Id: 11111111-1111-1111-1111-111111111111' \
  -H 'X-User-Id: 22222222-2222-2222-2222-222222222222' \
  -H 'X-Permissions: sales.read,stock.read,branch:ARISH' \
  -H 'Content-Type: application/json' \
  -d '{"text":"مبيعات فرع العريش النهاردة كام؟"}'
```

## Layout

Clean architecture, modular monolith. `Domain` has no dependencies; `Application` holds ports and
the orchestrator; `Infrastructure` holds adapters; `Tools` is the semantic layer; `Api` is the host.

## Docs

The specification pack is in `docs/`, starting at `docs/00-START-HERE.md`.
