# Solution architecture

## Audience

Contributors orienting to the .NET solution layout and runtime topology.

## Logical layers

BillDrift follows a modular monolith split across class libraries and deployable projects:

| Layer | Project | Responsibility |
| --- | --- | --- |
| Domain | `BillDrift.Domain` | Billing types, reconciliation concepts, invariants |
| Application | `BillDrift.Application` | Use cases, orchestration, interfaces for infrastructure |
| Infrastructure | `BillDrift.Infrastructure` | Azure Table/Blob stores, PDF/CSV ingestion, external adapters |
| API | `BillDrift.Api` | Minimal APIs and HTTP boundaries over Application services |
| Web | `BillDrift.Web` | Fluent UI Blazor operator UI; calls API only (no direct storage) |
| Service defaults | `BillDrift.ServiceDefaults` | Shared Aspire service configuration |
| AppHost | `BillDrift.AppHost` | Aspire distributed application: API, Web, Azure Storage emulator |

Tests mirror production projects under `tests/` (`Domain`, `Application`, `Infrastructure`, `Api`).

## Runtime topology (local)

The distributed app targets **.NET Aspire 17** (`aspire.config.json` CLI pin and `Aspire.Hosting.*` 17.0.1 packages in [Directory.Packages.props](../../Directory.Packages.props)).

[AppHost.cs](../../src/BillDrift.AppHost/AppHost.cs) registers:

- Azure Storage with `RunAsEmulator()` (tables and blobs resources), plus named blob containers matching infrastructure defaults.
- When `IncludeCompute` is true (default for `dotnet run` and `aspire start`), **api** and **webfrontend** via experimental `AddDotnetProject`, with health checks, storage references, and `WaitFor` ordering.

Storage integration tests start the same AppHost through `Aspire.Hosting.Testing` with `UseVolumes=false` and `IncludeCompute=false` so only the emulator resources run. [AspireStorageTestHost.cs](../../tests/BillDrift.Infrastructure.Tests/Storage/AspireStorageTestHost.cs) starts the host once per test process; [AzureStorageTestSupport.cs](../../tests/BillDrift.Infrastructure.Tests/Storage/AzureStorageTestSupport.cs) supplies connection strings and enforces CI failure versus local skip when Docker is unavailable.

The Web app resolves the API via Aspire service discovery (for example `https+http://api`), not hard-coded URLs in source.

## Data storage

v1 uses **Azure Blob and Table** storage for ingestion archives, run history, approval workflow, and related indices. There is **no SQL** database in the current architecture. Integration tests may use in-memory stores or the AppHost-modelled storage emulator depending on the test project.

Consume storage only through DI-registered clients from Aspire integration packages when running under AppHost (see [AGENTS.md](../../AGENTS.md)).

## UI stack

Operator pages use **Microsoft Fluent UI for Blazor** (v5). Patterns and component usage are documented in [`.cursor/skills/fluentui-blazor-usage/`](../../.cursor/skills/fluentui-blazor-usage/).

## Architectural decisions

Binding design decisions live under [`adr/`](../../adr/). Read [adr/README.md](../../adr/README.md) first, then open an ADR when the index row matches your task.

Significant architecture changes need an ADR before implementation diverges from documented intent. The accepted ADRs record persistence layout, the reconciliation engine, exception surfacing, approval export-only behaviour, run archive immutability, and catalogue reconciliation.