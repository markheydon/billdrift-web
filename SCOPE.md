# Scope

**Project:** BillDrift
**Last updated:** 5 December 2026

---

## In Scope - v1.0

- Giacom billing PDF ingestion (pre/post billing reports supported in product direction).
- Stripe subscription ingestion (CSV; API read and approved writes with dry-run).
- Reconciliation and mismatch detection across supplier and Stripe views.
- Operator approval workflow before corrective actions.
- Open-source delivery: tests, fixtures, and contributor-facing docs.

---

## Out of Scope

Do not implement without an explicit scope change.

- Full PSA or non-subscription billing platforms.
- Fully automated Stripe updates without human approval.
- Official integration partnerships or implied endorsement by Giacom or Stripe.
- Playwright or browser E2E test suites (use unit and fixture integration tests).

---

## Revision History

| Date | Change | Reason |
|---|---|---|
| 5 December 2026 | Initial scope from README | Template alignment |