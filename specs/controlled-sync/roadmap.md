# Roadmap: Controlled synchronisation

Send approved catalogue data outwards through adapters, with differences visible before anything destructive happens.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C3**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Adapter boundary and preview | Keep destination types out of the core catalogue; preview outbound changes for one external application | In: adapter seam and read/preview. Deferred: writes, second destination, Dynamics as core schema | C1 | planned | - |
| R2 | Conflicts stay visible | Report differences, failures, and conflicts; do not silently overwrite authoritative catalogue data | In: reporting and non-destructive failure modes. Deferred: auto-repair, unattended writes | R1 | planned | - |
| R3 | Approval before significant external changes | Preview, validate, and require operator approval before significant or destructive writes | In: approval gate for writes. Destination write path needs its own ADR ([ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md)); do not assume ADR-0005 | R1, R2 | planned | - |