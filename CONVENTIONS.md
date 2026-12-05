> Coding and design conventions for this repository.

# Conventions

**Project:** CatalogCore
**Last updated:** 5 December 2026

When in doubt, follow this file. Significant architecture changes need an ADR ([adr/README.md](adr/README.md)).

---

## Project Structure

```
src/
├── CatalogCore.Domain/
├── CatalogCore.Application/
├── CatalogCore.Infrastructure/
├── CatalogCore.Api/
├── CatalogCore.Web/
├── CatalogCore.ServiceDefaults/
└── CatalogCore.AppHost/

tests/
├── CatalogCore.Domain.Tests/
├── CatalogCore.Application.Tests/
├── CatalogCore.Infrastructure.Tests/
└── CatalogCore.Api.Tests/

adr/            # Architectural decision records
```

---

## Target framework

- Default **`net10.0`** on projects; SDK pinned in `global.json`.
- Nullable reference types and implicit usings enabled via `Directory.Build.props`.

---

## C# patterns

- **Async/await** for I/O; propagate `CancellationToken` on public async APIs.
- **Treat warnings as errors** on domain, application, and infrastructure projects; other projects follow project files.
- **XML documentation** on public API members in libraries with `TreatWarningsAsErrors`.
- **Comments** on billing rules, parsers, reconciliation algorithms, and non-obvious behaviour.
- **HTTP outbound calls:** use `IHttpClientFactory` and typed clients.

---

## Testing

- **xUnit v3** with Microsoft.Testing.Platform.
- **NSubstitute** when mocks are required.
- **Built-in `Assert` only** - no FluentAssertions, Shouldly, Moq, NUnit, or MSTest.
- Prove billing behaviour with unit tests and fixture integration tests. Storage integration tests start the CatalogCore AppHost emulator via `Aspire.Hosting.Testing` (Docker required); local manual work uses the same model through `RunAsEmulator()` when you run the distributed app.
- Do **not** add Playwright, browser E2E projects, or the `playwright-cli` skill.
- Do not unit-test Aspire AppHost resource modelling or orchestration.
- Test methods: describe business outcomes; `Method_State_Expected` or narrative names are acceptable.

---

## Pragmatic simplicity

- Start with the simplest design that meets the current requirement.
- Do not introduce abstractions (interfaces, factories, mediators, extra project boundaries) unless at least one of the following applies:
  - More than one active implementation exists or is being added.
  - A test seam is required and concrete types cannot reasonably provide it.
  - Duplication would remain without the abstraction.
  - An external dependency must be isolated from domain or application logic.

---

## Documentation

- UK English in docs and comments.
- Do not use the em dash (Unicode U+2014) in governance, contributor, product source, and spec docs in this repo. Use spaced ASCII hyphen ` - ` in prose; use a single `-` for empty UI placeholders. Run [`scripts/verify-no-em-dash.sh`](scripts/verify-no-em-dash.sh) before large doc edits and when preparing a PR.
- Contributor and operator guides live under [`docs/`](docs/README.md); index and Diátaxis map on that page. Author or extend docs with `.agents/skills/project-documentation/`.