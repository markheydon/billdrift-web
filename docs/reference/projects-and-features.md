# Projects and features (reference)

## Solution entry points

| Path | Purpose |
| --- | --- |
| `BillDrift.slnx` | Full solution |
| `src/BillDrift.AppHost/` | Aspire host (local run) |
| `src/BillDrift.Api/` | HTTP API |
| `src/BillDrift.Web/` | Blazor operator UI |
| `tests/` | xUnit v3 test projects |
| `tests/fixtures/` | Sample PDFs, CSVs, and JSON for ingestion and reconciliation tests |

## Spec Kit features (numbered)

Each folder under `specs/` holds `spec.md`, `plan.md`, `tasks.md`, and `contracts/` for that capability.

| ID | Folder | Topic |
| --- | --- | --- |
| 001 | `specs/001-billing-domain-model/` | Shared billing domain model |
| 002 | `specs/002-giacom-pdf-ingestion/` | Giacom billing PDF ingestion |
| 003 | `specs/003-stripe-csv-ingestion/` | Stripe subscription CSV ingestion |
| 004 | `specs/004-reconciliation-engine/` | Deterministic reconciliation engine |
| 005 | `specs/005-reconciliation-exceptions/` | Exception surfacing and suppression |
| 006 | `specs/006-reconciliation-classification/` | Item classification pipeline |
| 007 | `specs/007-reconciliation-approval-workflow/` | Human approval and changeset export |
| 008 | `specs/008-reconciliation-run-history/` | Run history and comparison |
| 009 | `specs/009-giacom-subscription-csv/` | Giacom subscription management CSV |
| 010 | `specs/010-retail-pricing-ingestion/` | Retail pricing CSV ingestion |
| 011 | `specs/011-stripe-catalogue-reconciliation/` | Earlier catalogue reconciliation pass (see 012 for authoritative contracts) |
| 012 | `specs/012-stripe-catalogue-reconciliation/` | Stripe catalogue reconciliation (authoritative spec track) |
| 013 | `specs/013-v1-mvp-ui/` | V1 operator UI and API enablement |

Operator UI validation: `specs/013-v1-mvp-ui/quickstart.md`.

## Planning and process

| Path | Purpose |
| --- | --- |
| `plan/PULL_REQUEST_POLICY.md` | PR requirements |
| `plan/LABEL_STRATEGY.md` | GitHub label conventions |
| `plan/RELEASE.md` | Release mechanics when tagging begins |
| `.github/workflows/ci.yml` | CI build, format, test (Azurite for storage tests) |

## Scripts

| Script | Purpose |
| --- | --- |
| `scripts/verify-no-em-dash.sh` | Governance doc punctuation check |
| `scripts/export-dev-cert-for-windows-host.sh` | HTTPS trust for Windows host + Dev Container |