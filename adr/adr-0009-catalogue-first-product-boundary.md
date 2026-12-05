---
title: "ADR-0009: Catalogue-first product boundary"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "product", "catalogue"]
supersedes: ""
superseded_by: ""
---

# ADR-0009: Catalogue-first product boundary

**Status:** Accepted

## Context

CatalogCore replaces BillDrift as the product identity. The business need is an authoritative, platform-independent product and service catalogue with controlled import and synchronisation. Giacom and Stripe reconciliation, ingestion, and export-only approval remain valuable and compiled in the repository, but they are not the v1 definition of the product.

Accepted ADRs [0002](./adr-0002-azure-blob-and-table-persistence.md) through [0008](./adr-0008-reconciliation-item-classification-rules.md) describe the retained reconciliation subsystem. Without an explicit boundary, agents and contributors could treat those ADRs as mandating Giacom or Stripe shapes for new catalogue work, or could extend [ADR-0005](./adr-0005-approval-exports-changesets-only.md) export-only rules to every future integration without a dedicated decision.

## Decision

1. **Product purpose:** CatalogCore v1 is the business-owned authoritative catalogue, plus import and controlled synchronisation as described in [GOALS.md](../GOALS.md) and [SCOPE.md](../SCOPE.md). Decomposition and ordering for implementation live in [ROADMAP.md](../ROADMAP.md) and `specs/**/roadmap.md`.

2. **Retained reconciliation:** ADR-0002 through ADR-0008 remain **Accepted** and binding for the code paths they describe (ingestion archives, subscription reconciliation engine, exception surfacing, export-only approval for billing corrections, run archives, Stripe catalogue price-reconciliation, classification). They do **not** authorise using Giacom or Stripe as the core catalogue data model.

3. **New catalogue and sync work:** Domain concepts, persistence, APIs, and UI for the authoritative catalogue are specified and implemented under the catalogue roadmaps. Choosing catalogue storage technology, adapter boundaries, or destination write APIs requires new or amended ADRs; do not infer them from reconciliation ADRs alone.

4. **External writes:** ADR-0005 applies to the retained billing correction export path. Controlled writes to a sync destination need a separate **Accepted** ADR; ADR-0005 is not silently extended to all integrations.

5. **Naming:** The solution and assemblies use the CatalogCore prefix. ADR-0001 through ADR-0008 bodies may still reference legacy `BillDrift.*` project paths as historical records; implement against `CatalogCore.*` paths in source.

## Consequences

### Positive

- **POS-001**: Contributors can reuse reconciliation code without letting billing scope dictate catalogue design.
- **POS-002**: Spec Kit slices can cite a single binding product boundary ADR.
- **POS-003**: Future supersession of ADR-0002 or ADR-0005 can be explicit when catalogue persistence or sync writes land.

### Negative

- **NEG-001**: Two "catalogue" concepts coexist until billing reconciliation is rebuilt on authoritative records (business catalogue vs Stripe price-reconciliation in ADR-0007).
- **NEG-002**: Index and roadmaps must be kept aligned when ADRs are superseded.

## Alternatives Considered

### Supersede all reconciliation ADRs immediately

- **ALT-001**: **Description**: Mark ADR-0002 through ADR-0008 superseded on rename.
- **ALT-002**: **Rejection Reason**: No replacement decisions exist yet; retained code still depends on those rules.

### Keep BillDrift as product name with catalogue as a module

- **ALT-003**: **Description**: Document catalogue goals without renaming the solution.
- **ALT-004**: **Rejection Reason**: Misaligns repository identity with stated product direction and operator positioning.

## Implementation Notes

- **IMP-001**: Update [adr/README.md](./README.md) index notes for ADR-0002 through ADR-0008 to reference this ADR where agents need scope context.
- **IMP-002**: Do not implement roadmap rows until Spec Kit specify/plan/tasks exist for that row.

## References

- **REF-001**: [GOALS.md](../GOALS.md), [SCOPE.md](../SCOPE.md), [ROADMAP.md](../ROADMAP.md)
- **REF-002**: [ADR-0001](./adr-0001-pure-domain-library.md) (pure domain boundary still applies to all new catalogue types)
- **REF-003**: [ADR-0005](./adr-0005-approval-exports-changesets-only.md) (retained billing export boundary)