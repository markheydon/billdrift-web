using CatalogCore.Web.Components;
using Microsoft.FluentUI.AspNetCore.Components;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddFluentUIComponents();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddOutputCache();

builder.Services.AddHttpClient<CatalogCore.Web.Services.IApprovalApiClient, CatalogCore.Web.Services.ApprovalApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

builder.Services.AddHttpClient<CatalogCore.Web.Services.IRunHistoryApiClient, CatalogCore.Web.Services.RunHistoryApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

builder.Services.AddHttpClient<CatalogCore.Web.Services.IIngestionApiClient, CatalogCore.Web.Services.IngestionApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

builder.Services.AddHttpClient<CatalogCore.Web.Services.IReconciliationApiClient, CatalogCore.Web.Services.ReconciliationApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

builder.Services.AddHttpClient<CatalogCore.Web.Services.IClassificationApiClient, CatalogCore.Web.Services.ClassificationApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

builder.Services.AddHttpClient<CatalogCore.Web.Services.ICatalogueReconciliationApiClient, CatalogCore.Web.Services.CatalogueReconciliationApiClient>(client =>
{
    client.BaseAddress = new Uri("https+http://api");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseOutputCache();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapDefaultEndpoints();

app.Run();
