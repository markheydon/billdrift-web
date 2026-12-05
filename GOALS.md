# Goals

**Project:** CatalogCore
**Owner:** Mark Heydon
**Last updated:** 5 December 2026

---

## Why This Exists

Small businesses often maintain product and service information
across multiple disconnected systems, including supplier portals,
spreadsheets, CRM platforms, accounting software and billing systems.

This creates duplication, inconsistent pricing, conflicting product
information and uncertainty about which system represents the
business's official product catalogue.

Existing business applications frequently provide their own product
catalogue functionality, but these can be unnecessarily complex,
restrictive or tightly coupled to their respective platforms.

CatalogCore addresses this by providing a centralised, independent
product and service catalogue that acts as the business's
authoritative source of truth.

Businesses manage their official product information in CatalogCore,
import information from external sources and synchronise approved
catalogue data with connected business applications.

The business owns its catalogue. Connected systems consume it.

---

## Product Vision

Provide small businesses with a straightforward, platform-independent
way to manage their products, services and pricing in one place,
while keeping relevant business applications synchronised.

CatalogCore should simplify product catalogue management rather than
replicate the complexity of enterprise ERP or CRM platforms.

It should support businesses with relatively simple requirements
while allowing more sophisticated catalogue and integration
capabilities to develop over time.

---

## Core Principles

- **Single source of truth:** CatalogCore maintains the business's
  authoritative product and service information.

- **Business ownership:** Imported supplier information and external
  system data must not automatically override approved business
  catalogue information.

- **Platform independence:** The core catalogue must not depend on
  the data structures or capabilities of any particular integration.

- **Controlled synchronisation:** Changes to connected systems
  should be predictable, explainable and appropriately approved.

- **Simplicity first:** Common catalogue management tasks should
  not require specialist knowledge of CRM, ERP or billing systems.

- **Extensibility:** New data sources and destination systems should
  be supported without fundamentally changing the core catalogue.

- **Pragmatic development:** Existing BillDrift functionality should
  be assessed and reused wherever it supports the revised vision.

---

## Goals for v1.0

### Catalogue Management

- **G1:** Provide a centralised catalogue for products and services,
  including essential information such as identifiers, names,
  descriptions, categories, pricing and lifecycle status.

- **G2:** Support manual creation, editing and management of
  catalogue entries independently of external systems.

- **G3:** Distinguish supplier-provided information, internal costs
  and the business's approved selling prices.

- **G4:** Support the relationships and identifiers needed to map
  catalogue entries to corresponding records in external systems.

### Data Import

- **G5:** Import product and pricing information from external
  sources, initially using common file formats such as CSV.

- **G6:** Normalise imported information into a consistent model
  without requiring supplier-specific structures in the core
  catalogue.

- **G7:** Identify new, changed and potentially conflicting
  information during imports, allowing operators to review
  changes before applying them to the authoritative catalogue.

### Integration and Synchronisation

- **G8:** Establish a reusable integration architecture that
  separates the core catalogue from system-specific adapters.

- **G9:** Support controlled synchronisation of approved catalogue
  information to at least one external business application.

- **G10:** Detect and clearly report synchronisation differences,
  failures and conflicts without silently overwriting authoritative
  catalogue information.

- **G11:** Provide appropriate safeguards, including previews,
  validation and operator approval for potentially destructive
  or significant external changes.

### Quality and Maintainability

- **G12:** Keep catalogue, import, mapping and synchronisation
  logic deterministic and independently testable.

- **G13:** Maintain clear documentation, automated tests and
  appropriate security practices, including never committing
  secrets or customer credentials.

- **G14:** Present CatalogCore as an independent product without
  implying official affiliation with supported suppliers or
  integration platforms.

---

## Future Direction

The following capabilities are potential future developments,
not commitments for v1.0.

### Additional Integrations

- Dynamics 365 Sales product catalogue integration.
- Stripe product and pricing synchronisation.
- FreeAgent and other accounting platforms.
- E-commerce platforms and additional CRM systems.
- Supplier APIs and automated catalogue feeds.

### Advanced Catalogue Management

