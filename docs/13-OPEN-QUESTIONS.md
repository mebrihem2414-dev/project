# 13 — Open Questions & Assumptions (HUMAN MUST ANSWER; agent must not guess)

| # | Question | Blocks | Default assumption until answered |
|---|---|---|---|
| Q1 | Is the ERP already built? Language, DB engine, version, approx. table count? Schema dump (DDL) available? | Phase 1 real adapter, SQL packs | PostgreSQL ERP, canonical model + FakeErp |
| Q2 | Deployment: on-prem / cloud / hybrid (Topology A/B/C)? | Phase 8, data agent | Build for C boundary, ship A first |
| Q3 | Connection model: per-company own DB (recommended) vs unified DB? | Tenancy of ERP data | Per-company DB via connectors |
| Q4 | Actions: read-only v1, confirmed actions Phase 6? Through ERP API? Which first actions? | Phase 6 | Read-only until Phase 6 |
| Q5 | Target customer hardware / budget for GPU? | Model choice | Standard profile |
| Q6 | Languages/dialects required beyond Egyptian + English? | STT/TTS | AR-EG, MSA, EN |
| Q7 | Auth: existing ERP login to reuse (SSO)? | Phase 1 | Own OIDC, pluggable external |
| Q8 | Licensing/business model (per tenant/seat/license key)? | Phase 8 | License key + tenant flag |
| Q9 | Compliance needs (PDPL, audit retention years)? | Privacy design | 1 year audit retention configurable |
| Q10 | Branding, voice persona/name, wake word phrase? | UX | "Jarvis"-style placeholder `Assistant` |
| Q11 | Real recorded voice samples of managers available for STT eval? | Phase 0 | Team records 200 utterances |
| Q12 | Model license acceptability for commercial redistribution? | ADR-004 | Only permissive/commercially-allowed licenses |
