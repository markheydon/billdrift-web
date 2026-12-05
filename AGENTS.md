# Agent Instructions

Repository-specific operating rules for AI coding agents.

## Core Context

Read before non-trivial changes:

- `docs/README.md` (contributor doc index)
- `GOALS.md`
- `SCOPE.md`
- `CONVENTIONS.md`
- `adr/` - accepted decisions

Also follow [`.cursor/rules/dotnet-build-quality.mdc`](.cursor/rules/dotnet-build-quality.mdc) for build and test gates.

## Language

UK English in documentation, comments, and user-facing text. Do not use the em dash (U+2014); see `CONVENTIONS.md` (Documentation).

## Tech Stack

- .NET 10.0 (SDK pinned in `global.json`).
- .NET Aspire 17 AppHost ([aspire.config.json](aspire.config.json)) with Azure Storage (`RunAsEmulator()` locally).
- xUnit v3 with Microsoft.Testing.Platform; NSubstitute when mocks are required; built-in asserts only.
- Blazor operator UI: Microsoft Fluent UI for Blazor; use [`.cursor/skills/fluentui-blazor-usage`](.cursor/skills/fluentui-blazor-usage).

## Local dependencies

- **Azure Storage emulator** for storage integration tests: modelled only in **CatalogCore.AppHost** (`RunAsEmulator()` on Azure Storage). Infrastructure integration tests start that AppHost through `Aspire.Hosting.Testing` (Docker required). Do not add manual Azurite boot to the Dev Container.
- **Solo Dev Vault** (`sv`): Dev Container feature installs the CLI; use `solo-vault.json` and `sv run` for local secrets (requires `az login` in the container). Do not commit manifests with secret values.

## Skills

### Configuration inventory

[`.cursor/settings.json`](.cursor/settings.json) enables Cursor plugin bundles for **dotnet-agent-skills** and **aspire-skills/aspire**. Plugin skills load from the Cursor plugin cache, **not** from `.agents/skills/`. Do not pin `gitRef` in settings unless the user explicitly asks.

