using CatalogCore.Application.Approval;
using CatalogCore.Application.Classification;
using CatalogCore.Application.Reconciliation;
using CatalogCore.Application.Reconciliation.ExceptionSurfacing;
using CatalogCore.Application.Tests.Reconciliation;
using CatalogCore.Domain.Classification;

namespace CatalogCore.Application.Tests.Approval;

public static class ApprovalTestFixtureBuilder
{
    public static (Domain.Reconciliation.ReconciliationRun Run, ReconciliationExceptionViewModel Exceptions) Build(string reconciliationFixture)
    {
        var engine = new ReconciliationEngine(new Mapping.ProductMappingResolver());
        var run = engine.Execute(new ReconciliationRequest(
            null,
            ReconciliationTestDataBuilder.DefaultScope,
            ReconciliationInputsFixtureLoader.Load(reconciliationFixture)));

        var surfacing = new ExceptionSurfacingService();
        var exceptions = surfacing.Surface(run, null, new ClassificationContext(new Dictionary<string, ItemClassification>(), DateTimeOffset.UtcNow));
        return (run, exceptions);
    }

    public static ApprovalService CreateService(InMemoryApprovalStore? store = null)
    {
        store ??= new InMemoryApprovalStore();
        var evaluator = new ApprovalEligibilityEvaluator();
        var ingestion = new ApprovalIngestionService(evaluator);
        var builder = new ApprovedChangesetBuilder();
        var exporter = new PassThroughApprovedChangesetExporter();
        var operatorContext = new OperatorContext("test-operator");

        return new ApprovalService(store, ingestion, builder, exporter, operatorContext);
    }
}
