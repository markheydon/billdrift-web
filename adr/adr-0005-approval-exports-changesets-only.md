---
title: "ADR-0005: Human approval exports changesets only"
status: "Accepted"
date: "2026-12-05"
authors: "Project maintainers"
tags: ["architecture", "approval", "security"]
supersedes: ""
superseded_by: ""
---

# ADR-0005: Human approval exports changesets only

**Status:** Accepted

## Context

Corrective billing actions affect customer subscriptions and revenue. The product must not apply payment-provider mutations without explicit human review. A Stripe (or other provider) write API is not part of the current shipped behaviour; operators still need a durable, reviewable output after approval.

## Decision

The **approval workflow** records proposals and decisions, then **exports approved changesets** as JSON to blob storage (`approved-changesets`). Application code does **not** invoke a payment-provider write API. Export-only corrective action is the v1 safety boundary.

**Operator identity** is resolved server-side in `OperatorContextResolver`:

- When the request user is authenticated, claims (`NameIdentifier`, `sub`, or name) identify the operator; write access requires the `ApprovalOperator` role.
- In **Development** only, `X-Operator-Id` and `X-Operator-ReadOnly` headers provide a local convenience; they are **ignored** outside Development.
- Without authentication outside Development, the context is read-only and cannot approve.

Dry-run or live provider writes are **not** implemented; future work requires a separate ADR and safeguards.

## Consequences

### Positive

- **POS-001**: Eliminates unattended subscription changes from this codebase path.
- **POS-002**: Operators can audit exports before any external apply tooling runs.
- **POS-003**: Development headers cannot spoof identity in deployed environments.

### Negative

- **NEG-001**: Applying fixes still requires a manual or separate tool step after export.
- **NEG-002**: Production deployments need real authentication wired to replace dev headers.

## Alternatives Considered

### Direct Stripe API apply after approval

- **ALT-001**: **Description**: Call Stripe mutation APIs from the API project when a proposal is approved.
- **ALT-002**: **Rejection Reason**: Out of scope for current implementation; increases credential and audit risk without dry-run guarantees in code.

### Trust client-supplied operator headers in all environments

- **ALT-003**: **Description**: Accept `X-Operator-Id` in staging and production.
- **ALT-004**: **Rejection Reason**: Allows callers to forge approval identity; rejected for security.

## Implementation Notes

- **IMP-001**: Approval storage options in `ApprovalStorageOptions` (table `reconciliationapprovals`, container `approved-changesets`).
- **IMP-002**: See `BillDrift.Application/Approval/` and `BillDrift.Infrastructure/Approval/`.
- **IMP-003**: Catalogue reconciliation findings use the same approval and export gate as subscription reconciliation (see ADR-0007).

## References

- **REF-001**: [ADR-0002](./adr-0002-azure-blob-and-table-persistence.md)
- **REF-002**: [ADR-0007](./adr-0007-catalogue-reconciliation-price-replacement.md)
- **REF-003**: `src/BillDrift.Api/Approval/OperatorContextResolver.cs`
- **REF-004**: [GOALS.md](../GOALS.md)