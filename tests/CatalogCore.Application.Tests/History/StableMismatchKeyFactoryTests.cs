using CatalogCore.Application.History;
using CatalogCore.Domain.Common;
using CatalogCore.Domain.Reconciliation;

namespace CatalogCore.Application.Tests.History;

public sealed class StableMismatchKeyFactoryTests
{
    private readonly StableMismatchKeyFactory _factory = new();

    [Fact]
    public void Create_is_deterministic_for_identical_mismatches()
    {
        var mismatch = CreateMismatch();
        var key1 = _factory.Create(mismatch);
        var key2 = _factory.Create(mismatch);

        Assert.Equal(key2, key1);
    }

    [Fact]
    public void Create_differs_for_different_customers()
    {
        var key1 = _factory.Create(CreateMismatch("MEX001"));
        var key2 = _factory.Create(CreateMismatch("MEX002"));

        Assert.NotEqual(key2, key1);
    }

    private static Mismatch CreateMismatch(string mexId = "MEX001") =>
        new(
            MismatchId.New(),
            MismatchType.QuantityMismatch,
            MismatchSeverity.Warning,
            CustomerIdentity.Create(MexId.Create(mexId)),
            null,
            new MismatchEntityRefs(),
            "5",
            "3",
            "Quantity mismatch");
}
