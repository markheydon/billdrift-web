using CatalogCore.Application.Reconciliation;
using CatalogCore.Application.Tests.Reconciliation;
using CatalogCore.Domain.Common;
using CatalogCore.Domain.Reconciliation;

namespace CatalogCore.Application.Tests;

public class ReconciliationEngineStubTests
{
    [Fact]
    public void Execute_returns_empty_reconciliation_run()
    {
        var engine = new ReconciliationEngineStub();
        var request = new ReconciliationRequest(
            null,
            BillingPeriod.Create(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31)),
            new ReconciliationInputs([], [], [], [], []));

        var run = engine.Execute(request);

        Assert.Empty(run.Mismatches);
        Assert.Empty(run.ProposedChanges);
        Assert.NotEqual(Guid.Empty, run.Id.Value);
    }
}
