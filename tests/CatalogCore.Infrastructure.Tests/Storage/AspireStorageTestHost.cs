using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace CatalogCore.Infrastructure.Tests.Storage;

/// <summary>
/// Starts the CatalogCore AppHost once per test process so storage integration tests use the modelled Azurite resource.
/// </summary>
internal static class AspireStorageTestHost
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(3);

    private static DistributedApplication? _app;
    private static string? _blobsConnectionString;
    private static string? _tablesConnectionString;
    private static Exception? _startupFailure;

    public static async Task EnsureStartedAsync(CancellationToken cancellationToken = default)
    {
        if (_blobsConnectionString is not null && _tablesConnectionString is not null)
        {
            return;
        }

        if (_startupFailure is not null)
        {
            throw new InvalidOperationException("Aspire storage test host failed to start.", _startupFailure);
        }

        var gateEntered = false;
        try
        {
            await Gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            gateEntered = true;

            if (_blobsConnectionString is not null && _tablesConnectionString is not null)
            {
                return;
            }

            if (_startupFailure is not null)
            {
                throw new InvalidOperationException("Aspire storage test host failed to start.", _startupFailure);
            }

            var appHost = await DistributedApplicationTestingBuilder
                .CreateAsync<Projects.CatalogCore_AppHost>(
                    ["UseVolumes=false", "IncludeCompute=false"],
                    cancellationToken)
                .ConfigureAwait(false);

            DistributedApplication? app = await appHost.BuildAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await app.StartAsync(cancellationToken).ConfigureAwait(false);

                using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeoutSource.CancelAfter(StartupTimeout);

                await app.ResourceNotifications
                    .WaitForResourceHealthyAsync("blobs", timeoutSource.Token)
                    .ConfigureAwait(false);
                await app.ResourceNotifications
                    .WaitForResourceHealthyAsync("tables", timeoutSource.Token)
                    .ConfigureAwait(false);

                _blobsConnectionString = RequireConnectionString(
                    await app.GetConnectionStringAsync("blobs", timeoutSource.Token).ConfigureAwait(false),
                    "blobs");
                _tablesConnectionString = RequireConnectionString(
                    await app.GetConnectionStringAsync("tables", timeoutSource.Token).ConfigureAwait(false),
                    "tables");
                _app = app;
                app = null;
            }
            finally
            {
                if (app is not null)
                {
                    await app.DisposeAsync().ConfigureAwait(false);
                }
            }
        }
        catch (Exception ex)
        {
            if (ex is not OperationCanceledException)
            {
                _startupFailure = ex;
            }

            throw;
        }
        finally
        {
            if (gateEntered)
            {
                Gate.Release();
            }
        }
    }

    private static string RequireConnectionString(string? connectionString, string resourceName) =>
        string.IsNullOrEmpty(connectionString)
            ? throw new InvalidOperationException(
                $"Aspire test host did not return a connection string for resource '{resourceName}'.")
            : connectionString;

    public static string GetBlobsConnectionString() =>
        _blobsConnectionString
        ?? throw new InvalidOperationException("Call EnsureStartedAsync before reading blob storage connection information.");

    public static string GetTablesConnectionString() =>
        _tablesConnectionString
        ?? throw new InvalidOperationException("Call EnsureStartedAsync before reading table storage connection information.");
}
