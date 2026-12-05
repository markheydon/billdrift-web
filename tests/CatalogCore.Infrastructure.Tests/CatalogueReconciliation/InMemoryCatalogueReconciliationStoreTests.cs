using CatalogCore.Domain.CatalogueReconciliation;
using CatalogCore.Infrastructure.CatalogueReconciliation;

namespace CatalogCore.Infrastructure.Tests.CatalogueReconciliation;

public class InMemoryCatalogueReconciliationStoreTests
{
    [Fact]
    public async Task Save_and_load_round_trip_preserves_run()
    {
        var store = new InMemoryCatalogueReconciliationStore();
        var inputs = new CatalogueReconciliationInputs(
            [],
            [],
            [],
            [],
            new CatalogueInputReferences(null, null, null, null));

        var run = new CatalogueReconciliationRun(
            CatalogueRunId.New(),
            DateTimeOffset.UtcNow,
            inputs,
            [],
            [],
            new CatalogueReconciliationSummary(0, new Dictionary<CatalogueExceptionType, int>(), 0, 0, 0, 0),
            new CatalogueReconciliationOptions());

        await store.SaveRunAsync(run, TestContext.Current.CancellationToken);
        var loaded = await store.GetRunAsync(run.RunId, TestContext.Current.CancellationToken);

        Assert.NotNull(loaded);
        Assert.Equal(run.RunId, loaded!.RunId);
    }
}
