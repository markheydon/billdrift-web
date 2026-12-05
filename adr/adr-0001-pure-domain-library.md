---
title: "ADR-0001: Pure domain library without external dependencies"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "domain"]
supersedes: ""
superseded_by: ""
---

# ADR-0001: Pure domain library without external dependencies

**Status:** Accepted

## Context

The billing and reconciliation model must remain inspectable and free of infrastructure coupling. Parsers, cloud SDKs, and orchestration naturally pull in large dependency graphs. If those packages live in the same assembly as core business types, the domain becomes harder to reason about and to test in isolation.

## Decision

`BillDrift.Domain` is a class library that references only the .NET base class libraries. It has no NuGet package references. Ingestion parsers, Azure persistence, HTTP boundaries, and application services live in `BillDrift.Infrastructure`, `BillDrift.Application`, `BillDrift.Api`, and `BillDrift.Web` respectively. Domain types express billing concepts, reconciliation results, and invariants only.

## Consequences

### Positive

- **POS-001**: Domain logic can be unit-tested without storage or parser assemblies.
- **POS-002**: Dependency direction stays inward toward the domain.
- **POS-003**: Future refactors (including product renaming) can preserve the domain boundary.

### Negative

- **NEG-001**: Some DTO-like shapes must be duplicated or mapped at infrastructure edges when external formats differ from domain types.
- **NEG-002**: New cross-cutting concerns cannot be modelled as domain NuGet dependencies without amending this decision.

## Alternatives Considered

### Shared kernel package with EF Core or Azure types

- **ALT-001**: **Description**: Model persistence entities inside the domain using ORM or table SDK types.
- **ALT-002**: **Rejection Reason**: Couples billing rules to storage technology and complicates deterministic unit tests.

### Single monolithic project

- **ALT-003**: **Description**: Combine domain and infrastructure in one assembly.
- **ALT-004**: **Rejection Reason**: Obscures boundaries and encourages accidental imports from SDKs into business rules.

## Implementation Notes

- **IMP-001**: Keep `BillDrift.Domain.csproj` free of `PackageReference` entries.
- **IMP-002**: Add new domain concepts as records or immutable types in `BillDrift.Domain` before wiring stores or APIs.
- **IMP-003**: Treat any proposal to add packages to the domain project as requiring a new ADR.

## References

- **REF-001**: [solution architecture](../docs/explanation/solution-architecture.md)
- **REF-002**: `src/BillDrift.Domain/BillDrift.Domain.csproj`