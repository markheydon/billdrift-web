# CatalogCore

> One authoritative product catalogue for your business. Import from suppliers. Sync to the apps you use.

CatalogCore is an open-source product and service catalogue for small businesses. It keeps your official product information in one place, separate from CRM, accounting and billing platforms, and supports controlled import and synchronisation when you are ready.

The repository still contains retained **BillDrift** capabilities: Giacom billing PDF and Stripe CSV ingestion, subscription reconciliation, classification, and export-only approved changesets. Those workflows are documented for operators but are not the v1 product goal. See [GOALS.md](GOALS.md), [SCOPE.md](SCOPE.md), and [ROADMAP.md](ROADMAP.md).

**Disclaimer:** CatalogCore is an independent, unofficial product. It is not affiliated with, endorsed by, or sponsored by Giacom, Stripe, Microsoft, or other integrated platforms.

## Who this is for

- Small businesses that need a practical central catalogue without enterprise PIM complexity
- Operators who want a clear source of truth before syncing to business applications
- Contributors building catalogue, import, and integration features (see roadmaps under `specs/`)

## Who this is not for (v1 direction)

- Full CRM, ERP, accounting or billing platform replacement
- Enterprise product information management (PIM) at every feature depth
- Uncontrolled bidirectional sync or unattended destructive changes to external systems

Scope detail: [SCOPE.md](SCOPE.md). Product goals: [GOALS.md](GOALS.md). Planned Spec Kit slices: [ROADMAP.md](ROADMAP.md).

## Documentation

| Reader | Start here |
| --- | --- |
| Run or explore the app | [docs/how-to/run-the-application.md](docs/how-to/run-the-application.md) |
| Contribute code | [docs/how-to/local-development.md](docs/how-to/local-development.md), [CONTRIBUTING.md](CONTRIBUTING.md) |
| Retained reconciliation workflow | [docs/explanation/reconciliation-workflow.md](docs/explanation/reconciliation-workflow.md) |
| Full index | [docs/README.md](docs/README.md) |

## Quick start (contributors)

Requires [.NET 10](global.json). Prefer the [Dev Container](.devcontainer/devcontainer.json) for Aspire, Azure tooling, and the Specify CLI.

```bash
dotnet restore CatalogCore.slnx
dotnet build CatalogCore.slnx
dotnet test CatalogCore.slnx --no-build
```

Storage integration tests need Docker; without it they skip locally but must pass in CI (see [local development](docs/how-to/local-development.md)).

Run the distributed app:

```bash
dotnet run --project src/CatalogCore.AppHost
```

Agents and maintainers: [AGENTS.md](AGENTS.md), [CONVENTIONS.md](CONVENTIONS.md).

## Status and roadmap

CatalogCore is **pre-release** (see [VERSIONING.md](VERSIONING.md)). Architectural decisions are in [`adr/`](adr/README.md). Catalogue v1 decomposition is in [ROADMAP.md](ROADMAP.md) and [`specs/`](specs/).