using CatalogCore.Application.Import;
using CatalogCore.Application.Ingestion;
using CatalogCore.Infrastructure.Ingestion;
using CatalogCore.Infrastructure.Tests.Storage;
using Microsoft.Extensions.Options;

namespace CatalogCore.Infrastructure.Tests.Ingestion;

public sealed class AzureTableIngestionRunIndexStoreTests
{
    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task Ingestion_run_round_trips_through_table()
    {
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(TestContext.Current.CancellationToken);

        var store = CreateStore($"ingestiontable{Guid.NewGuid():N}");
        var ingestionId = Guid.NewGuid();
        var uploadedAt = DateTimeOffset.UtcNow;

        var inProgress = new SubscriptionManagementIngestionRun
        {
            IngestionId = ingestionId,
            ContentFingerprint = "abc123",
            UploadedAt = uploadedAt,
            Status = IngestionRunStatus.InProgress,
            SourceBlobPath = $"{ingestionId:D}/source/sample.csv"
        };

        await store.CreateInProgressAsync(inProgress, TestContext.Current.CancellationToken);

        var completed = inProgress with
        {
            Status = IngestionRunStatus.Completed,
            CompletedAt = uploadedAt.AddMinutes(1),
            ResultManifestBlobPath = $"{ingestionId:D}/result/manifest.json",
            Summary = new Application.Import.SubscriptionManagementCsvIngestionSummary
            {
                RowsEmitted = 3
            }
        };

        await store.CompleteAsync(completed, TestContext.Current.CancellationToken);
        var loaded = await store.GetByIdAsync(ingestionId, TestContext.Current.CancellationToken);

        Assert.NotNull(loaded);
        Assert.Equal(IngestionRunStatus.Completed, loaded!.Status);
        Assert.Equal(3, loaded.Summary!.RowsEmitted);
    }

    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task Retail_pricing_run_round_trips_through_table()
    {
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(TestContext.Current.CancellationToken);

        var store = CreateStore($"retailtable{Guid.NewGuid():N}");
        var ingestionId = Guid.NewGuid();
        var uploadedAt = DateTimeOffset.UtcNow;

        var inProgress = new RetailPricingIngestionRun
        {
            IngestionId = ingestionId,
            ContentFingerprint = "pricing123",
            UploadedAt = uploadedAt,
            Status = IngestionRunStatus.InProgress,
            SourceBlobPath = $"{ingestionId:D}/source/pricing.csv"
        };

        await store.CreateRetailPricingInProgressAsync(inProgress, TestContext.Current.CancellationToken);

        var completed = inProgress with
        {
            Status = IngestionRunStatus.Completed,
            CompletedAt = uploadedAt.AddMinutes(1),
            ResultManifestBlobPath = $"{ingestionId:D}/result/manifest.json",
            Summary = new RetailPricingCsvIngestionSummary
            {
                ResolvedPriceCount = 3
            }
        };

        await store.CompleteRetailPricingAsync(completed, TestContext.Current.CancellationToken);
        var loaded = await store.GetRetailPricingByIdAsync(ingestionId, TestContext.Current.CancellationToken);

        Assert.NotNull(loaded);
        Assert.Equal(IngestionRunStatus.Completed, loaded!.Status);
        Assert.Equal(3, loaded.Summary!.ResolvedPriceCount);
    }

    private static AzureTableIngestionRunIndexStore CreateStore(string tableName)
    {
        var tableServiceClient = AzureStorageTestSupport.CreateTableServiceClient(AzureStorageTestSupport.GetTablesConnectionString());
        return new AzureTableIngestionRunIndexStore(
            tableServiceClient,
            Options.Create(new IngestionStorageOptions { TableName = tableName }));
    }
}