- Multiple price lists and pricing strategies.
- Multiple currencies, currency conversion, and scheduled pricing workflows. C1 may still store currency, unit of measure, billing frequency, commitment term, and an effective interval on a price; see [ROADMAP.md](ROADMAP.md).
- Product variants, bundles and related products.
- Catalogue change history and audit trails.
- More sophisticated approval workflows.

### Reconciliation and Validation

Extend the original BillDrift functionality to support:

- Supplier billing and subscription reconciliation.
- Detection of pricing, quantity and billing discrepancies.
- Comparison of external catalogue information against
  CatalogCore's authoritative records.
- Explainable corrective actions.
- Controlled updates to supported external systems.

Existing Giacom and Stripe reconciliation functionality should
be retained where practical and adapted to the revised
architecture when appropriate.

---

## Success Looks Like

- A business can maintain its official product and service
  catalogue without relying on a CRM, accounting or billing
  platform as the master record.

- Products and services can be created manually or imported
  from external sources without compromising catalogue integrity.

- Operators can understand where product information originated,
  what changed and which information is authoritative.

- Approved catalogue information can be synchronised reliably
  with connected applications.

- Integration-specific complexity remains outside the core
  catalogue management experience.

- Adding another integration does not require redesigning
  the core catalogue.

- Existing BillDrift development provides a useful foundation
  rather than being unnecessarily discarded.

- The repository remains approachable for contributors and
  AI coding agents through clear goals, tests and documentation.

---

## Kill Criteria

- If the core catalogue becomes dependent on a particular
  external platform's data model, pause development and
  reconsider the architecture.

- If imported information can overwrite authoritative catalogue
  data without appropriate validation or safeguards, do not
  ship the affected functionality.

- If synchronisation cannot reliably identify corresponding
  records and report conflicts, do not enable automated writes
  for that integration.

- If integration complexity begins dominating the core
  catalogue experience, reconsider the separation of
  responsibilities.

- If adapting existing BillDrift functionality introduces
  unnecessary architectural complexity, favour selective
  reuse over preserving unsuitable implementations.

---

## What This Is NOT For

(See also: [SCOPE.md](SCOPE.md))

- Replacing complete CRM, ERP, accounting or billing platforms.
- Providing a full professional services automation (PSA) system.
- Managing customer subscriptions or invoices as primary
  catalogue responsibilities.
- Replicating every advanced product management feature
  available in enterprise business applications.
- Automatically accepting supplier pricing changes as the
  business's approved selling prices.
- Uncontrolled bidirectional synchronisation between systems.
- Unattended destructive changes without appropriate safeguards.
- Implying official partnerships with supported platforms
  or suppliers.

---

## Documentation audience

Published guides under [`docs/`](docs/README.md) serve:

- **Contributors** - local build, test, Aspire run, and navigation of `src/`, `tests/`, and `adr/`.
- **Operators** (pre-release) - how to run the UI; retained Giacom and Stripe reconciliation workflows; see [docs/how-to/run-the-application.md](docs/how-to/run-the-application.md) and [ADR-0005](adr/adr-0005-approval-exports-changesets-only.md) for the export-only approval boundary.

Product governance stays in this file, [SCOPE.md](SCOPE.md), [ROADMAP.md](ROADMAP.md), and [CONVENTIONS.md](CONVENTIONS.md). Planned Spec Kit slices live under `specs/**/roadmap.md` until a constitution and feature specs are initialised.

---

## Revision History

| Date | Change | Reason |
|---|---|---|
| 5 December 2026 | Initial BillDrift product goals | Align repository with OSS template governance |
| 5 December 2026 | Documentation audience | First `docs/` tree and README alignment |
| 5 December 2026 | G4 and kill criteria | Align with export-only approval boundary (ADR-0005) for retained BillDrift workflows |
| 5 December 2026 | Product direction (interim) | Spec Kit unlinked; ADRs as architecture index |
| 5 December 2026 | Repositioned as CatalogCore | Establish centralised product catalogue management as the primary purpose, with integrations and reconciliation as supporting capabilities |
| 5 December 2026 | Pricing future list | Supplier-specific mappings are v1 (G4). Multiple currencies and scheduled pricing workflows stay future; C1 may still store currency, unit, term, and an effective interval |