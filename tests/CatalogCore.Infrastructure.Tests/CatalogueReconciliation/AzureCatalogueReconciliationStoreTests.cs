using CatalogCore.Domain.CatalogueReconciliation;
using CatalogCore.Infrastructure.CatalogueReconciliation;
using CatalogCore.Infrastructure.Tests.Storage;
using Microsoft.Extensions.Options;

namespace CatalogCore.Infrastructure.Tests.CatalogueReconciliation;

public sealed class AzureCatalogueReconciliationStoreTests
{
    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task Catalogue_run_round_trips_through_blob_and_table()
    {
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(TestContext.Current.CancellationToken);

        var options = Options.Create(new CatalogueReconciliationStorageOptions
        {
            BlobContainerName = $"catalogue-runs-{Guid.NewGuid():N}",
            TableName = $"catalogueruns{Guid.NewGuid():N}"
        });

        var store = new AzureCatalogueReconciliationStore(
            AzureStorageTestSupport.CreateBlobServiceClient(AzureStorageTestSupport.GetBlobsConnectionString()),
            AzureStorageTestSupport.CreateTableServiceClient(AzureStorageTestSupport.GetTablesConnectionString()),
            options);

        var run = new CatalogueReconciliationRun(
            CatalogueRunId.New(),
            DateTimeOffset.UtcNow,
            new CatalogueReconciliationInputs([], [], [], [], new CatalogueInputReferences(null, null, null, null)),
            [],
            [],
            new CatalogueReconciliationSummary(0, new Dictionary<CatalogueExceptionType, int>(), 0, 0, 0, 0),
            new CatalogueReconciliationOptions());

        await store.SaveRunAsync(run, TestContext.Current.CancellationToken);
        var loaded = await store.GetRunAsync(run.RunId, TestContext.Current.CancellationToken);

        Assert.NotNull(loaded);
        Assert.Equal(run.RunId, loaded!.RunId);

        var listed = await store.ListRunsAsync(10, TestContext.Current.CancellationToken);
        Assert.Contains(listed, r => r.CatalogueRunId == run.RunId);
    }
}
