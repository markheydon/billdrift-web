# How to run the application locally

## When to use this guide

You want to start the distributed CatalogCore stack (API, Blazor operator UI, Azurite-backed storage) for manual validation or operator workflows.

**What you will see today:** The UI implements **retained** billing ingestion and reconciliation, not the catalogue-first v1 product ([ADR-0009](../../adr/adr-0009-catalogue-first-product-boundary.md), [ROADMAP.md](../../ROADMAP.md)). Use it to validate existing capabilities until authoritative catalogue features land.

## Prerequisites

- Completed [local development setup](local-development.md) (build succeeds).
- Ports available for the Aspire dashboard, API, Web, and storage emulator.

## Steps

### 1. Start the AppHost

From the repository root:

```bash
dotnet run --project src/CatalogCore.AppHost
```

Alternatively, use the Aspire CLI from the repository root if you prefer (`aspire start --non-interactive`); both launch the same distributed application model.

### 2. Open the dashboard and web frontend

When the host starts, note the Aspire dashboard URL in the console. Open the **webfrontend** resource URL (HTTPS, port assigned at runtime).

Health endpoints exist on API and Web at `/health`.

### 3. Typical operator flow (high level)

1. Import source files (Giacom billing PDF, Stripe CSV bundle, subscription management CSV, retail pricing CSV) through the UI or API.
2. Start a reconciliation run for a billing period with the ingestion IDs from those imports.
3. Review exceptions, classification, and catalogue checks as applicable.
4. Create approval proposals, review them, and export approved changesets (no unattended Stripe writes; see [reconciliation workflow](../explanation/reconciliation-workflow.md)).

Exercise each primary workflow through the operator UI (imports, reconciliation run, exceptions, classification, catalogue checks, approval proposals, export). Test fixtures live under `tests/fixtures/` and back automated tests in `tests/CatalogCore.*.Tests/`.

### 4. Operator identity in development

Approval APIs resolve operator context on the server ([ADR-0005](../../adr/adr-0005-approval-exports-changesets-only.md)). In **Development** only, you may send:

- `X-Operator-Id`: sets the operator identifier for the request.
- `X-Operator-ReadOnly: true`: denies approval write access even if an id is present.

Outside Development these headers are ignored. When authentication is wired in, use claims and the `ApprovalOperator` role (`OperatorContextResolver` in `CatalogCore.Api`).

## Troubleshooting

| Issue | What to try |
| --- | --- |
| Web cannot reach API | Confirm both resources are healthy in the Aspire dashboard; Web references the API via service discovery. |
| Upload or persistence errors | Confirm the storage emulator started with the AppHost (`RunAsEmulator()` on Azure Storage). |
| Certificate warnings | In the Dev Container, `aspire certs trust` runs on start; on other hosts run `dotnet dev-certs https --trust`. |

## Next steps

- [Reconciliation workflow](../explanation/reconciliation-workflow.md)
- [Solution architecture](../explanation/solution-architecture.md)