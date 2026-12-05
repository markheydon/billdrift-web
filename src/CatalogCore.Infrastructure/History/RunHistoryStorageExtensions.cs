using Microsoft.Extensions.DependencyInjection;

namespace CatalogCore.Infrastructure.History;

/// <summary>Registers Azure run history storage implementations.</summary>
public static class RunHistoryStorageExtensions
{
    /// <summary>Adds Azure table and blob stores for run history.</summary>
    public static IServiceCollection AddRunHistoryStorage(this IServiceCollection services, bool useInMemory = false)
    {
        services.Configure<RunHistoryStorageOptions>(_ => { });

        if (useInMemory)
        {
            services.AddScoped<Application.History.IRunHistoryStore, InMemoryRunHistoryStore>();
            services.AddScoped<Application.History.IRunBlobArchiveStore, InMemoryRunHistoryStore>();
        }
        else
        {
            services.AddScoped<Application.History.IRunHistoryStore, AzureTableRunHistoryStore>();
            services.AddScoped<Application.History.IRunBlobArchiveStore, AzureBlobRunArchiveStore>();
        }

        return services;
    }
}
