var builder = DistributedApplication.CreateBuilder(args);

var storage = builder.AddAzureStorage("storage")
    .RunAsEmulator(azurite =>
    {
        if (!bool.TryParse(builder.Configuration["UseVolumes"], out var useVolumes))
        {
            useVolumes = true;
        }

        if (useVolumes)
        {
            azurite.WithLifetime(ContainerLifetime.Persistent);
            azurite.WithDataVolume();
        }
    });

var blobs = storage.AddBlobs("blobs");
var tables = storage.AddTables("tables");

storage.AddBlobContainer("ingestion-uploads");
storage.AddBlobContainer("reconciliation-runs");
storage.AddBlobContainer("approved-changesets");
storage.AddBlobContainer("catalogue-reconciliation-runs");
storage.AddBlobContainer("classification-config");

if (!bool.TryParse(builder.Configuration["IncludeCompute"], out var includeCompute))
{
    includeCompute = true;
}

if (includeCompute)
{
#pragma warning disable ASPIREDOTNETPROJECT001
    var api = builder.AddDotnetProject("api", "../CatalogCore.Api/CatalogCore.Api.csproj")
        .WithHttpHealthCheck("/health")
        .WithReference(tables)
        .WithReference(blobs)
        .WaitFor(tables)
        .WaitFor(blobs);

    builder.AddDotnetProject("webfrontend", "../CatalogCore.Web/CatalogCore.Web.csproj")
        .WithExternalHttpEndpoints()
        .WithHttpHealthCheck("/health")
        .WithReference(api)
        .WaitFor(api);
#pragma warning restore ASPIREDOTNETPROJECT001
}

builder.Build().Run();
