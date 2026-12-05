# BillDrift documentation

**Audience:** People who run, integrate with, or contribute to BillDrift in this repository. Validation scenarios are exercised through the operator UI (see [run the application](how-to/run-the-application.md)) and tests under `tests/fixtures/`.

**Status:** Pre-release. Behaviour and scope follow [GOALS.md](../GOALS.md) and [SCOPE.md](../SCOPE.md). The product is an independent, unofficial tool and is not affiliated with Giacom or Stripe.

A broader product rename to **CatalogCore** is planned; this tree still documents the BillDrift implementation until that pivot lands ([README.md](../README.md)). Legacy Spec Kit feature folders under `specs/` are not checked in; treat [`adr/`](../adr/README.md) and [projects and features](reference/projects-and-features.md) as the architecture and capability index. Spec Kit may be re-initialised later ([AGENTS.md](../AGENTS.md)).

## Document map (Diátaxis)

| Type | Document | Reader goal |
| --- | --- | --- |
| How-to | [Set up local development](how-to/local-development.md) | Build and test on your machine or in the Dev Container |
| How-to | [Run the application locally](how-to/run-the-application.md) | Start the Aspire app and open the operator UI |
| Explanation | [Reconciliation workflow](explanation/reconciliation-workflow.md) | Understand ingestion, matching, approval, and safety gates |
| Explanation | [Solution architecture](explanation/solution-architecture.md) | See how projects and Azure storage fit together |
| Reference | [Projects and features](reference/projects-and-features.md) | Navigate `src/`, `tests/`, and ADRs |

## Governance and contribution

| Topic | Location |
| --- | --- |
| Product goals and kill criteria | [GOALS.md](../GOALS.md) |
| In-scope and out-of-scope for v1 | [SCOPE.md](../SCOPE.md) |
| Coding, testing, and doc style | [CONVENTIONS.md](../CONVENTIONS.md) |
| Agent and PR workflow | [AGENTS.md](../AGENTS.md), [CONTRIBUTING.md](../CONTRIBUTING.md) |
| Architectural decisions | [adr/README.md](../adr/README.md) |
| Release and versioning | [VERSIONING.md](../VERSIONING.md), [plan/RELEASE.md](../plan/RELEASE.md) |
| Security reporting | [SECURITY.md](../SECURITY.md) |

## External roadmap

Feature ordering and delivery tracking: [BillDrift roadmap](https://github.com/users/markheydon/projects/11/views/1) on GitHub.