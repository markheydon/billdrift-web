using CatalogCore.Domain.Classification;
using CatalogCore.Domain.Common;
using CatalogCore.Infrastructure.Classification;
using CatalogCore.Infrastructure.Tests.Storage;
using Microsoft.Extensions.Options;

namespace CatalogCore.Infrastructure.Tests.Classification;

public sealed class AzureTableItemClassificationStoreTests
{
    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task SaveOverrideAsync_RoundTripsOverride()
    {
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(TestContext.Current.CancellationToken);

        var cancellationToken = TestContext.Current.CancellationToken;
        var tableServiceClient = AzureStorageTestSupport.CreateTableServiceClient(AzureStorageTestSupport.GetTablesConnectionString());
        var options = Options.Create(new ClassificationStorageOptions { TableName = $"itemclassifications{Guid.NewGuid():N}" });
        var store = new AzureTableItemClassificationStore(tableServiceClient, options);

        var itemRef = ReconciliationItemRef.Create(
            ReconciliationItemKind.SupplierCost,
            $"test:{Guid.NewGuid():N}",
            MexId.Create("MEX-ROUNDTRIP"));

        await store.SaveOverrideAsync(new ClassificationOverride(
            itemRef,
            ReconciliationItemClassification.MicrosoftCsp,
            "round trip test",
            "test-operator",
            DateTimeOffset.UtcNow),
            cancellationToken);

        var loaded = await store.GetOverrideAsync(itemRef, cancellationToken);
        Assert.NotNull(loaded);
        Assert.Equal(ReconciliationItemClassification.MicrosoftCsp, loaded!.Classification);
    }
}
