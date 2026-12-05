# Scope

**Project:** CatalogCore
**Last updated:** 5 December 2026

---

## In Scope - v1.0

CatalogCore v1.0 delivers an authoritative business-owned product and service catalogue and the minimum import and synchronisation capabilities needed to prove the model with at least one external application.

- Centralised catalogue for products and services (identifiers, names, descriptions, categories, pricing, lifecycle status).
- Manual creation, editing and management of catalogue entries without an external system as master record.
- Distinct treatment of supplier-provided information, internal cost, and the business's approved selling prices.
- External identifiers and mapping metadata so one catalogue product may correspond to many records in connected systems.
- CSV (or equivalent common file) import with normalisation into a platform-independent catalogue model.
- Operator review of new, changed and conflicting import data before it updates the authoritative catalogue. A row missing from an import does not remove or discontinue an existing catalogue product.
- Integration architecture that keeps the core catalogue separate from system-specific adapters.
- Controlled synchronisation of approved catalogue data to at least one external business application, including reconciliation of an already populated destination, with preview, validation and operator approval for significant or destructive outbound changes. Destination observations are not an automatic source of catalogue changes.
- Clear reporting of synchronisation differences, failures and conflicts without silently overwriting authoritative catalogue data.
- Open-source delivery: deterministic, testable logic; fixtures; contributor and operator documentation; independent product presentation (not implying official supplier or platform affiliation).

---

## Retained in the codebase (not a v1.0 prerequisite)

The following BillDrift-era capabilities remain in the repository, compiled and tested. They support the future **Reconciliation and Validation** direction in [GOALS.md](GOALS.md) and are sequenced after the authoritative catalogue in [ROADMAP.md](ROADMAP.md).

- Giacom billing PDF ingestion.
- Stripe subscription and related CSV ingestion.
- Subscription reconciliation, mismatch detection, and classification.
- Exception surfacing, run history archives, and operator approval with **export of approved changesets** only ([ADR-0005](adr/adr-0005-approval-exports-changesets-only.md)).
- Standalone Stripe catalogue price-reconciliation runs ([ADR-0007](adr/adr-0007-catalogue-reconciliation-price-replacement.md)); this is not the same as the authoritative business catalogue.

---

## Out of Scope

Do not implement without an explicit scope change and, where architecture is affected, a new ADR.

- Full product information management (enterprise PIM) feature sets.
- Complete CRM, ERP, accounting or billing platform replacement.
- Full PSA or non-catalogue billing automation.
- Customer subscriptions or invoices as primary catalogue responsibilities.
- Automatically treating supplier pricing as approved selling prices.
- Uncontrolled bidirectional synchronisation between systems.
- Unattended destructive changes to external systems without safeguards.
- Dynamics 365 (or any specific CRM) as a required v1 integration or as the core catalogue schema.
- In-app payment-provider write APIs for the retained reconciliation path unless scope changes and ADR-0005 is superseded or extended by a new ADR.
- Official integration partnerships or implied endorsement by suppliers or platforms.
- Playwright or browser E2E test suites (use unit and fixture integration tests).

---

## Revision History

| Date | Change | Reason |
|---|---|---|
| 5 December 2026 | Initial scope from README | Template alignment |
| 5 December 2026 | v1 approval boundary | Export-only corrective action per ADR-0005 |
| 5 December 2026 | CatalogCore v1 scope | Catalogue-first product; retained BillDrift reconciliation |
| 5 December 2026 | Import and sync boundaries | One product may have many external identifiers; a missing import row is not a delete; sync reconciles a populated destination without taking authority from it |