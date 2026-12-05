# Roadmap: Reviewed import

Bring in external product and pricing files without letting them overwrite the authoritative catalogue automatically.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C2**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Normalised CSV import | Accept a common CSV and map it into the core catalogue shape | In: parse and normalise. Supplier-specific structure stays outside core model. Deferred: review/apply, supplier APIs | C1 | planned | - |
| R2 | Review before apply | Show new, changed, and conflicting import data; apply only after operator acceptance | In: diff and approval gate before catalogue update. Deferred: unattended apply, supplier price as selling price | R1 | planned | - |