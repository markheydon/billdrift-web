# Architectural Decision Records

ADRs capture significant design decisions.

**Filename:** `adr-NNNN-[title-slug].md` (four-digit sequence).

**Authoring:** Use the `create-architectural-decision-record` skill in [`.agents/skills/`](../.agents/skills/).

## How agents should use this folder

1. Read this page **first** (status legend and index below).
2. Open a full ADR file only when the index row is **Binding** and the topic matches your task.
3. Do **not** implement guidance from **Historical only** or **Superseded** rows unless the task is explicitly archival or migration.

When you add an ADR or change its status, **update the index table on this page** in the same change.

## Status field

Every ADR must include a line immediately after the title block: `**Status:** <value>`.

Use **only** these values (amendments stay inline, for example `Accepted (amended YYYY-MM-DD: …)`):

| Status | Meaning | Agent note |
| --- | --- | --- |
| **Proposed** | Under review; not binding | Do not implement |
| **Accepted** | Binding decision (architecture, platform, product, process, CI, or feature rules) | Binding |
| **Superseded** | Replaced by a later ADR | See successor ADR only |
| **Withdrawn** | Abandoned before or without full implementation; no successor yet | Historical only - do not implement |
| **Rejected** | Formally considered and not chosen | Historical only - do not implement |
| **Deprecated** | Still visible in old code; must not extend | Do not extend - migrate off |

Approved binding decisions use **Accepted**. Amend with an inline status note (see example above), an addendum section, or **Status history**; do not silently rewrite the decision body.

## Index

| ADR | Title | Status | Agent note |
| --- | --- | --- | --- |
| [0001](./adr-0001-pure-domain-library.md) | Pure domain library without external dependencies | Accepted | Binding |
| [0002](./adr-0002-azure-blob-and-table-persistence.md) | Azure Blob and Table persistence layout | Accepted | Binding for retained features; catalogue persistence needs a new ADR ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0003](./adr-0003-reconciliation-engine-pipeline.md) | Deterministic reconciliation engine and product-matching precedence | Accepted | Retained reconciliation only ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0004](./adr-0004-exception-surfacing-separate-from-mismatches.md) | Exception surfacing separate from engine mismatches | Accepted | Retained reconciliation only ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0005](./adr-0005-approval-exports-changesets-only.md) | Human approval exports changesets only | Accepted | Retained billing export path; "v1" in body means former BillDrift release. Sync destination writes need a new ADR ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0006](./adr-0006-immutable-run-archives.md) | Immutable reconciliation run archives | Accepted | Retained reconciliation only ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0007](./adr-0007-catalogue-reconciliation-price-replacement.md) | Standalone catalogue reconciliation and price replacement fixes | Accepted | Stripe price-reconciliation, not the authoritative business catalogue ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0008](./adr-0008-reconciliation-item-classification-rules.md) | Reconciliation item classification rule precedence | Accepted | Retained reconciliation only ([0009](./adr-0009-catalogue-first-product-boundary.md)) |
| [0009](./adr-0009-catalogue-first-product-boundary.md) | Catalogue-first product boundary | Accepted | Binding for product scope and new catalogue work |