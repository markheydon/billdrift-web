using CatalogCore.Api.History;

namespace CatalogCore.Api.Tests.History;

public sealed class RunHistoryEndpointsTests
{
    [Fact]
    public void RunHistoryEndpoints_type_exists()
    {
        Assert.NotNull(typeof(RunHistoryEndpoints));
    }
}
