# How to set up local development

## When to use this guide

You want to clone CatalogCore, compile the solution, and run tests before changing code or opening a pull request.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) matching [global.json](../../global.json) (currently .NET 10).
- Optional but recommended: [Dev Container](../../.devcontainer/devcontainer.json) with Docker (Aspire CLI, Specify CLI from the `spec-kit` feature, Azure CLI, Solo Dev Vault). The Specify CLI is available in the container for a future Spec Kit re-init; repository assets (`.specify/`, `specs/`, `.cursor/skills/speckit-*`) are not checked in yet. Until then, use [GOALS.md](../../GOALS.md), [SCOPE.md](../../SCOPE.md), and [adr/](../../adr/README.md) ([AGENTS.md](../../AGENTS.md)).
- For storage integration tests: Docker (AppHost emulator via `Aspire.Hosting.Testing`; see below).

## Steps

### 1. Clone and restore

```bash
git clone https://github.com/markheydon/catalog-core.git
cd catalog-core
dotnet restore CatalogCore.slnx
```

### 2. Dev Container (recommended)

Open the repository in a Dev Container. `onCreateCommand` provisions the ASP.NET HTTPS dev certificate; `postStartCommand` runs `aspire certs trust --non-interactive`.

Contributors and agents should read [GOALS.md](../../GOALS.md), [SCOPE.md](../../SCOPE.md), [CONVENTIONS.md](../../CONVENTIONS.md), and [AGENTS.md](../../AGENTS.md).

### 3. Build

```bash
dotnet build CatalogCore.slnx
```

### 4. Run tests

Most tests do not need Azure. Storage-focused integration tests (Category `Integration` in `CatalogCore.Infrastructure.Tests`) start the CatalogCore AppHost emulator through `Aspire.Hosting.Testing` and need a working Docker daemon.

From the repository root:

```bash
dotnet test CatalogCore.slnx --no-build
```

Without Docker, those tests **skip** locally. In CI (`CI=true` on the GitHub-hosted `ubuntu-latest` runner, which provides Docker), they **fail** if the test host cannot start. The workflow is [`.github/workflows/ci.yml`](../../.github/workflows/ci.yml); harness details are in [solution architecture](../explanation/solution-architecture.md).

When developing with Aspire, running the AppHost also models Azure Storage via the emulator configured in [AppHost.cs](../../src/CatalogCore.AppHost/AppHost.cs). That path is sufficient for manual UI work; storage integration tests use the same AppHost model automatically.

### 5. Formatting and doc checks before a PR

```bash
bash scripts/verify-no-em-dash.sh
dotnet format CatalogCore.slnx --verify-no-changes
```

Full merge checklist: [CONTRIBUTING.md](../../CONTRIBUTING.md) and [plan/PULL_REQUEST_POLICY.md](../../plan/PULL_REQUEST_POLICY.md).

## Secrets in development

Do not commit Stripe keys, connection strings, or customer identifiers. Use environment variables, user secrets, or [Solo Dev Vault](https://github.com/markheydon/solo-dev-vault) with `solo-vault.json` and `sv run` (requires `az login` in the Dev Container). See [SECURITY.md](../../SECURITY.md).

## Troubleshooting

| Issue | What to try |
| --- | --- |
| Storage integration tests fail locally | Ensure Docker is running so the test host can start the AppHost storage emulator. |
| HTTPS errors from a Windows host against the Dev Container | Run `bash scripts/export-dev-cert-for-windows-host.sh` (public cert under `.local/`, gitignored). |
| SDK version mismatch | Install the SDK version from `global.json`. |

## Next steps

- [Run the application locally](run-the-application.md)
- [Projects and features](../reference/projects-and-features.md)