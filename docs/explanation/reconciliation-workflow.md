# Reconciliation workflow

## Audience

Operators and contributors who need to understand what BillDrift does before diving into Spec Kit contracts or source code.

## Problem

Microsoft 365 resellers using Giacom often receive supplier billing that does not match Stripe subscription quantities, products, or prices. Manual spreadsheet reconciliation is slow and error-prone.

BillDrift ingests both sides into a shared billing model, runs **deterministic** reconciliation (same inputs produce the same discrepancy set), surfaces mismatches with explainable proposed changes, and applies **no** corrective Stripe writes until a human approves (with optional dry-run on write paths when implemented).

## End-to-end flow

```mermaid
flowchart LR
  subgraph ingest [Ingestion]
    PDF[Giacom PDF]
    Stripe[Stripe CSV]
    Sub[Subscription CSV]
    Price[Retail pricing CSV]
  end
  subgraph core [Reconciliation]
    Norm[Normalise to domain model]
    Engine[Reconciliation engine]
    Exc[Exceptions and classification]
  end
  subgraph human [Human control]
    Prop[Proposals]
    Approve[Approval]
    Export[Changeset export]
  end
  PDF --> Norm
  Stripe --> Norm
  Sub --> Norm
  Price --> Norm
  Norm --> Engine
  Engine --> Exc
  Exc --> Prop
  Prop --> Approve
  Approve --> Export
```

Artefacts from runs (ingestion archives, run history, approval state) persist to **Azure Blob and Table** storage via Aspire-injected clients, not ad hoc connection strings.

## Safety properties (v1)

Aligned with [GOALS.md](../../GOALS.md):

- **Determinism:** Reconciliation rules are unit-tested with fixtures; non-deterministic behaviour is a stop-work issue.
- **Traceability:** Proposed changes should map to rules and field-level diffs.
- **Human gate:** Approval is required before Stripe write paths; export-only corrective actions are acceptable where API writes are not yet enabled.
- **No implied partnership:** Documentation and UI must not suggest official Giacom or Stripe endorsement.

## Where behaviour is specified

Feature behaviour is captured in Spec Kit folders under `specs/` (numbered features). Implementation spans:

- **Domain and rules:** `BillDrift.Domain`, `BillDrift.Application`
- **Persistence and parsers:** `BillDrift.Infrastructure`
- **HTTP API:** `BillDrift.Api`
- **Operator UI:** `BillDrift.Web` (Fluent UI Blazor)

See [projects and features](../reference/projects-and-features.md) for a folder index.

## Out of scope (unless scope changes)

Full PSA platforms, unattended auto-apply to Stripe, Playwright E2E suites, and implied vendor partnerships remain out of scope per [SCOPE.md](../../SCOPE.md).