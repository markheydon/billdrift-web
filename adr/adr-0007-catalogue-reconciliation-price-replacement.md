---
title: "ADR-0007: Standalone catalogue reconciliation and price replacement fixes"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "catalogue", "stripe"]
supersedes: ""
superseded_by: ""
---

# ADR-0007: Standalone catalogue reconciliation and price replacement fixes

**Status:** Accepted

## Context

Stripe product and price catalogues can drift from intended retail or supplier pricing independently of a single subscription reconciliation run. Stripe price amounts are **immutable** once created; correcting an incorrect unit amount requires creating a new price, not editing the existing one in place. Catalogue checks should not be forced through the subscription reconciliation engine stages.

## Decision

**Catalogue reconciliation** is a **separate pipeline** in `BillDrift.Application/CatalogueReconciliation` with its own run identity, storage (`catalogue-reconciliation-runs`, `cataloguereconciliationruns`), and API surface. It is not a stage inside the subscription `ReconciliationEngine`.

When an incorrect Stripe price is detected, proposed fixes use **create replacement price** semantics (see `CatalogueProposedFixFactory`), documented in code because provider prices cannot be mutated in place.

Findings flow into the **same human approval and JSON export gate** as subscription reconciliation ([ADR-0005](./adr-0005-approval-exports-changesets-only.md)); there is no separate unattended apply path.

## Consequences

### Positive

- **POS-001**: Catalogue runs can execute without a full subscription reconciliation snapshot.
- **POS-002**: Fix proposals respect Stripe immutability rules.
- **POS-003**: Operators see one approval pattern for bill-impacting proposals.

### Negative

- **NEG-001**: Two reconciliation modes increase conceptual surface for contributors.
- **NEG-002**: Replacement prices may accumulate in Stripe unless external cleanup processes exist.

## Alternatives Considered

### Catalogue checks only inside subscription engine

- **ALT-001**: **Description**: Add catalogue mismatch stages to the main reconciliation pipeline only.
- **ALT-002**: **Rejection Reason**: Couples unrelated inputs and blocks catalogue-only operator workflows.

### In-place price edit proposals

- **ALT-003**: **Description**: Propose updating the existing Stripe price amount.
- **ALT-004**: **Rejection Reason**: Incompatible with Stripe price immutability; would fail or mislead operators.

## Implementation Notes

- **IMP-001**: Fixtures under `tests/fixtures/catalogue-reconciliation/` via `CatalogueInputsFixtureLoader`.
- **IMP-002**: `CatalogueReconciliationService` and stores under `BillDrift.Infrastructure/CatalogueReconciliation/`.
- **IMP-003**: Product mappings may reference `tests/fixtures/product-mappings/sample-mappings.json` in tests.

## References

- **REF-001**: [ADR-0005](./adr-0005-approval-exports-changesets-only.md)
- **REF-002**: [ADR-0002](./adr-0002-azure-blob-and-table-persistence.md)
- **REF-003**: `src/BillDrift.Application/CatalogueReconciliation/Detection/CatalogueProposedFixFactory.cs`