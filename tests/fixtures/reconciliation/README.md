# Reconciliation Test Fixtures

Sanitized test data for the billing reconciliation engine ([ADR-0003](../../../adr/adr-0003-reconciliation-engine-pipeline.md)).

## Policy

- All customer IDs, Stripe IDs, and product names are synthetic  -  no production data.
- Fixtures back engine and determinism tests; behaviour is defined in [ADR-0003](../../../adr/adr-0003-reconciliation-engine-pipeline.md).

## Fixture Files

| File | Scenario name | Validates |
|------|---------------|-----------|
| `clean-match-all-domains.json` | `clean-match-all-domains` | All domains aligned, zero mismatches |
| `missing-in-stripe.json` | `missing-in-stripe` | MissingInStripe + CreateMissingItem |
| `quantity-mismatch.json` | `quantity-mismatch` | QuantityMismatch + UpdateQuantity |
| `billing-frequency-mismatch.json` | `billing-frequency-mismatch` | BillingFrequencyMismatch + SwitchPrice |
| `price-mismatch.json` | `price-mismatch` | PriceMismatch |
| `catalogue-missing.json` | `catalogue-missing` | CatalogueMissing + CreateOrUpdateCatalogueEntry |
| `mapping-missing.json` | `mapping-missing` | MappingMissing, no bill-impacting actions |
| `mapping-ambiguous.json` | `mapping-ambiguous` | MappingAmbiguous |
| `non-csp-supplier-line.json` | `non-csp-supplier-line` | Non-CSP MappingMissing warning |
| `duplicate-stripe-items.json` | `duplicate-stripe-items` | Duplicate Stripe → MappingAmbiguous |
| `supplier-orphan-line.json` | `supplier-orphan-line` | Orphan supplier line |
| `expected/quantity-mismatch-run.json` | Golden run | Deterministic mismatch output |

## Loading Fixtures

Use `ReconciliationInputsFixtureLoader.Load(scenarioName)` in tests, or `ReconciliationTestDataBuilder` for programmatic construction.

## Deferred Scenarios

Full JSON deserialization of all domain value objects is deferred; fixtures use scenario name indirection to `ReconciliationTestDataBuilder` methods until normalizers ship.
