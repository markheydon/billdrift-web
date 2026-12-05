# Catalogue Reconciliation Fixtures

JSON scenario descriptors for `CatalogueReconciliationEngineTests` per [ADR-0007](../../../adr/adr-0007-catalogue-reconciliation-price-replacement.md).

Each `catalogue-*.json` file names a scenario resolved by `CatalogueInputsFixtureLoader` in `tests/CatalogCore.Application.Tests/CatalogueReconciliation/`. Input data is built programmatically via `CatalogueReconciliationTestDataBuilder` (same pattern as reconciliation engine fixtures).

Product mappings reference `tests/fixtures/product-mappings/sample-mappings.json`.
