# Scope

**Project:** BillDrift
**Last updated:** 5 December 2026

---

## In Scope - v1.0

- Giacom billing PDF ingestion (pre/post billing reports supported in product direction).
- Stripe subscription ingestion (CSV first; API read is optional future work).
- Reconciliation and mismatch detection across supplier and Stripe views.
- Operator approval workflow and **export of approved changesets** (JSON to blob storage); no payment-provider mutation APIs in this codebase ([ADR-0005](adr/adr-0005-approval-exports-changesets-only.md)).
- Open-source delivery: tests, fixtures, and contributor-facing docs.

---

## Out of Scope

Do not implement without an explicit scope change.

- Full PSA or non-subscription billing platforms.
- Fully automated Stripe updates without human approval.
- In-app Stripe (or other provider) write or dry-run APIs unless scope changes and a new ADR authorises them.
- Official integration partnerships or implied endorsement by Giacom or Stripe.
- Playwright or browser E2E test suites (use unit and fixture integration tests).

---

## Revision History

| Date | Change | Reason |
|---|---|---|
| 5 December 2026 | Initial scope from README | Template alignment |
| 5 December 2026 | v1 approval boundary | Export-only corrective action per ADR-0005 |