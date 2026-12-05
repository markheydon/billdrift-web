---
title: "ADR-0003: Deterministic reconciliation engine and product-matching precedence"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "reconciliation"]
supersedes: ""
superseded_by: ""
---

# ADR-0003: Deterministic reconciliation engine and product-matching precedence

**Status:** Accepted

## Context

Operators depend on the same ingestion snapshot producing the same discrepancy set on every run. The reconciliation engine must therefore be deterministic and avoid side effects (no persistence, approval, or external API calls). Product identity across Microsoft subscription lines and Stripe catalogue data must follow a single, documented precedence so confidence and mapping behaviour stay auditable.

## Decision

The reconciliation **engine** in `BillDrift.Application/Reconciliation` runs as a **side-effect-free** pipeline for a given normalised input snapshot. Orchestration services load inputs, invoke the engine, and hand results to other layers; they do not embed persistence inside engine stages.

**Commercial key / product resolution** uses the fixed priority chain implemented by `CommercialKeyResolver`:

1. ExplicitOfferSku
2. StripeMetadata
3. MappingByRoot
4. NameVariantExact
5. NameFuzzy
6. Unresolved

Matchers and stage implementations live under `Reconciliation/`, `Reconciliation/Matching/`, and `Reconciliation/Stages/`. Changing the order or skipping a step is a behavioural change and requires tests and review against this ADR.

## Consequences

### Positive

- **POS-001**: Golden-run and determinism tests can compare full run outputs (`GoldenRunComparer`).
- **POS-002**: Engine logic remains testable without Azure or HTTP.
- **POS-003**: Operators can trust repeat runs on unchanged inputs.

### Negative

- **NEG-001**: Fuzzy name matching may need tuning as catalogue data grows; precedence changes are high impact.
- **NEG-002**: Engine output alone is not operator-ready until exception surfacing runs (see ADR-0004).

## Alternatives Considered

### Persist inside engine stages

- **ALT-001**: **Description**: Write run history or exceptions during pipeline execution.
- **ALT-002**: **Rejection Reason**: Breaks determinism tests and mixes concerns; archiving belongs in orchestration and history services.

### Configurable matching order per tenant

- **ALT-003**: **Description**: Load precedence from configuration at runtime.
- **ALT-004**: **Rejection Reason**: Increases reconciliation variance and complicates fixture-based regression tests without a proven requirement.

## Implementation Notes

- **IMP-001**: Regression fixtures under `tests/fixtures/reconciliation/` load via `ReconciliationInputsFixtureLoader`.
- **IMP-002**: `ReconciliationOrchestrationService` sequences engine execution with surfacing and optional archiving.
- **IMP-003**: Document any new matching phase in `CommercialKeyResolver` XML docs and this ADR if precedence changes.

## References

- **REF-001**: [ADR-0004](./adr-0004-exception-surfacing-separate-from-mismatches.md)
- **REF-002**: `src/BillDrift.Application/Reconciliation/Matching/CommercialKeyResolver.cs`
- **REF-003**: [reconciliation workflow](../docs/explanation/reconciliation-workflow.md)