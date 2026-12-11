# 05 — Tool Catalog & Semantic Layer

## Concept
The **Semantic Layer** maps business concepts (sales, stock, overdue invoice, profit) to vetted queries. Tools are the only interface the LLM has to data.

## Tool contract (C#)
```csharp
public interface IAssistantTool<TArgs, TResult>
{
    string Name { get; }                       // snake_case, stable
    string DescriptionAr { get; }              // used in prompt (Arabic + English synonyms)
    string[] Permissions { get; }
    ScopeKind Scope { get; }                   // Tenant | Branch | Self
    ToolArgsSchema Schema { get; }             // JSON schema generated from TArgs + validation
    Task<ToolResult<TResult>> ExecuteAsync(TArgs args, ScopedContext ctx, CancellationToken ct);
}
```
`ToolResult` = `{ data, columns, units, currency, period, asOf, source, rowCount, truncated }` (provenance for the verifier + "منين جبت الرقم").

## Argument conventions
- Dates: model outputs **semantic period tokens** (`today`, `yesterday`, `this_week`, `this_month`, `last_month`, `custom{from,to}`); the **server** resolves them using tenant timezone (Africa/Cairo), week start Saturday configurable, fiscal calendar.
- Branch: model outputs name text; `EntityResolver` fuzzy-matches (Arabic normalization: ا/أ/إ، ة/ه، ى/ي، diacritics) against allowed branches; ambiguity → clarification.
- Products/customers: resolver with trigram/phonetic search, confidence threshold.
- Numbers: Western digits internally; output localized.

## v1 catalog (MVP)
| Tool | Args | Permission |
|---|---|---|
| `sales_summary` | period, branch?, group_by? | sales.read |
| `sales_by_branch` | period | sales.read |
| `top_products` | period, branch?, metric(qty/revenue), limit | sales.read |
| `top_employees_sales` | period, branch?, limit | sales.read |
| `inventory_low_stock` | branch?, threshold? | inventory.read |
| `inventory_item_status` | product, branch? | inventory.read |
| `invoices_overdue` | branch?, min_days? | finance.read |
| `receivables_summary` | branch? | finance.read |
| `expenses_summary` | period, category?, branch? | finance.read |
| `profit_summary` | period, branch? | finance.read |
| `compare_periods` | metric, period_a, period_b, branch? | per metric |
| `compare_branches` | metric, period | per metric |
| `generate_report` | template, period, branch?, format | reports.generate |
| `explain_last_answer` | — | none |
| `search_knowledge` | query | knowledge.read |
| `calculator` | expression | none (safe evaluator) |
Later: HR (attendance, payroll — sensitive), purchasing, customers/suppliers statements, cash flow, forecasting.

## Adding a tool (agent checklist)
1. Define args record + FluentValidation + JSON schema.
2. Write SQL in a `.sql` embedded resource, parameterized, with `{{scope}}` placeholders compiled by `ScopeInjector` (tenant/branch predicates) — reviewed by a human.
3. Unit test SQL against a seeded Testcontainers ERP schema (golden results).
4. Add 15+ Egyptian-Arabic utterances (+ English, + noisy/STT-error variants) to `eval-data/tools/<tool>.jsonl`.
5. Add negative authz tests.
6. Register in catalog with permission + docs + sample voice reply template.

## Reply style guide (Composer prompt input)
Short, spoken-friendly, Egyptian Arabic, numbers rounded sensibly with units (ألف/مليون جنيه), state period and scope, mention comparison if available, offer one follow-up. Never speculate beyond tool data. If truncated/partial, say so.

## Advanced mode (Phase 7, opt-in)
Schema Discovery → `SchemaMap` (tables, columns, FKs, semantic annotations by human review) → NL→SQL with sqlglot-like parsing (or Microsoft.SqlServer.TransactSql.ScriptDom / pgsql parser), allow-list, tenant predicate injection, EXPLAIN cost cap, result row cap, human-approved "promote to tool" workflow.
