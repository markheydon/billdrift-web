# BillDrift

> Stripe subscriptions drift. Supplier billing changes. BillDrift keeps them in sync.

BillDrift is an open-source tool that detects and resolves billing drift between supplier billing data (starting with Giacom PDFs) and Stripe subscriptions.

Microsoft 365 resellers and MSPs who bill via Stripe can ingest both sides, reconcile them deterministically, review discrepancies, and approve corrective actions before any Stripe write.

**Disclaimer:** BillDrift is an independent, unofficial tool. It is not affiliated with, endorsed by, or sponsored by Giacom or Stripe.

## Who this is for

- Microsoft 365 resellers using Giacom
- MSPs billing subscriptions via Stripe
- Contributors improving reconciliation, ingestion, and operator workflows

## Who this is not for (v1)

- Full PSA or billing automation platforms
- Unattended pipelines that apply Stripe changes without human review
- Non-subscription billing systems

Scope detail: [SCOPE.md](SCOPE.md). Product goals: [GOALS.md](GOALS.md).

A broader product direction change and rename to **CatalogCore** are planned; this repository still reflects the BillDrift implementation until that work lands.

## Documentation

| Reader | Start here |
| --- | --- |
| Run or explore the app | [docs/how-to/run-the-application.md](docs/how-to/run-the-application.md) |
| Contribute code | [docs/how-to/local-development.md](docs/how-to/local-development.md), [CONTRIBUTING.md](CONTRIBUTING.md) |
| Understand the workflow | [docs/explanation/reconciliation-workflow.md](docs/explanation/reconciliation-workflow.md) |
| Full index | [docs/README.md](docs/README.md) |

## Quick start (contributors)

Requires [.NET 10](global.json). Prefer the [Dev Container](.devcontainer/devcontainer.json) for Aspire, Azure tooling, and the Specify CLI (Spec Kit assets are re-init pending; see [AGENTS.md](AGENTS.md)).

```bash
dotnet restore BillDrift.slnx
dotnet build BillDrift.slnx
dotnet test BillDrift.slnx --no-build
```

Storage integration tests need Docker; without it they skip locally but must pass in CI (see [local development](docs/how-to/local-development.md)).

Run the distributed app:

```bash
dotnet run --project src/BillDrift.AppHost
```

Agents and maintainers: [AGENTS.md](AGENTS.md), [CONVENTIONS.md](CONVENTIONS.md).

## Status and roadmap

BillDrift is **pre-release** (see [VERSIONING.md](VERSIONING.md)). Architectural decisions are in [`adr/`](adr/README.md). Delivery tracking: [GitHub roadmap](https://github.com/users/markheydon/projects/11/views/1).