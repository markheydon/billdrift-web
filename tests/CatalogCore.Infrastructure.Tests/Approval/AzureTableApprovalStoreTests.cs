using CatalogCore.Domain.Approval;
using CatalogCore.Domain.Common;
using CatalogCore.Domain.Reconciliation;
using CatalogCore.Infrastructure.Approval;
using CatalogCore.Infrastructure.Tests.Storage;
using Microsoft.Extensions.Options;

namespace CatalogCore.Infrastructure.Tests.Approval;

public sealed class AzureTableApprovalStoreTests
{
    [Fact]
    [Trait("Category", AzureStorageTestSupport.IntegrationTrait)]
    public async Task Decision_round_trip_against_azurite_when_available()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await AzureStorageTestSupport.EnsureAvailableOrSkipAsync(cancellationToken);
        var client = AzureStorageTestSupport.CreateTableServiceClient(AzureStorageTestSupport.GetTablesConnectionString());
        var store = new AzureTableApprovalStore(
            client,
            Options.Create(new ApprovalStorageOptions { TableName = $"approvaltest{Guid.NewGuid():N}" }));

        var runId = RunId.New();
        var proposal = CreateProposal(runId);
        await store.UpsertProposalAsync(proposal, cancellationToken);

        var decision = new ApprovalDecision(
            proposal.Id,
            runId,
            ApprovalDecisionState.Pending,
            ApprovalDecisionState.Approved,
            "operator",
            DateTimeOffset.UtcNow,
            null,
            false);

        await store.AppendDecisionAsync(decision, cancellationToken);

        var loaded = await store.GetProposalAsync(runId, proposal.Id, cancellationToken);
        Assert.NotNull(loaded);
    }

    private static ApprovalProposal CreateProposal(RunId runId) =>
        new(
            ApprovalProposalId.New(),
            runId,
            ProposedChangeId.New(),
            IdempotencyKey.Create(runId, MismatchId.New(), ProposedActionType.UpdateQuantity),
            MismatchId.New(),
            ApprovalProposalCategory.Subscription,
            ProposedActionType.UpdateQuantity,
            ApprovalDecisionState.Pending,
            ApprovalEligibility.Eligible,
            null,
            MexId.Create("MEX-001"),
            "Product",
            null,
            new Dictionary<string, string>(),
            new Dictionary<string, string> { ["quantity"] = "10" },
            100,
            [],
            null,
            DateTimeOffset.UtcNow,
            null,
            false,
            null,
            DateTimeOffset.UtcNow);
}
