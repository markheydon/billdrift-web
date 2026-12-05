> Coding and design conventions for this repository.

# Conventions

**Project:** BillDrift
**Last updated:** 5 December 2026

When in doubt, follow this file. Significant architecture changes need an ADR. For billing-specific principles in Spec Kit work, see `.specify/memory/constitution.md`; where it conflicts with this file on test tooling, this file wins until the constitution is amended.

---

## Project Structure

```
src/
├── BillDrift.Domain/
├── BillDrift.Application/
├── BillDrift.Infrastructure/
├── BillDrift.Api/
├── BillDrift.Web/
└── BillDrift.AppHost/

tests/
├── BillDrift.Domain.Tests/
├── BillDrift.Application.Tests/
├── BillDrift.Infrastructure.Tests/
├── BillDrift.Api.Tests/
├── BillDrift.Web.Tests/
└── BillDrift.IntegrationTests/

specs/          # Spec Kit feature folders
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
- **Comments** on billing rules, parsers, reconciliation algorithms, and non-obvious behaviour (constitution expectation).
- **HTTP outbound calls:** use `IHttpClientFactory` and typed clients.

---

## Testing

- **xUnit v3** with Microsoft.Testing.Platform.
- **NSubstitute** when mocks are required.
- **Built-in `Assert` only** - no FluentAssertions, Shouldly, Moq, NUnit, or MSTest.
- Prove billing behaviour with unit tests and fixture integration tests (Azurite for storage integration tests in CI and Dev Container).
- Do **not** add Playwright, browser E2E projects, or the `playwright-cli` skill.
- Do not unit-test Aspire AppHost resource modelling or orchestration.
- Test methods: describe business outcomes; `Method_State_Expected` or narrative names are acceptable.

---

## Documentation

- UK English in docs and comments.
- Do not use the em dash (Unicode U+2014) in **new** governance and contributor docs. Use spaced ASCII hyphen ` - ` in prose. Run [`scripts/verify-no-em-dash.sh`](scripts/verify-no-em-dash.sh) before large doc edits when the check is wired in CI.
- User-facing docs may grow under `docs/`; see `.agents/skills/project-documentation/`.