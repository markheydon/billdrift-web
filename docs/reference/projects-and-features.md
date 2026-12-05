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
| `tests/BillDrift.Infrastructure.Tests/Storage/` | AppHost-backed Azure storage integration harness (`AspireStorageTestHost`, `AzureStorageTestSupport`) |

## Implemented capability map

| Area | Primary locations | ADR |
| --- | --- | --- |
| Domain model | `src/BillDrift.Domain/` | [ADR-0001](../../adr/adr-0001-pure-domain-library.md) |
| Ingestion parsers and archives | `src/BillDrift.Infrastructure/Import/`, `.../Ingestion/` | [ADR-0002](../../adr/adr-0002-azure-blob-and-table-persistence.md) |
| Reconciliation engine | `src/BillDrift.Application/Reconciliation/` | [ADR-0003](../../adr/adr-0003-reconciliation-engine-pipeline.md) |
| Exception surfacing | `src/BillDrift.Application/Reconciliation/ExceptionSurfacing/` | [ADR-0004](../../adr/adr-0004-exception-surfacing-separate-from-mismatches.md) |
| Classification | `src/BillDrift.Application/Classification/` | [ADR-0008](../../adr/adr-0008-reconciliation-item-classification-rules.md) |
| Approval and export | `src/BillDrift.Application/Approval/`, `.../Infrastructure/Approval/` | [ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md) |
| Run history | `src/BillDrift.Application/History/`, `.../Infrastructure/History/` | [ADR-0006](../../adr/adr-0006-immutable-run-archives.md) |
| Catalogue reconciliation | `src/BillDrift.Application/CatalogueReconciliation/` | [ADR-0007](../../adr/adr-0007-catalogue-reconciliation-price-replacement.md) |
| Orchestration | `src/BillDrift.Application/Reconciliation/ReconciliationOrchestrationService.cs` | ADR-0003, ADR-0004 |
| HTTP surface | `src/BillDrift.Api/` | [run the application](../how-to/run-the-application.md) |
| Operator UI | `src/BillDrift.Web/Pages/`, `Services/*ApiClient.cs` | [Fluent UI skill](../../.cursor/skills/fluentui-blazor-usage/) |

Manual validation uses fixtures under `tests/fixtures/` and the steps in [run the application](../how-to/run-the-application.md).

## Planning and process

| Path | Purpose |
| --- | --- |
| `plan/PULL_REQUEST_POLICY.md` | PR requirements |
| `plan/LABEL_STRATEGY.md` | GitHub label conventions |
| `plan/RELEASE.md` | Release mechanics when tagging begins |
| `adr/` | Binding architectural decisions |
| `.github/workflows/ci.yml` | CI build, format, test (Docker for AppHost storage integration tests) |

## Scripts

| Script | Purpose |
| --- | --- |
| `scripts/verify-no-em-dash.sh` | Governance doc punctuation check |
| `scripts/export-dev-cert-for-windows-host.sh` | HTTPS trust for Windows host + Dev Container |