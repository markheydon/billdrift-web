# Roadmap: Controlled synchronisation

Send approved catalogue data outwards through one adapter, including when the destination already has products. Differences stay visible before anything destructive happens. Reading a connected application is allowed for comparison. Those observations do not automatically change the authoritative catalogue. Full bidirectional synchronisation is out of scope.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C3**. Implement this epic only after C2 has exercised the catalogue model with real Giacom data.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Adapter boundary and existing destination | Keep destination types out of the core catalogue; read one existing destination catalogue and preview outbound changes | In: one adapter seam, read of an already populated destination, and preview. Deferred: writes, a second destination (C5), Dynamics as core schema, full bidirectional sync | C2 | planned | - |
| R2 | Initial reconciliation | Match approved catalogue products to an existing destination without creating duplicates | In: each comparison ends as link, create, update, or a conflict that needs operator intervention. Do not create a destination record when a link is possible. Covers an already populated destination catalogue, such as Dynamics 365 Sales or Stripe. Deferred: auto-repair, unattended writes, extra destinations | R1, C1 R5 | planned | - |
| R3 | Destination is not authoritative | Use destination observations for comparison only | In: differences are evaluated against the approved catalogue and reported. They are not applied back to CatalogCore automatically. Deferred: accepting destination edits as catalogue changes, full bidirectional sync | R1 | planned | - |
| R4 | Approval before significant external changes | Preview, validate, and require operator approval before significant or destructive writes | In: approval gate for writes to the one destination. The destination write path needs its own Accepted ADR ([ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md)); do not extend [ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md). Deferred: unattended writes | R2, R3 | planned | - |
