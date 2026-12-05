# Roadmap: Authoritative catalogue

Operators can maintain the business catalogue without a CRM, ledger, or billing platform as the master record.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C1**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Manual catalogue entries | Create, edit, and list products and services with identifiers, names, descriptions, categories, and lifecycle status | In: manual CRUD and list. Deferred: cost vs selling price, supplier data, external ids, import, sync | - | planned | - |
| R2 | Commercial ownership | Keep supplier information, internal cost, and approved selling price distinct under business control | In: three-way price/supplier separation on entries. Deferred: price lists, currencies, effective dates, import apply | R1 | planned | - |
| R3 | External identifiers | Record identifiers needed to match a catalogue entry in another system | In: mapping metadata on entries, including a supplier match key when the source has no native identifier. The rule that computes that key is specified under reviewed import. Deferred: performing sync or conflict repair | R1 | planned | - |