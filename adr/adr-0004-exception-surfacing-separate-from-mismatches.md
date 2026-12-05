---
title: "ADR-0004: Exception surfacing separate from engine mismatches"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "reconciliation", "exceptions"]
supersedes: ""
superseded_by: ""
---

# ADR-0004: Exception surfacing separate from engine mismatches

**Status:** Accepted

## Context

The reconciliation engine emits structural **mismatches** between normalised sources. Operator queues, approval eligibility, and the UI need a richer **exception** model: suppressed duplicates, consolidated evidence, orphan Stripe items, mapping gaps, and ordering rules that are not identical to raw engine output. Folding those concerns into the engine would blur determinism boundaries and duplicate approval logic.

## Decision

A dedicated **exception surfacing** layer in `BillDrift.Application/Reconciliation/ExceptionSurfacing` transforms engine and context inputs into operator-facing exceptions. It runs **after** the engine in orchestration (`ReconciliationOrchestrationService` with `ExceptionSurfacingService`).

Surfacing includes phased processing (collect, suppress, consolidate, finalise) and additional **detection** beyond core mismatches. Approval and classification consume **surfaced** exceptions, not raw engine mismatches alone.

The engine must not implement suppression rules, orphan detection, or queue ordering intended for humans; those remain in surfacing.

## Consequences

### Positive

- **POS-001**: Engine tests stay focused on matching and mismatch detection.
- **POS-002**: Surfacing rules can evolve without reworking every engine stage.
- **POS-003**: Approval eligibility can align with a single surfaced queue (see ADR-0005).

### Negative

- **NEG-001**: Two layers must stay in sync when new mismatch types are introduced.
- **NEG-002**: Contributors must know which behaviours belong in engine vs surfacing.

## Alternatives Considered

### Single pipeline inside the engine

- **ALT-001**: **Description**: Merge suppression, orphans, and ordering into `ReconciliationPipeline` stages.
- **ALT-002**: **Rejection Reason**: Complicates golden engine tests and couples human workflow rules to core comparison logic.

### UI-only filtering

- **ALT-003**: **Description**: Expose all engine mismatches and filter in Blazor pages.
- **ALT-004**: **Rejection Reason**: Duplicates rules across API consumers and breaks approval parity.

## Implementation Notes

- **IMP-001**: Fixtures under `tests/fixtures/exception-surfacing/` use `ExceptionSurfacingFixtureLoader`.
- **IMP-002**: Phases live under `ExceptionSurfacing/Phases/`; detectors under `ExceptionSurfacing/Detection/`.
- **IMP-003**: New operator-visible exception types should be added through surfacing with corresponding tests.

## References

- **REF-001**: [ADR-0003](./adr-0003-reconciliation-engine-pipeline.md)
- **REF-002**: [ADR-0005](./adr-0005-approval-exports-changesets-only.md)
- **REF-003**: `src/BillDrift.Application/Reconciliation/ReconciliationOrchestrationService.cs`