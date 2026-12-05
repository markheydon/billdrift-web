# Roadmap: Reviewed import

Bring in external product and pricing files without letting them overwrite the authoritative catalogue automatically. The first concrete file is a Giacom portal price-list CSV. The operator uses a wizard to keep only the products the business offers, and can repeat that import with the previous choices restored.

Parent sequence: [ROADMAP.md](../../ROADMAP.md) entry **C2**.

**Status legend**: planned · in-progress · done

| ID | Sub-feature | Intent | Scope boundary | Depends on | Status | Sub-spec |
|----|-------------|--------|----------------|------------|--------|----------|
| R1 | Giacom price-list intake and match key | Read a Giacom portal price-list CSV and compute a stable match key because the file has no unique id | In: Giacom CSV only; deterministic key that inserts on an empty catalogue and matches existing entries later. Supplier-specific columns stay outside the core catalogue model. Exact columns and key inputs are fixed at specify time. Deferred: other vendor files and key rules, supplier APIs | C1 | planned | - |
| R2 | Remembered selection wizard | Narrow the full file to products the business offers, exclude specific rows inside that set, and restore the last choices on the next import | In: wizard filters on category and other file metadata, plus in-filter exclusions. Previous choices are pre-filled so a routine import, for example monthly, can be confirmed with little rework. Rows outside the active high-level filter are not offered for inclusion. Exact filter columns are fixed at specify time. Deferred: multiple named profiles, unattended import | R1 | planned | - |
| R3 | Review and apply | Show what will be created or updated for the selected rows, then apply only after acceptance | In: new, changed, and conflicting rows for the selected set; create entries on an empty catalogue or update matched entries. Updates supplier or cost data. The Giacom price is not written through as the approved selling price. Deferred: unattended apply | R2, C1 R2 | planned | - |