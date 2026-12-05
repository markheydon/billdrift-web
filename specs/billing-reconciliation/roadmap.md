# Roadmap: Billing reconciliation on the catalogue

Future epic: extend retained BillDrift behaviour so billing checks use CatalogCore authoritative records. **Not** part of CatalogCore v1.

Matching uses C1 catalogue identity and external identifier mappings. Corrective action stays export-only under [ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md) until a separate Accepted ADR authorises writes. A C3 destination-write ADR does not cover billing corrections.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C4**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Compare billing inputs with the catalogue | Match supplier billing and subscription data to authoritative catalogue records | In: comparison and linkage through C1 identity and external mappings. Deferred: corrective actions, external writes | C1 | planned | - |
| R2 | Explain discrepancies | Surface pricing, quantity, and billing differences with explainable proposals | In: discrepancy presentation. Deferred: applying corrections | R1 | planned | - |
| R3 | Controlled corrective updates | Reuse retained approval and changeset patterns where they still fit; external writes only under an ADR that allows them | In: export of approved changesets under ADR-0005 until a separate Accepted ADR authorises writes. Deferred: unattended changes. A C3 write ADR does not authorise this path | R2 | planned | - |
