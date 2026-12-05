using CatalogCore.Api.Approval;
using CatalogCore.Api.CatalogueReconciliation;
using CatalogCore.Api.Classification;
using CatalogCore.Api.History;
using CatalogCore.Api.Imports;
using CatalogCore.Api.Reconciliation;
using CatalogCore.Application.Approval;
using CatalogCore.Application.Classification;
using CatalogCore.Application.History;
using CatalogCore.Application.Reconciliation;
using CatalogCore.Infrastructure.Approval;
using CatalogCore.Infrastructure.CatalogueReconciliation;
using CatalogCore.Infrastructure.Classification;
using CatalogCore.Infrastructure.History;
using CatalogCore.Infrastructure.Import.Giacom;
using CatalogCore.Infrastructure.Import.Stripe;
using CatalogCore.Infrastructure.Ingestion;

var builder = WebApplication.CreateBuilder(args);

var useInMemoryStorage = builder.Environment.IsEnvironment("Testing");

builder.AddServiceDefaults();
if (!useInMemoryStorage)
{
    builder.AddAzureTableServiceClient("tables");
    builder.AddAzureBlobServiceClient("blobs");
}

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IOperatorContext>(sp => OperatorContextResolver.Resolve(
    sp.GetRequiredService<IHttpContextAccessor>().HttpContext,
    sp.GetRequiredService<IHostEnvironment>()));
builder.Services.AddGiacomBillingPdfIngestion();
builder.Services.AddGiacomSubscriptionManagementCsvIngestion();
builder.Services.AddGiacomRetailPricingCsvIngestion();
builder.Services.AddStripeBillingCsvIngestion();
builder.Services.AddIngestionStorage(useInMemoryStorage);
builder.Services.AddReconciliationEngine();
builder.Services.AddClassification();
builder.Services.AddClassificationStorage(useInMemoryStorage);
builder.Services.AddApproval();
builder.Services.AddApprovalStorage(useInMemoryStorage);
builder.Services.AddRunHistory();
builder.Services.AddRunHistoryStorage(useInMemoryStorage);
builder.Services.AddCatalogueReconciliation();
builder.Services.AddCatalogueReconciliationStorage(useInMemoryStorage);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => "CatalogCore API is running.");

app.MapDefaultEndpoints();
app.MapClassificationEndpoints();
app.MapApprovalEndpoints();
app.MapRunHistoryEndpoints();
app.MapSubscriptionManagementImportEndpoints();
app.MapRetailPricingImportEndpoints();
app.MapGiacomPdfImportEndpoints();
app.MapStripeCsvImportEndpoints();
app.MapReconciliationEndpoints();
app.MapCatalogueReconciliationEndpoints();

app.Run();

/// <summary>Marker type for WebApplicationFactory integration tests.</summary>
public partial class Program;
