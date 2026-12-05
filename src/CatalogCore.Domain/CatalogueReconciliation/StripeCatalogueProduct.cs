using CatalogCore.Domain.Common;

namespace CatalogCore.Domain.CatalogueReconciliation;

/// <summary>Normalized Stripe product snapshot for catalogue reconciliation.</summary>
public sealed record StripeCatalogueProduct(
    StripeProductId ProductId,
    string Name,
    OfferId? OfferId,
    SkuId? SkuId,
    bool IsActive,
    IReadOnlyDictionary<string, string> Metadata);
