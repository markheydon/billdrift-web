using System.Net;
using System.Net.Http.Json;
using CatalogCore.Api.Tests.Infrastructure;

namespace CatalogCore.Api.Tests.Reconciliation;

public sealed class ReconciliationEndpointsTests(CatalogCoreApiWebApplicationFactory factory) : IClassFixture<CatalogCoreApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_runs_with_empty_body_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/reconciliation/runs",
            new { },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_runs_with_unknown_ingestion_id_returns_bad_request()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/reconciliation/runs",
            new
            {
                billingPeriod = new { start = "2026-01-01", end = "2026-01-31" },
                stripeBillingIngestionId = Guid.NewGuid()
            },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_unknown_run_returns_not_found()
    {
        var runId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/reconciliation/runs/{runId}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
