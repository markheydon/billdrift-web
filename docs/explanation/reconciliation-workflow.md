# Reconciliation workflow

## Audience

Operators and contributors who need to understand the **retained** Giacom and Stripe reconciliation capabilities still compiled in this repository.

**Product scope:** Catalogue-first v1 is defined in [GOALS.md](../../GOALS.md), [SCOPE.md](../../SCOPE.md), and [ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md). This document does not describe the authoritative catalogue product; it documents billing reconciliation that remains available for validation and future adaptation ([ROADMAP.md](../../ROADMAP.md) epic C4).

## Problem

Microsoft 365 resellers using Giacom often receive supplier billing that does not match Stripe subscription quantities, products, or prices. Manual spreadsheet reconciliation is slow and error-prone.

The retained stack ingests both sides into a shared billing model, runs **deterministic** reconciliation (same inputs produce the same discrepancy set), surfaces mismatches with explainable proposed changes, and applies **no** payment-provider API writes in this codebase. A human approves proposals and the system exports an approved changeset JSON for external apply.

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

## Safety properties (retained reconciliation)

Aligned with reconciliation goals in [GOALS.md](../../GOALS.md) (see **Reconciliation and Validation**):

- **Determinism:** Reconciliation rules are unit-tested with fixtures; non-deterministic behaviour is a stop-work issue.
- **Traceability:** Proposed changes should map to rules and field-level diffs.
- **Human gate:** Operators must approve proposals before an approved changeset is exported ([ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md)). This repository does not call payment-provider mutation APIs; applying exports to Stripe stays outside the codebase until scope and an ADR say otherwise.
- **No implied partnership:** Documentation and UI must not suggest official Giacom or Stripe endorsement.

## Where behaviour is specified

Architectural rules are in [`adr/`](../../adr/) (see [adr/README.md](../../adr/README.md)). Implementation spans:

- **Domain and rules:** `CatalogCore.Domain`, `CatalogCore.Application`
- **Persistence and parsers:** `CatalogCore.Infrastructure`
- **HTTP API:** `CatalogCore.Api`
- **Operator UI:** `CatalogCore.Web` (Fluent UI Blazor)

Key ADRs: engine determinism and matching ([ADR-0003](../../adr/adr-0003-reconciliation-engine-pipeline.md)), item classification ([ADR-0008](../../adr/adr-0008-reconciliation-item-classification-rules.md)), exception surfacing ([ADR-0004](../../adr/adr-0004-exception-surfacing-separate-from-mismatches.md)), approval export-only ([ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md)), storage layout ([ADR-0002](../../adr/adr-0002-azure-blob-and-table-persistence.md)).

See [projects and features](../reference/projects-and-features.md) for a project map.

## Out of scope (unless scope changes)

Full PSA platforms, unattended auto-apply to Stripe, Playwright E2E suites, and implied vendor partnerships remain out of scope per [SCOPE.md](../../SCOPE.md).