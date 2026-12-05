using System.Net;
using CatalogCore.Api.Tests.Infrastructure;

namespace CatalogCore.Api.Tests.Imports;

public sealed class GiacomPdfImportEndpointsTests(CatalogCoreApiWebApplicationFactory factory) : IClassFixture<CatalogCoreApiWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_without_file_returns_bad_request()
    {
        var response = await _client.PostAsync("/api/imports/giacom-pdf", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_list_returns_ok_with_empty_array()
    {
        var response = await _client.GetAsync("/api/imports/giacom-pdf", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal("[]", body);
    }
}
