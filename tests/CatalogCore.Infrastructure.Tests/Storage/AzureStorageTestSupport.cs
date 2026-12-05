using Azure.Data.Tables;
using Azure.Storage.Blobs;

namespace CatalogCore.Infrastructure.Tests.Storage;

/// <summary>
/// Shared helpers for Azure Blob/Table integration tests against the AppHost-modelled storage emulator.
/// </summary>
internal static class AzureStorageTestSupport
{
    public const string IntegrationTrait = "Integration";

    public static async Task EnsureAvailableOrSkipAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await AspireStorageTestHost.EnsureStartedAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (IsContinuousIntegration())
            {
                throw new InvalidOperationException(
                    "Aspire storage integration tests require Docker and a working AppHost test host in CI.",
                    ex);
            }

            Assert.Skip(
                $"Aspire storage emulator not available. Ensure Docker is running. {ex.Message}");
        }
    }

    private static bool IsContinuousIntegration() =>
        string.Equals(Environment.GetEnvironmentVariable("CI"), "true", StringComparison.OrdinalIgnoreCase);

    public static string GetBlobsConnectionString() => AspireStorageTestHost.GetBlobsConnectionString();

    public static string GetTablesConnectionString() => AspireStorageTestHost.GetTablesConnectionString();

    /// <summary>Returns the blob service connection string for tests that need a single connection for both clients.</summary>
    public static string GetConnectionString() => GetBlobsConnectionString();

    public static BlobServiceClient CreateBlobServiceClient(string connectionString)
    {
        var options = new BlobClientOptions();
        options.Retry.MaxRetries = 0;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.MaxDelay = TimeSpan.Zero;
        options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);

        return new BlobServiceClient(connectionString, options);
    }

    public static TableServiceClient CreateTableServiceClient(string connectionString)
    {
        var options = new TableClientOptions();
        options.Retry.MaxRetries = 0;
        options.Retry.Delay = TimeSpan.Zero;
        options.Retry.MaxDelay = TimeSpan.Zero;
        options.Retry.NetworkTimeout = TimeSpan.FromSeconds(30);

        return new TableServiceClient(connectionString, options);
    }
}
