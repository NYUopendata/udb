using System.Data;
using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record StoredLegacyPythonImport(Guid RunId,LegacyPythonImportSnapshot Snapshot,IReadOnlyList<StoredReviewCase> Results);
public sealed partial class SqlLegacyPythonImportStore(string connectionString)
{
    public async Task<StoredLegacyPythonImport?> FindByKeyAsync(string runKey,CancellationToken ct=default)
    {
        if(runKey.Length!=64||runKey.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new ArgumentException("ExpertiseReview.RunKeyInvalid");
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(ct);
        await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
        var loaded=await ReadAsync(c,tx,runKey,ct);await tx.CommitAsync(ct);return loaded;
    }
    internal static async Task<StoredLegacyPythonImport?> ReadAsync(SqlConnection c,SqlTransaction tx,string runKey,CancellationToken ct)
    {
        await using var q=new SqlCommand("""
            SELECT RUN_ID,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,SCHEMA_VERSION,
                   JSON_VALUE(SCOPE_JSON,'$.origin')
            FROM dbo.QC_EXPERTISE_AI_RUN WHERE RUN_KEY=@key;
            SELECT r.RESULT_ID,r.QC_RPT_SEQ,r.INPUT_HASH,r.PREVIOUS_TEXT,r.CURRENT_TEXT,r.DECISION_STATUS,r.REMARK_STATUS,
                   r.LOCAL_CHECK_JSON,r.MODEL_RESULT_JSON,r.FINAL_CODES_JSON,r.OPTION_REMARKS_JSON,r.NEEDS_REVIEW,r.ROW_VERSION
            FROM dbo.QC_EXPERTISE_AI_RESULT r JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID
            WHERE n.RUN_KEY=@key ORDER BY r.QC_RPT_SEQ;
            """,c,tx);
        q.Parameters.Add("@key",SqlDbType.Char,64).Value=runKey;
        await using var reader=await q.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct)||reader.IsDBNull(8)||reader.GetString(8)!=LegacyPythonImportSnapshots.Origin)return null;
        if(reader.GetInt32(7)!=1)throw Corrupt();
        var id=reader.GetGuid(0);var scope=reader.GetString(1);var input=reader.GetString(2);var rulesHash=reader.GetString(3);
        var rules=reader.GetString(4);var settings=reader.GetString(5);var status=reader.GetString(6);
        var cases=new List<LegacyPythonFrozenResult>();var results=new List<StoredReviewCase>();
        await reader.NextResultAsync(ct);
        try
        {
            while(await reader.ReadAsync(ct))
            {
                if(reader.IsDBNull(8))throw Corrupt();
                var local=reader.GetString(7);using var doc=JsonDocument.Parse(local);
                var caseId=doc.RootElement.GetProperty("caseId").GetString()??throw Corrupt();
                cases.Add(new(caseId,reader.GetInt32(1),reader.GetString(2),reader.GetString(3),reader.GetString(4),
                    reader.GetString(5),reader.GetString(6),local,reader.GetString(8),reader.GetString(9),reader.GetString(10),reader.GetBoolean(11)));
                results.Add(new(reader.GetInt64(0),reader.GetInt32(1),reader.GetString(5),reader.GetString(6),(byte[])reader.GetValue(12)));
            }
            var snapshot=new LegacyPythonImportSnapshot(runKey,input,rulesHash,scope,rules,settings,status,cases.AsReadOnly());
            LegacyPythonImportSnapshots.Decode(snapshot);return new(id,snapshot,results.AsReadOnly());
        }
        catch(Exception ex) when(ex is JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException)
        {throw Corrupt();}
    }
    private static InvalidDataException Corrupt()=>new("ExpertiseReview.LegacySnapshotCorrupt");
}
