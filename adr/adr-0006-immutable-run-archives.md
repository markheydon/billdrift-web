---
title: "ADR-0006: Immutable reconciliation run archives"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "history"]
supersedes: ""
superseded_by: ""
---

# ADR-0006: Immutable reconciliation run archives

**Status:** Accepted

## Context

Run history supports audits, retries, and month-over-month comparison. Overwriting an archive for the same run identifier would corrupt traceability and make drift analysis unreliable. Approval decisions evolve separately from the immutable snapshot of what was reconciled.

## Decision

Each persisted reconciliation run archive is **immutable** for its `RunId`. If a record already exists for that id, `RunArchiveService` throws `RunAlreadyArchivedException`; a retry must be a **new** run with a new identifier.

Approval state is **joined on read** when presenting history (via approval store queries), not embedded into the blob snapshot at archive time.

**Cross-run comparison** and drift views use **stable mismatch keys** produced by `StableMismatchKeyFactory` so the same underlying discrepancy lines up across runs when inputs evolve.

Blob archives and table index rows follow [ADR-0002](./adr-0002-azure-blob-and-table-persistence.md).

## Consequences

### Positive

- **POS-001**: Audit trail preserves the exact input/output snapshot per run id.
- **POS-002**: Failed or in-progress archive attempts cannot be silently replaced.
- **POS-003**: Trend views can correlate mismatches across billing periods.

### Negative

- **NEG-001**: Storage grows with every retry unless retention policies prune old runs.
- **NEG-002**: Operators must start a new run rather than "fixing" a archived record in place.

## Alternatives Considered

### Upsert archives by RunId

- **ALT-001**: **Description**: Allow later writes to replace blob content for the same run.
- **ALT-002**: **Rejection Reason**: Breaks audit guarantees and confuses history UI.

### Copy approval decisions into run blobs

- **ALT-003**: **Description**: Denormalise approval outcome into the archive JSON at write time.
- **ALT-004**: **Rejection Reason**: Stale data when decisions change; duplicates source of truth in approval tables.

## Implementation Notes

- **IMP-001**: `RunArchiveService.PersistAsync` enforces immutability before write.
- **IMP-002**: Fixtures under `tests/fixtures/run-history/` support archive and comparison tests.
- **IMP-003**: Default retention 24 months via `RunHistoryStorageOptions`.

## References

- **REF-001**: [ADR-0002](./adr-0002-azure-blob-and-table-persistence.md)
- **REF-002**: `src/BillDrift.Application/History/RunArchiveService.cs`
- **REF-003**: `src/BillDrift.Application/History/StableMismatchKeyFactory.cs`