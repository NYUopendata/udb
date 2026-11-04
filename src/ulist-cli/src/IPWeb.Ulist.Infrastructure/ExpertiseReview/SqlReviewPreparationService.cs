using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;

namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewPreparationService(string connectionString) : IReviewPreparationService
{
    public async Task<StoredReviewRun> PrepareAsync(ReviewScope scope, ReviewSettings settings, ReviewRules rules,
        string actor, CancellationToken cancellationToken = default)
    {
        ReviewPreparation.ValidateInputs(scope,settings,rules);
        if(settings.ProtocolVersion!=2)throw new ArgumentException("ExpertiseReview.ProtocolUnsupported");
        SqlReviewRunStore.ValidateActor(actor);
        scope=scope with {BatchIds=scope.BatchIds.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray()};
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(cancellationToken);
        await using var t=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,cancellationToken);
        StoredReviewRun saved;
        try
        {
            var snapshot=await SqlReviewCaseQuery.ReadAsync(c,t,scope,settings,rules,cancellationToken);
            saved=await SqlReviewRunStore.SaveInTransactionAsync(c,t,snapshot,actor,cancellationToken);
        }
        catch(SqlException ex) when(cancellationToken.IsCancellationRequested)
        { throw new OperationCanceledException("ExpertiseReview.PrepareCancelled",ex,cancellationToken); }
        await SqlReviewRunStore.CommitAsync(t,saved.Snapshot.RunKey,cancellationToken);
        return saved;
    }
}
