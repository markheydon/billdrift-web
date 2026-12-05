# Roadmap: Additional integrations

Future epic: add further destinations after C3 has proved the adapter shape. **Not** part of CatalogCore v1. Each destination is its own specify cycle.

CatalogCore remains the authoritative catalogue. It does not become a CRM, accounting, or billing application. Supplier APIs and bidirectional authority stay out of this epic.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C5**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Dynamics 365 Sales product sync | Synchronise approved products to Dynamics 365 Sales using the C3 adapter shape | In: product sync only. Customer, opportunity, and sales-process data are outside this integration. Dynamics 365 Sales must not shape the core catalogue model. Deferred: a second destination in the same slice, bidirectional authority, supplier APIs | C3 | planned | - |
| R2 | Further destinations | Add later destinations one specify cycle at a time | In: FreeAgent, and Stripe product and price sync, each specified separately when chosen. Stripe product sync is not the retained billing reconciliation path (C4). Deferred: CRM, accounting, or billing behaviour inside CatalogCore; supplier APIs; bidirectional authority | R1 | planned | - |
