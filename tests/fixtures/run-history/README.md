# Run History Test Fixtures

Maps fixture files to run history and archive tests per [ADR-0006](../../../adr/adr-0006-immutable-run-archives.md) (`RunArchiveService` tests under `tests/CatalogCore.Application.Tests/History/`).

| Fixture | Scenario |
|---------|----------|
| `jan-2026-run.json` | V1  -  Persist creates immutable run record |
| `feb-2026-run.json` | V4, V6  -  List/filter and month-to-month comparison |
| `recurring-quantity-drift/` | V8  -  Recurring drift trend (3+ occurrences) |
| `pricing-lag-timeline/` | V9  -  Pricing drift timeline with RRP lag |

Fixtures contain serialized `ReconciliationRun` + `RunArchiveContext` pairs for integration tests.
