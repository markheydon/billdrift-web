# Contributing

Thanks for your interest in BillDrift.

Read [GOALS.md](GOALS.md), [SCOPE.md](SCOPE.md), [CONVENTIONS.md](CONVENTIONS.md), [VERSIONING.md](VERSIONING.md), and [AGENTS.md](AGENTS.md).

Extended contributor guides: [docs/README.md](docs/README.md) (local development, architecture, and the [capability map](docs/reference/projects-and-features.md)).

## Build and test

From the repository root. Most tests run without Azure; storage integration tests need Azurite (CI starts it in [`.github/workflows/ci.yml`](.github/workflows/ci.yml)). Locally, run BillDrift AppHost for the storage emulator modelled in `AppHost.cs`, or mirror CI's Azurite container when executing those tests explicitly:

```bash
dotnet restore BillDrift.slnx
dotnet format BillDrift.slnx --verify-no-changes
dotnet build BillDrift.slnx --no-restore
dotnet test BillDrift.slnx --no-build
```

Before large documentation edits, run `bash scripts/verify-no-em-dash.sh` when you are preparing a PR.

For HTTPS trust when browsing the app from a Windows host against a Dev Container, run `bash scripts/export-dev-cert-for-windows-host.sh` (writes a **public** cert under `.local/`, which is gitignored).

## Pull requests

Follow [plan/PULL_REQUEST_POLICY.md](plan/PULL_REQUEST_POLICY.md) and complete [`.github/PULL_REQUEST_TEMPLATE.md`](.github/PULL_REQUEST_TEMPLATE.md).

## Architectural decisions

Significant design choices are recorded under [`adr/`](adr/README.md). Propose a new ADR (via the ADR skill) before diverging from an accepted decision.