# CatalogCore documentation

**Audience:** People who run, integrate with, or contribute to CatalogCore in this repository.

**Status:** Pre-release. [GOALS.md](../GOALS.md) and [SCOPE.md](../SCOPE.md) define the catalogue-first v1 direction. The operator UI and fixtures today mainly exercise **retained** Giacom and Stripe reconciliation (see [reconciliation workflow](explanation/reconciliation-workflow.md)); that is not the v1 product boundary ([ADR-0009](../adr/adr-0009-catalogue-first-product-boundary.md)). CatalogCore is independent and unofficial; it is not affiliated with Giacom, Stripe, or other platforms.

Planned catalogue v1 work is decomposed in [ROADMAP.md](../ROADMAP.md) and `specs/**/roadmap.md` for Spec Kit. Binding architecture for shipped code is in [`adr/`](../adr/README.md) and [projects and features](reference/projects-and-features.md). A Spec Kit constitution is not checked in yet; see [AGENTS.md](../AGENTS.md).

## Document map (Diátaxis)

| Type | Document | Reader goal |
| --- | --- | --- |
| How-to | [Set up local development](how-to/local-development.md) | Build and test on your machine or in the Dev Container |
| How-to | [Run the application locally](how-to/run-the-application.md) | Start the Aspire app and open the operator UI |
| Explanation | [Solution architecture](explanation/solution-architecture.md) | See how projects and Azure storage fit together |
| Explanation | [Reconciliation workflow](explanation/reconciliation-workflow.md) | Understand **retained** ingestion, matching, approval, and safety gates (not CatalogCore v1 scope) |
| Reference | [Projects and features](reference/projects-and-features.md) | Navigate `src/`, `tests/`, and ADRs |

## Governance and contribution

| Topic | Location |
| --- | --- |
| Product goals and kill criteria | [GOALS.md](../GOALS.md) |
| In-scope and out-of-scope for v1 | [SCOPE.md](../SCOPE.md) |
| Spec Kit roadmap (planned slices) | [ROADMAP.md](../ROADMAP.md), `specs/**/roadmap.md` |
| Coding, testing, and doc style | [CONVENTIONS.md](../CONVENTIONS.md) |
| Agent and PR workflow | [AGENTS.md](../AGENTS.md), [CONTRIBUTING.md](../CONTRIBUTING.md) |
| Architectural decisions | [adr/README.md](../adr/README.md) |
| Release and versioning | [VERSIONING.md](../VERSIONING.md), [plan/RELEASE.md](../plan/RELEASE.md) |
| Security reporting | [SECURITY.md](../SECURITY.md) |

## External roadmap

Delivery tracking on GitHub: [CatalogCore roadmap](https://github.com/users/markheydon/projects/11/views/1). In-repo Spec Kit decomposition is authoritative for slice boundaries until feature specs exist.