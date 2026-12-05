using CatalogCore.Application.Classification;
using CatalogCore.Application.Reconciliation.ExceptionSurfacing.Phases;
using CatalogCore.Domain.Reconciliation;

namespace CatalogCore.Application.Reconciliation.ExceptionSurfacing;

/// <summary>
/// Transforms a completed <see cref="ReconciliationRun"/> into a UI-ready exception view model.
/// </summary>
public sealed class ExceptionSurfacingService
{
    private readonly CollectPhase _collect = new();
    private readonly SuppressPhase _suppress = new();
    private readonly ConsolidatePhase _consolidate = new();
    private readonly FinalizePhase _finalize = new();

    /// <summary>
    /// Surfaces operator-facing exceptions from a reconciliation run through collect → suppress → consolidate → finalize.
    /// </summary>
    /// <param name="run">Completed reconciliation run (immutable).</param>
    /// <param name="options">Optional scope flags for derived detection; defaults applied when null.</param>
    /// <returns>Deterministic view model except for <see cref="ReconciliationExceptionViewModel.GeneratedAt"/>.</returns>
    public ReconciliationExceptionViewModel Surface(ReconciliationRun run, ReconciliationOptions? options = null) =>
        Surface(run, options, classifications: null);

    /// <summary>
    /// Surfaces operator-facing exceptions with optional classification context for SR-6 suppression.
    /// </summary>
    public ReconciliationExceptionViewModel Surface(
        ReconciliationRun run,
        ReconciliationOptions? options,
        ClassificationContext? classifications)
    {
        ArgumentNullException.ThrowIfNull(run);

        var context = new SurfacingContext(run, options, classifications);
        _collect.Execute(context);
        _suppress.Execute(context);
        _consolidate.Execute(context);
        return _finalize.Execute(context);
    }
}
