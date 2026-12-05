# Roadmap: Billing reconciliation on the catalogue

Future epic: extend retained BillDrift behaviour so billing checks use CatalogCore authoritative records. **Not** part of CatalogCore v1.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C4**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Compare billing inputs with the catalogue | Match supplier billing and subscription data to authoritative catalogue records | In: comparison and linkage. Deferred: corrective actions, external writes | C1 | planned | - |
| R2 | Explain discrepancies | Surface pricing, quantity, and billing differences with explainable proposals | In: discrepancy presentation. Deferred: applying corrections | R1 | planned | - |
| R3 | Controlled corrective updates | Reuse retained approval and changeset patterns where they still fit; external writes only under an ADR that allows them | In: export or approved write paths per ADR. Deferred: unattended changes | R2 | planned | - |