# Roadmap: Authoritative catalogue

Operators can maintain the business catalogue without a CRM, ledger, or billing platform as the master record. Identity, manual management, pricing shape, lifecycle, and external mappings are separately testable. They are all part of C1.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C1**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Catalogue identity | Give each product a stable internal identity, distinct from every supplier and destination identifier | In: one internal identity per product. One product may map to several external records. Deferred: the mapping store itself (R5), import, sync | - | planned | - |
| R2 | Manual product management | Create, edit, and list products and services without an external system as master | In: name, description, and category on manual entries. Deferred: import, sync | R1 | planned | - |
| R3 | Pricing and cost concepts | Keep purchase or supplier cost distinct from the approved selling price, on a shape later pricing work can use | In: cost versus selling price. A price can hold billing frequency, commitment term, unit of measure, a supplier-specific amount, currency, and an effective interval. Deferred: multiple price lists, customer-specific prices, pricing engines, currency conversion, scheduled price-change workflows, import apply | R1 | planned | - |
| R4 | Product lifecycle | Record lifecycle as an explicit business decision, including products that are no longer sold but may still have customer subscriptions | In: statuses such as active, discontinued, and no longer sold. Deferred: inferring lifecycle from a supplier file. Absence from an import is not a transition; C2 enforces that rule | R1 | planned | - |
| R5 | External identifier mappings | Store the identifiers needed to match one catalogue product to records in other systems | In: zero or more mappings per product, including Giacom, Microsoft, Stripe, Dynamics 365, and a supplier match key when the source has no native identifier. The rule that computes that key is specified under reviewed import. Deferred: performing sync or conflict repair | R1 | planned | - |
