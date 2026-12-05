---
title: "ADR-0008: Reconciliation item classification rule precedence"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "classification", "reconciliation"]
supersedes: ""
superseded_by: ""
---

# ADR-0008: Reconciliation item classification rule precedence

**Status:** Accepted

## Context

Reconciliation items (customer, product, and subscription lines) need a consistent **classification** before exception surfacing and approval eligibility can treat Microsoft CSP, internal, custom/service, and non-CSP supplier lines differently. Ad hoc per-page logic would diverge from tests and from approval rules that depend on classification outcomes.

## Decision

Item classification runs in `BillDrift.Application/Classification` via `ClassificationService`, which builds signals per item and evaluates a **fixed-order rule chain** in `ClassificationRuleEngine`:

1. **CR-0** – Active manual override from the classification store short-circuits all automatic rules.
2. **CR-1** – Internal customer when the customer Mex ID is in configured internal IDs.
3. **CR-2** – Custom/service (Stripe-only or category rules per `IsCustomService`).
4. **CR-3** – Non-CSP supplier when supplier cost evidence exists without subscription truth.
5. **CR-4** – Microsoft CSP when offer/SKU is present with subscription truth or intended price list and category is Microsoft 365.
6. **CR-5 / CR-FALLBACK** – Conservative default to `NonCspSupplier` with low confidence when no earlier rule matches.

Configuration and persisted overrides load through `IItemClassificationStore`. Changing rule order, skipping a rule, or altering fallback behaviour is a behavioural change requiring tests and review against this ADR. Exception surfacing and approval consume classification context produced here ([ADR-0004](./adr-0004-exception-surfacing-separate-from-mismatches.md)).

## Consequences

### Positive

- **POS-001**: Rule precedence is documented and mirrored in unit tests under `tests/BillDrift.Application.Tests/Classification/`.
- **POS-002**: Manual overrides remain auditable and take precedence over automation.
- **POS-003**: Conservative fallback avoids false high-confidence CSP matches.

### Negative

- **NEG-001**: New product categories or signal sources require explicit rule additions rather than one-off UI logic.
- **NEG-002**: Classification and surfacing must stay aligned when eligibility rules change.

## Alternatives Considered

### Classify inside the reconciliation engine

- **ALT-001**: **Description**: Emit classification as part of engine stages.
- **ALT-002**: **Rejection Reason**: Mixes matching determinism with operator configuration and manual overrides; duplicates orchestration concerns.

### Per-tenant configurable rule order

- **ALT-003**: **Description**: Load CR-1 through CR-5 order from configuration per deployment.
- **ALT-004**: **Rejection Reason**: Increases variance and complicates fixture regression without a proven requirement.

## Implementation Notes

- **IMP-001**: Fixtures under `tests/fixtures/classification/` map to `ClassificationRuleEngine` scenarios.
- **IMP-002**: `ClassificationEnrichmentStage` attaches classification to reconciliation context where orchestration requires it.
- **IMP-003**: Document new rules in `ClassificationRuleEngine` XML docs and amend this ADR when precedence changes.

## References

- **REF-001**: [ADR-0004](./adr-0004-exception-surfacing-separate-from-mismatches.md)
- **REF-002**: `src/BillDrift.Application/Classification/ClassificationRuleEngine.cs`
- **REF-003**: `src/BillDrift.Application/Classification/ClassificationService.cs`