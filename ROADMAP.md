# Roadmap: CatalogCore v1 and beyond

CatalogCore delivers an authoritative business-owned catalogue first, then reviewed import, then controlled synchronisation. Retained BillDrift reconciliation is sequenced after the catalogue foundation, not as a v1 prerequisite.

CatalogCore owns products, services, and pricing. It is not a CRM, accounting, or billing application, and it does not take on customers, opportunities, sales process, invoicing, or subscription billing. Optional destinations, including a later Dynamics 365 Sales product sync, must not shape the core catalogue model. Giacom supplies the first reviewed catalogue import. Stripe remains the retained billing-reconciliation source and a possible later product-sync destination.

Decomposition follows [Spec Kit "spec of specs"](https://github.github.com/spec-kit/how-to/spec-of-specs.html): each row is one future `/speckit.specify` cycle. Roadmap rows are **planned** until a sub-spec exists.

**Status legend**: planned · in-progress · done

| ID | Epic | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|------|--------|----------------|------------|--------|----------|
| C1 | Authoritative catalogue | Operators maintain the official product and service list in CatalogCore | In: internal identity, manual management, cost versus selling price with a pricing shape later concepts can use, explicit lifecycle, and many external identifiers per product. Deferred: import, sync, billing reconciliation | - | planned | specs/authoritative-catalogue/roadmap.md |
| C2 | Reviewed import | External files become reviewable catalogue input | In: Giacom portal price-list CSV, selection wizard with remembered choices, operator review, create or update of matched catalogue entries, import provenance, and the rule that a missing supplier row is not a delete or discontinue. Deferred: other vendor formats, supplier APIs, accepting the supplier price as the approved selling price, and billing reconciliation | C1 | planned | specs/reviewed-import/roadmap.md |
| C3 | Controlled synchronisation | Approved catalogue data reaches one external app through an adapter, including an already populated destination | In: one destination; link, create, update, or conflict; destination observations are not automatically authoritative; preview and approval. Deferred: Dynamics-shaped core model, extra destinations, full bidirectional sync | C2 | planned | specs/controlled-sync/roadmap.md |
| C4 | Billing reconciliation on the catalogue | Adapt retained Giacom and Stripe reconciliation to authoritative records | Future epic, not v1. [ADR-0005](adr/adr-0005-approval-exports-changesets-only.md) remains the billing approval boundary until a separate Accepted ADR authorises writes. A C3 destination-write ADR does not cover billing corrections | C1 | planned | specs/billing-reconciliation/roadmap.md |
| C5 | Additional integrations | Further destinations after the adapter shape is proven | Future epic, not v1. In: one specify cycle per destination, starting with Dynamics 365 Sales product sync only. FreeAgent and Stripe product sync are later rows and are distinct from retained billing reconciliation. Deferred: CRM, accounting, or billing behaviour inside CatalogCore | C3 | planned | specs/additional-integrations/roadmap.md |

Specify and implement C1, then C2, then C3. C2 is the first check that the catalogue model survives real Giacom supplier data before any destination adapter is built. C4 stays outside v1. C5 adds further destinations only after C3. Quality goals G12 to G14 in [GOALS.md](GOALS.md) apply to every slice.

## Not in this roadmap

Do not add these until a later roadmap change:

- Product bundles.
- Customer-specific price lists.
- Pricing engines.
- Automated supplier API ingestion.
- Full bidirectional synchronisation.
- Enterprise product hierarchies.