| Source | In this repo |
| --- | --- |
| Project skills | [`.agents/skills/`](.agents/skills/) (authored in git) |
| .NET plugin bundles | `dotnet`, `dotnet-blazor`, `dotnet-test`, `dotnet-data`, `dotnet-nuget` |
| Aspire workflow bundle | `aspire-skills/aspire` |
| Fluent UI | `.cursor/skills/fluentui-blazor-usage/` |
| `dotnet-inspect` companion | Vendored [`.agents/skills/dotnet-inspect/`](.agents/skills/dotnet-inspect/) ([richlander/dotnet-inspect](https://github.com/richlander/dotnet-inspect)) |

### Project skills

| Skill | Use when |
| --- | --- |
| `create-architectural-decision-record` | Creating or major-updating an ADR |
| `project-documentation` | Diátaxis and project-aware docs (README, `docs/`, placement) |
| `code-review` | PR or branch review before merge (see `.cursor/commands/loop-code-review.md`) |
| `implementation-guardrails` | Non-trivial implementation, refactors, analyzer/build fixes, new abstractions |
| `dotnet-inspect` | Evidence-first .NET package and API investigation |
| `fluentui-blazor-usage` | Fluent UI Blazor components, theming, grids, forms |

### Precedence (repository guidance wins)

| Topic | Use first | Plugin skill only when |
| --- | --- | --- |
| Implementation / architecture | `implementation-guardrails` + ADRs | `csharp-refactoring`, `csharp-expert`, `msbuild` |
| Pre-merge review | `code-review` | - |
| Tests | `CONVENTIONS.md`, `.cursor/rules/testing.mdc` | `run-tests`, `platform-detection`, `code-testing`, `test-gap-analysis`; not `writing-mstest-tests` |
| NuGet / CPM | Explicit user approval in this file | `convert-to-cpm` when maintaining `Directory.Packages.props` |
| EF Core | ADRs + conventions | `optimizing-ef-core-queries` |
| Aspire / AppHost | `aspire` plugin router + `dotnet-inspect` | - |

### Curated plugin routing

| Skill or bundle | Use when |
| --- | --- |
| `run-tests` | Choosing correct `dotnet test` / MTP flags for this solution |
| `platform-detection` | Uncertain test platform before running or filtering |
| `code-testing` | Writing or repairing xUnit tests (respect repo assert and mock rules) |
| `test-gap-analysis` | Checking whether tests would catch a production change |
| `csharp-refactoring` | Behaviour-preserving refactors (pair with `dotnet-breaking-changes` if public API) |
| `msbuild` | Build failures, targets, binlogs (not routine feature work) |
| `convert-to-cpm` | Central package management changes |
| `optimizing-ef-core-queries` | EF performance review |
| `aspire`, `aspire-init`, `aspireify`, `aspire-orchestration`, `aspire-monitoring`, `aspire-deployment`, `aspire-project-v2-migration` | AppHost wiring, CLI lifecycle, logs, deploy |

## Aspire and dependencies

When a distributed app is modelled in the CatalogCore AppHost, consume every integrated resource through the DI registrations and client types from the matching Aspire integration package. Do **not** construct connections from guessed or hard-coded connection strings when AppHost already models that resource.

Do not unit-test Aspire AppHost resource modelling or orchestration.

### Central package management

Do not add or remove NuGet packages unless the user has explicitly instructed that work. When implementation **does** introduce packages, or when you are explicitly maintaining central versions:

- Add package versions only in `Directory.Packages.props`.
- Pin each newly introduced package at the **latest stable version** available when it is added.
- Before finishing dependency-related work, run `dotnet package list --outdated`, upgrade where appropriate, then run the full test suite after version changes.

## Testing policy

- xUnit v3, built-in `Assert`, NSubstitute; fixture and integration tests for ingestion and APIs.
- Do **not** add Playwright, browser E2E projects, or a `playwright-cli` skill. Browser checks stay manual or in-editor when needed.

## Spec Kit

The Dev Container includes the Specify CLI (`spec-kit` feature). **Roadmaps only** are checked in under `specs/**/roadmap.md`, sequenced from [ROADMAP.md](ROADMAP.md). A roadmap row names a slice; it is not permission to implement without a Spec Kit feature spec and tasks. Do not add `spec.md`, `plan.md`, or `tasks.md` under `specs/` unless the user asks for Spec Kit specify work.

`.specify/` and `.cursor/skills/speckit-*` are still absent until Spec Kit is re-initialised (`/speckit-constitution` and related steps). Until then, use `GOALS.md`, `SCOPE.md`, `ROADMAP.md`, and `adr/` for product constraints. Do not edit `.specify/` templates or Spec Kit skill sources unless the user explicitly asks.

When `.specify/memory/constitution.md` and per-feature specs exist, ground feature work in Spec Kit; where the constitution conflicts with this file on test tooling, `CONVENTIONS.md` wins until amended.

Typical flow once Spec Kit is active:

```text
/speckit-constitution → /speckit-specify → /speckit-plan → /speckit-tasks
  → (optional) do-analyse-after-tasks → do-implement → (optional) do-converge-after-implement
  → (optional) loop-code-review
```

| Cursor command | Role |
| --- | --- |
| [do-analyse-after-tasks.md](.cursor/commands/do-analyse-after-tasks.md) | Optional pre-implementation audit of spec/plan/tasks |
| [do-implement.md](.cursor/commands/do-implement.md) | Implement `tasks.md` with branch, build/test, and PR conventions |
| [do-converge-after-implement.md](.cursor/commands/do-converge-after-implement.md) | Optional post-implementation gap pass |
| [loop-code-review.md](.cursor/commands/loop-code-review.md) | Looped merge-readiness review |

## Task Routing

- **Code** (`src/`, `tests/`): `CONVENTIONS.md` and path-scoped rules in `.cursor/rules/`.
- **New product work:** `GOALS.md`, `SCOPE.md`, `ROADMAP.md`, ADRs, and `implementation-guardrails`; run Spec Kit specify/plan/tasks for one roadmap row at a time after re-init.
- **Documentation** (`**/*.md` except `adr/`): `project-documentation` skill.
- **ADRs** (`adr/*.md`): ADR skill only.
- **Feature specs** (`specs/**`): Spec Kit skills and constitution when present.

## Not allowed without explicit instruction

- Add or remove NuGet packages (except updating central versions in `Directory.Packages.props` when the user explicitly asks you to maintain dependencies).
- Modify CI/CD behaviour.
- Commit secrets or API keys.

## Pull request workflow

Follow [plan/PULL_REQUEST_POLICY.md](plan/PULL_REQUEST_POLICY.md) and [`.github/PULL_REQUEST_TEMPLATE.md`](.github/PULL_REQUEST_TEMPLATE.md).

Before opening a PR (run the full test suite with Docker available so storage integration tests can start the AppHost emulator):

```bash
bash scripts/verify-no-em-dash.sh
dotnet format CatalogCore.slnx --verify-no-changes
dotnet restore CatalogCore.slnx
dotnet build CatalogCore.slnx --no-restore
dotnet test CatalogCore.slnx --no-build
```

For a full clean verification, use the sequence in [`.cursor/rules/dotnet-build-quality.mdc`](.cursor/rules/dotnet-build-quality.mdc).

Title shape: `[Type] Imperative summary (#NNN)` with labels from [plan/LABEL_STRATEGY.md](plan/LABEL_STRATEGY.md).

All agent-authored pull requests require human review before merge.