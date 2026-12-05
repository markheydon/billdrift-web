---
title: "ADR-0002: Azure Blob and Table persistence layout"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "storage", "azure"]
supersedes: ""
superseded_by: ""
---

# ADR-0002: Azure Blob and Table persistence layout

**Status:** Accepted

## Context

Ingestion archives, reconciliation run history, approval workflow state, and catalogue reconciliation runs must persist across process restarts without introducing a relational database in the current stack. The operator UI must not open storage accounts directly; only the API and application layers write data.

## Decision

Persistence uses **Azure Blob Storage** for large payloads and **Azure Table Storage** for index and workflow rows. There is no SQL database in the current architecture. Clients are registered through .NET Aspire when running under AppHost; callers consume them via dependency injection, not hand-built connection strings.

Default resource names (configurable via options types in Infrastructure):

| Concern | Blob container | Table name |
| --- | --- | --- |
| Ingestion uploads and payloads | `ingestion-uploads` | `ingestionruns` |
| Reconciliation run archives | `reconciliation-runs` | `reconciliationrunhistory` |
| Approval proposals, decisions, export metadata | `approved-changesets` (JSON exports) | `reconciliationapprovals` |
| Catalogue reconciliation runs | `catalogue-reconciliation-runs` | `cataloguereconciliationruns` |
| Item classification rows |  | `itemclassifications` |

Run history defaults to a **24-month** retention period (`RunHistoryStorageOptions.DefaultRetentionMonths`). The blob holds the authoritative archive body; the table row indexes the run for query and audit.

`BillDrift.Web` calls the HTTP API only and does not reference storage SDKs.

## Consequences

### Positive

- **POS-001**: Aligns with Aspire-emulated Azurite for local AppHost runs; storage integration tests use the same model via `Aspire.Hosting.Testing` (Docker required in CI and locally for those tests).
- **POS-002**: Separates bulky JSON from queryable index rows.
- **POS-003**: Keeps secrets and connection resolution in the host, not in the Blazor app.

### Negative

- **NEG-001**: Cross-entity reporting and ad hoc analytics are limited compared to SQL.
- **NEG-002**: Consistency across blob and table writes must be handled in application code (manifest or ordered writes).

## Alternatives Considered

### SQL Server or PostgreSQL

- **ALT-001**: **Description**: Single relational store for all workflow and archive data.
- **ALT-002**: **Rejection Reason**: Out of scope for the current modular monolith and increases operational surface before requirements justify it.

### Blob-only storage

- **ALT-003**: **Description**: Store indices as blobs alongside payloads.
- **ALT-004**: **Rejection Reason**: Degrades list, filter, and approval workflow queries without a separate index.

## Implementation Notes

- **IMP-001**: See `IngestionStorageOptions`, `RunHistoryStorageOptions`, `ApprovalStorageOptions`, and `CatalogueReconciliationStorageOptions` under `BillDrift.Infrastructure`.
- **IMP-002**: Integration tests use in-memory stores, or start the AppHost emulator via `Aspire.Hosting.Testing`, depending on the test project.
- **IMP-003**: Any new persisted artefact type should follow the same blob archive plus table index pattern unless an ADR amends this layout.

## References

- **REF-001**: [ADR-0006](./adr-0006-immutable-run-archives.md)
- **REF-002**: `src/BillDrift.AppHost/AppHost.cs`
- **REF-003**: [AGENTS.md](../AGENTS.md) (Aspire resource consumption)