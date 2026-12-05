# How to set up local development

## When to use this guide

You want to clone BillDrift, compile the solution, and run tests before changing code or opening a pull request.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) matching [global.json](../../global.json) (currently .NET 10).
- Optional but recommended: [Dev Container](../../.devcontainer/devcontainer.json) with Docker (Aspire CLI, Specify CLI from the `spec-kit` feature, Azure CLI, Solo Dev Vault). The Specify CLI is available in the container for a future Spec Kit re-init; repository assets (`.specify/`, `specs/`, `.cursor/skills/speckit-*`) are not checked in yet. Until then, use [GOALS.md](../../GOALS.md), [SCOPE.md](../../SCOPE.md), and [adr/](../../adr/README.md) ([AGENTS.md](../../AGENTS.md)).
- For storage integration tests: Azurite (see below).

## Steps

### 1. Clone and restore

```bash
git clone https://github.com/markheydon/billdrift-web.git
cd billdrift-web
dotnet restore BillDrift.slnx
```

### 2. Dev Container (recommended)

Open the repository in a Dev Container. `onCreateCommand` provisions the ASP.NET HTTPS dev certificate; `postStartCommand` runs `aspire certs trust --non-interactive`.

Contributors and agents should read [GOALS.md](../../GOALS.md), [SCOPE.md](../../SCOPE.md), [CONVENTIONS.md](../../CONVENTIONS.md), and [AGENTS.md](../../AGENTS.md).

### 3. Build

```bash
dotnet build BillDrift.slnx
```

### 4. Run tests

Most tests do not need Azure. CI and storage-focused tests expect Azurite on ports 10000-10002 (see [`.github/workflows/ci.yml`](../../.github/workflows/ci.yml)).

From the repository root:

```bash
dotnet test BillDrift.slnx --no-build
```

When developing with Aspire, running the AppHost also models Azure Storage via the emulator configured in [AppHost.cs](../../src/BillDrift.AppHost/AppHost.cs). That path is sufficient for manual UI work; use the same Azurite container as CI when you need parity with the integration test job.

### 5. Formatting and doc checks before a PR

```bash
bash scripts/verify-no-em-dash.sh
dotnet format BillDrift.slnx --verify-no-changes
```

Full merge checklist: [CONTRIBUTING.md](../../CONTRIBUTING.md) and [plan/PULL_REQUEST_POLICY.md](../../plan/PULL_REQUEST_POLICY.md).

## Secrets in development

Do not commit Stripe keys, connection strings, or customer identifiers. Use environment variables, user secrets, or [Solo Dev Vault](https://github.com/markheydon/solo-dev-vault) with `solo-vault.json` and `sv run` (requires `az login` in the Dev Container). See [SECURITY.md](../../SECURITY.md).

## Troubleshooting

| Issue | What to try |
| --- | --- |
| Storage integration tests fail locally | Ensure Docker is running and Azurite matches CI, or run tests only after starting AppHost with the storage emulator. |
| HTTPS errors from a Windows host against the Dev Container | Run `bash scripts/export-dev-cert-for-windows-host.sh` (public cert under `.local/`, gitignored). |
| SDK version mismatch | Install the SDK version from `global.json`. |

## Next steps

- [Run the application locally](run-the-application.md)
- [Projects and features](../reference/projects-and-features.md)