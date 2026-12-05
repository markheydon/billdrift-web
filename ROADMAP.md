# Roadmap: CatalogCore v1 and beyond

CatalogCore delivers an authoritative business-owned catalogue first, then reviewed import and controlled synchronisation. Retained BillDrift reconciliation is sequenced after the catalogue foundation, not as a v1 prerequisite.

Decomposition follows [Spec Kit "spec of specs"](https://github.github.com/spec-kit/how-to/spec-of-specs.html): each row is one future `/speckit.specify` cycle. Roadmap rows are **planned** until a sub-spec exists.

**Status legend**: planned · in-progress · done

| ID | Epic | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|------|--------|----------------|------------|--------|----------|
| C1 | Authoritative catalogue | Operators maintain the official product and service list in CatalogCore | In: manual catalogue. Deferred: import, sync, billing reconciliation | - | planned | specs/authoritative-catalogue/roadmap.md |
| C2 | Reviewed import | External files become reviewable catalogue input | In: Giacom portal price-list CSV, selection wizard with remembered choices, operator review, then create or update catalogue entries (empty catalogue and existing records). Deferred: other vendor formats, supplier APIs, accepting the supplier price as the approved selling price, and billing reconciliation | C1 | planned | specs/reviewed-import/roadmap.md |
| C3 | Controlled synchronisation | Approved catalogue data reaches one external app through an adapter | In: one destination, preview, conflicts, approval. Deferred: Dynamics-shaped core model, extra destinations | C1 | planned | specs/controlled-sync/roadmap.md |
| C4 | Billing reconciliation on the catalogue | Adapt retained Giacom and Stripe reconciliation to authoritative records | Future epic, not v1. Writes require their own ADR | C1 | planned | specs/billing-reconciliation/roadmap.md |

C2 and C3 can be specified in either order after C1 completes. Quality goals G12 to G14 in [GOALS.md](GOALS.md) apply to every slice.