using Aspire.Hosting;
using Aspire.Hosting.Testing;

namespace BillDrift.Infrastructure.Tests.Storage;

/// <summary>
/// Starts the BillDrift AppHost once per test process so storage integration tests use the modelled Azurite resource.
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

        await Gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_blobsConnectionString is not null && _tablesConnectionString is not null)
            {
                return;
            }

            if (_startupFailure is not null)
            {
                throw new InvalidOperationException("Aspire storage test host failed to start.", _startupFailure);
            }

            var appHost = await DistributedApplicationTestingBuilder
                .CreateAsync<Projects.BillDrift_AppHost>(["UseVolumes=false"], cancellationToken)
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

                _blobsConnectionString = await app
                    .GetConnectionStringAsync("blobs", timeoutSource.Token)
                    .ConfigureAwait(false);
                _tablesConnectionString = await app
                    .GetConnectionStringAsync("tables", timeoutSource.Token)
                    .ConfigureAwait(false);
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
            _startupFailure = ex;
            throw;
        }
        finally
        {
            Gate.Release();
        }
    }

    public static string GetBlobsConnectionString() =>
        _blobsConnectionString
        ?? throw new InvalidOperationException("Call EnsureStartedAsync before reading blob storage connection information.");

    public static string GetTablesConnectionString() =>
        _tablesConnectionString
        ?? throw new InvalidOperationException("Call EnsureStartedAsync before reading table storage connection information.");
}
