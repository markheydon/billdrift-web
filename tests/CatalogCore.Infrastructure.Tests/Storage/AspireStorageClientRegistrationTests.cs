using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CatalogCore.Infrastructure.Tests.Storage;

public sealed class AspireStorageClientRegistrationTests
{
    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task AddAzure_service_clients_resolve_against_emulator()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(cancellationToken);

        var builder = Host.CreateApplicationBuilder();
        builder.Configuration["ConnectionStrings:blobs"] = AzureStorageTestSupport.GetBlobsConnectionString();
        builder.Configuration["ConnectionStrings:tables"] = AzureStorageTestSupport.GetTablesConnectionString();
        builder.AddAzureBlobServiceClient("blobs");
        builder.AddAzureTableServiceClient("tables");

        using var host = builder.Build();
        var blobServiceClient = host.Services.GetRequiredService<BlobServiceClient>();
        var tableServiceClient = host.Services.GetRequiredService<TableServiceClient>();

        await blobServiceClient.GetPropertiesAsync(cancellationToken: cancellationToken);
        await tableServiceClient.GetPropertiesAsync(cancellationToken: cancellationToken);
    }
}
