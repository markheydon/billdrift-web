# Goals

**Project:** BillDrift
**Owner:** Mark Heydon
**Last updated:** 5 December 2026

---

## Why This Exists

Stripe subscriptions drift from supplier billing. Microsoft 365 resellers using Giacom often reconcile Giacom PDFs against Stripe by hand. BillDrift ingests both sides, finds discrepancies, and produces **approved changeset exports** for corrective subscription work only after explicit operator approval ([ADR-0005](adr/adr-0005-approval-exports-changesets-only.md)); applying changes to Stripe remains outside this codebase until a future scope change and ADR.

---

## Goals for v1.0

- **G1:** Ingest Giacom billing PDFs and Stripe subscription data (CSV first, API later) into a consistent billing model.
- **G2:** Run deterministic reconciliation so the same inputs always produce the same discrepancy set.
- **G3:** Surface discrepancies clearly (product, quantity, price, period) and propose explainable corrective actions.
- **G4:** Require human approval before exporting an approved changeset; do not ship payment-provider write APIs in this repository without a new ADR and scope change (future in-app dry-run or live writes are not part of current v1).
- **G5:** Keep billing and reconciliation logic unit-testable with fixtures; never commit secrets or customer credentials.
- **G6:** Present the product as an independent, unofficial tool (not affiliated with Giacom or Stripe).

---

## Success Looks Like

- Operators trust reconciliation outcomes enough to retire manual spreadsheet checks for supported workflows.
- Every proposed Stripe change is traceable to a rule and a field-level diff.
- The repository is approachable for contributors and agents (clear goals, tests, and docs).

---

## Product direction (interim)

A broader rename and pivot toward **CatalogCore** is planned. Until that work lands, goals and code in this repository remain **BillDrift**. Spec Kit feature folders (`specs/`) and constitution assets are not checked in during the pivot; binding product and architecture constraints live in this file, [SCOPE.md](SCOPE.md), and accepted ADRs under [`adr/`](adr/README.md).

## Documentation audience

Published guides under [`docs/`](docs/README.md) serve:

- **Contributors** - local build, test, Aspire run, and navigation of `src/`, `tests/`, and `adr/`.
- **Operators** (pre-release) - how to run the UI and what reconciliation and approval mean; see [docs/how-to/run-the-application.md](docs/how-to/run-the-application.md) and [ADR-0005](adr/adr-0005-approval-exports-changesets-only.md).

Product governance stays in this file, [SCOPE.md](SCOPE.md), and [CONVENTIONS.md](CONVENTIONS.md). GitHub Pages is not configured yet; `docs/` is the canonical doc tree in git.

---

## Kill Criteria

- If reconciliation cannot be made deterministic and testable for supported Giacom and Stripe inputs, pause feature work until rules and fixtures are documented.
- If human approval cannot be enforced before changeset export, do not ship approval workflows that bypass review.
- If in-app payment-provider write paths are added later, do not ship them without dry-run safeguards and a binding ADR; until then, export-only remains the safety boundary.

---

## What This Is NOT For

(See also: [SCOPE.md](SCOPE.md))

- Full PSA or billing automation platforms.
- Unattended "set and forget" pipelines that apply Stripe changes without review.
- Implying official partnership with Giacom or Stripe.

---

## Revision History

| Date | Change | Reason |
|---|---|---|
| 5 December 2026 | Initial product goals | Align repo with OSS template governance |
| 5 December 2026 | Documentation audience | First `docs/` tree and README alignment |
| 5 December 2026 | G4 and kill criteria | Align with export-only approval boundary (ADR-0005) |
| 5 December 2026 | Product direction (interim) | Spec Kit unlinked; ADRs as architecture index |