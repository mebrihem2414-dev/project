# 12 — DevOps & Deployment

## Environments
dev (Aspire) → CI ephemeral → staging (prod-like, synthetic data) → production (per topology).

## Containers
- `api`, `workers`, `web` (multi-stage, distroless/chiseled .NET images, non-root, read-only FS).
- Sidecars: `llm` (llama.cpp, CPU or CUDA image), `stt`, `tts`; models mounted from a volume with checksum verification; **Model Manager** CLI/page to download/upgrade/rollback models.
- `postgres` (pgvector), `redis`, `otel-collector`, `grafana/loki/tempo/prometheus` (or Seq).

## Reference hardware profiles (confirm in Phase 0)
| Profile | Spec (starting hypothesis) | Capability |
|---|---|---|
| Lite | 8 vCPU, 16 GB RAM, no GPU | 3B LLM Q4, STT small, text + slow voice |
| Standard | 8–16 cores, 32 GB, 1× 12–16 GB GPU | 7–8B LLM Q4/Q5, STT medium/turbo, fluid voice |
| Pro | 24+ GB GPU | larger model, multiple concurrent voice sessions |

## Delivery
GitHub Actions: build → test → evals-smoke → scan → image push → deploy (Helm/Compose). Semantic versioning, changelog, DB migrations as separate step with backup + rollback plan, blue/green for SaaS.

## Operations
SLOs (availability, latency, answer-correctness), alerts (burn-rate), dashboards (stage latency, tokens/s, GPU, queue depth, denial rate), backups (PITR for Postgres), runbooks in `/docs/runbooks`, license/tenant provisioning scripts, support bundle export (scrubbed).
