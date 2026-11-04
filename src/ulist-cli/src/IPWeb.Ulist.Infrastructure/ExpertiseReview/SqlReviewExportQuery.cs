using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;
using Microsoft.Data.SqlClient;
public sealed record ReviewExportSnapshot(StoredReviewRun Run,IReadOnlyList<ReviewResultState> Results);
public sealed class SqlReviewExportQuery(string connectionString)
{
    public async Task<ReviewExportSnapshot> ReadAsync(StoredReviewRun run,CancellationToken ct=default)
    {
        var json=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        var rules=JsonSerializer.Deserialize<ReviewRules>(run.Snapshot.RulesJson,json)!;
        var frozen=run.Snapshot.Cases.ToDictionary(x=>x.Source.QcRptSeq);
        var ids=run.Results.ToDictionary(x=>x.ResultId,x=>x.QcRptSeq);var states=new List<ReviewResultState>();
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(ct);
        await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        await using var q=new SqlCommand("""
            SELECT RESULT_ID,QC_RPT_SEQ,MODEL_RESULT_JSON,ROW_VERSION,DECISION_STATUS,REMARK_STATUS,FINAL_CODES_JSON,OPTION_REMARKS_JSON,NEEDS_REVIEW
            FROM dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id ORDER BY QC_RPT_SEQ;
            """,c,tx);q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=run.RunId;
        await using(var r=await q.ExecuteReaderAsync(ct))while(await r.ReadAsync(ct))
        {
            var id=r.GetInt64(0);var qc=r.GetInt32(1);
            if(!ids.TryGetValue(id,out var expected)||expected!=qc)throw new InvalidDataException("ExpertiseReview.ExportSnapshotMismatch");
            var projection=r.IsDBNull(2)?new ReviewResultProjection(1,null,[],[]):JsonSerializer.Deserialize<ReviewResultProjection>(r.GetString(2),json)!;
            var state=SqlReviewResultStore.Calculate(id,projection,frozen[qc],settings,rules,(byte[])r.GetValue(3));
            if(r.GetString(4)!=(state.Classification?.Status??"pending")||r.GetString(5)!=(state.RemarkAggregate?.Status??"pending")
                ||r.GetString(6)!=ReviewPreparation.CanonicalJson(state.Classification?.Codes??[])
                ||r.GetString(7)!=ReviewPreparation.CanonicalJson(state.RemarkAggregate?.Items??[])||r.GetBoolean(8)!=state.NeedsReview)
                throw new InvalidDataException("ExpertiseReview.ExportSnapshotMismatch");
            states.Add(state);
        }
        if(states.Count!=ids.Count)throw new InvalidDataException("ExpertiseReview.ExportSnapshotMismatch");
        await tx.CommitAsync(ct);return new(run,states);
    }
}
