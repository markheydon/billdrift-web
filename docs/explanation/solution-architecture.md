# Solution architecture

## Audience

Contributors orienting to the .NET solution layout and runtime topology.

Catalogue-first v1 direction: [ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md) and [ROADMAP.md](../../ROADMAP.md). The layout below reflects code that exists today (mostly retained reconciliation and ingestion).

## Logical layers

CatalogCore follows a modular monolith split across class libraries and deployable projects:

| Layer | Project | Responsibility |
| --- | --- | --- |
| Domain | `CatalogCore.Domain` | Domain types today centre on billing and reconciliation; authoritative catalogue types will be added per [ROADMAP.md](../../ROADMAP.md) |
| Application | `CatalogCore.Application` | Use cases, orchestration, interfaces for infrastructure |
| Infrastructure | `CatalogCore.Infrastructure` | Azure Table/Blob stores, PDF/CSV ingestion, external adapters |
| API | `CatalogCore.Api` | Minimal APIs and HTTP boundaries over Application services |
| Web | `CatalogCore.Web` | Fluent UI Blazor operator UI; calls API only (no direct storage) |
| Service defaults | `CatalogCore.ServiceDefaults` | Shared Aspire service configuration |
| AppHost | `CatalogCore.AppHost` | Aspire distributed application: API, Web, Azure Storage emulator |

Tests mirror production projects under `tests/` (`Domain`, `Application`, `Infrastructure`, `Api`).

## Runtime topology (local)

The distributed app targets **.NET Aspire 17** (`aspire.config.json` CLI pin and `Aspire.Hosting.*` 17.0.1 packages in [Directory.Packages.props](../../Directory.Packages.props)).

[AppHost.cs](../../src/CatalogCore.AppHost/AppHost.cs) registers:

- Azure Storage with `RunAsEmulator()` (tables and blobs resources), plus named blob containers matching infrastructure defaults.
- When `IncludeCompute` is true (default for `dotnet run` and `aspire start`), **api** and **webfrontend** via experimental `AddDotnetProject`, with health checks, storage references, and `WaitFor` ordering.

Storage integration tests start the same AppHost through `Aspire.Hosting.Testing` with `UseVolumes=false` and `IncludeCompute=false` so only the emulator resources run. [AspireStorageTestHost.cs](../../tests/CatalogCore.Infrastructure.Tests/Storage/AspireStorageTestHost.cs) starts the host once per test process; [AzureStorageTestSupport.cs](../../tests/CatalogCore.Infrastructure.Tests/Storage/AzureStorageTestSupport.cs) supplies connection strings and enforces CI failure versus local skip when Docker is unavailable.

The Web app resolves the API via Aspire service discovery (for example `https+http://api`), not hard-coded URLs in source.

## Data storage

The **current** persistence layout uses **Azure Blob and Table** storage for ingestion archives, run history, approval workflow, and related indices. There is **no SQL** database in the architecture today. Authoritative catalogue storage will need its own ADR when implemented ([ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md)). Integration tests may use in-memory stores or the AppHost-modelled storage emulator depending on the test project.

Consume storage only through DI-registered clients from Aspire integration packages when running under AppHost (see [AGENTS.md](../../AGENTS.md)).

## UI stack

Operator pages use **Microsoft Fluent UI for Blazor** (v5). Patterns and component usage are documented in [`.cursor/skills/fluentui-blazor-usage/`](../../.cursor/skills/fluentui-blazor-usage/).

## Architectural decisions

Binding design decisions live under [`adr/`](../../adr/). Read [adr/README.md](../../adr/README.md) first, then open an ADR when the index row matches your task.

Significant architecture changes need an ADR before implementation diverges from documented intent. The accepted ADRs record persistence layout for current features, the reconciliation engine, exception surfacing, approval export-only behaviour, run archive immutability, and Stripe catalogue price-reconciliation ([ADR-0007](../../adr/adr-0007-catalogue-reconciliation-price-replacement.md)). Product direction for the business-owned catalogue is in [GOALS.md](../../GOALS.md) and [ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md).