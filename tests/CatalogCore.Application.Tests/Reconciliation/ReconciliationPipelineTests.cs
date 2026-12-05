using CatalogCore.Application.Reconciliation;
using CatalogCore.Domain.Common;
using CatalogCore.Domain.Reconciliation;

namespace CatalogCore.Application.Tests.Reconciliation;

public class ReconciliationPipelineTests
{
    [Fact]
    public void Invalid_scope_throws_DomainValidationException()
    {
        var engine = new ReconciliationEngine(new Mapping.ProductMappingResolver());
        var scope = new BillingPeriod(new DateOnly(2026, 2, 1), new DateOnly(2026, 1, 1));
        var request = new ReconciliationRequest(
            null,
            scope,
            ReconciliationTestDataBuilder.CleanMatchAllDomains());

        var act = () => engine.Execute(request);

        Assert.Throws<DomainValidationException>(act);
    }

    [Fact]
    public void Empty_inputs_returns_empty_run()
    {
        var engine = new ReconciliationEngine(new Mapping.ProductMappingResolver());
        var request = new ReconciliationRequest(
            RunId.FromGuid(Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee")),
            ReconciliationTestDataBuilder.DefaultScope,
            new Domain.Reconciliation.ReconciliationInputs([], [], [], [], []));

        var run = engine.Execute(request);

        Assert.Empty(run.Mismatches);
        Assert.Empty(run.MatchGroups);
        Assert.NotEqual(Guid.Empty, run.Id.Value);
    }
}
