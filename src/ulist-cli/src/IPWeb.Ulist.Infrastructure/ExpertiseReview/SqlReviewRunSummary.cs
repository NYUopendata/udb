using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record ReviewRunSummary(Guid RunId,string RunKey,string Status,ReviewSettings Settings,int Cases,int CompletedCases,
    int DecisionJobs,int RemarkJobs,int SuccessfulJobs,int Attempts,int UnknownCostAttempts,IReadOnlyDictionary<string,decimal> KnownCosts);
public sealed class SqlReviewRunSummary(string connectionString)
{
    public async Task<ReviewRunSummary> ReadAsync(StoredReviewRun run,CancellationToken ct=default)
    {
        var settings=ReviewPreparation.ParseSettings(run.Snapshot.SettingsJson);
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(ct);
        await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        await using var q=new SqlCommand("""
            SELECT STATUS FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_ID=@id;
            SELECT DECISION_STATUS,REMARK_STATUS,FINAL_CODES_JSON,OPTION_REMARKS_JSON
                FROM dbo.QC_EXPERTISE_AI_RESULT WHERE RUN_ID=@id;
            SELECT a.ESTIMATED_COST,a.CURRENCY FROM dbo.QC_EXPERTISE_AI_ATTEMPT a
                JOIN dbo.QC_EXPERTISE_AI_RESULT r ON r.RESULT_ID=a.RESULT_ID WHERE r.RUN_ID=@id;
            """,c,tx);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=run.RunId;
        string status;var cases=0;var completed=0;var remarks=0;var successful=0;var attempts=0;var unknown=0;
        var costs=new SortedDictionary<string,decimal>(StringComparer.Ordinal);
        await using(var reader=await q.ExecuteReaderAsync(ct))
        {
            if(!await reader.ReadAsync(ct))throw new ArgumentException("ExpertiseReview.RunUnavailable");status=reader.GetString(0);
            await reader.NextResultAsync(ct);
            while(await reader.ReadAsync(ct))
            {
                cases++;if(reader.GetString(0)!="ok")continue;successful++;
                if(reader.GetString(1)=="ok")completed++;
                using var codes=JsonDocument.Parse(reader.GetString(2));
                if(settings.Remarks.Method=="single"&&codes.RootElement.GetArrayLength()!=1)continue;
                remarks+=codes.RootElement.GetArrayLength();
                using var items=JsonDocument.Parse(reader.GetString(3));
                successful+=items.RootElement.EnumerateArray().Count(x=>x.GetProperty("result").GetProperty("status").GetString()=="ok");
            }
            await reader.NextResultAsync(ct);
            while(await reader.ReadAsync(ct))
            {
                attempts++;if(reader.IsDBNull(0)||reader.IsDBNull(1)){unknown++;continue;}
                var currency=reader.GetString(1);costs[currency]=costs.GetValueOrDefault(currency)+reader.GetDecimal(0);
            }
        }
        await tx.CommitAsync(ct);
        return new(run.RunId,run.Snapshot.RunKey,status,settings,cases,completed,cases,remarks,successful,attempts,unknown,costs);
    }
}
