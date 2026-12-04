using System.Data;
using IPWeb.Ulist.Application.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonCommitReceipt(Guid? RunId,string RunKey,string ManifestHash,string ReportHash,
    int Total,int Imported,int Added,int Exceptions,bool AlreadyImported);
public sealed class SqlLegacyPythonImportCommitter(string root,string connectionString)
{
    public async Task<LegacyPythonCommitReceipt> CommitAsync(string manifestPath,string manifestHash,string reportHash,string actor,CancellationToken ct=default)
    {
        SqlReviewRunStore.ValidateActor(actor);
        var key=LegacyPythonImportSnapshots.RunKey(manifestHash);
        var evidence=await new LegacyPythonEvidenceReader(root).ReadAsync(manifestPath,manifestHash,ct);
        await using var c=new SqlConnection(connectionString);await c.OpenAsync(ct);
        await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,ct);
        try
        {
            await using(var gate=new SqlCommand("""
                DECLARE @result int;
                EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
                IF @result<0 THROW 51090,'ExpertiseReview.PrepareLockUnavailable',1;
                EXEC @result=sys.sp_getapplock @Resource=N'ulist:ai:prepare:persist',@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000;
                IF @result<0 THROW 51092,'ExpertiseReview.PersistenceLockUnavailable',1;
                """,c,tx))
            {
                gate.Parameters.Add("@resource",SqlDbType.NVarChar,255).Value="ulist:ai:prepare:"+key;
                await gate.ExecuteNonQueryAsync(ct);
            }
            var existing=await SqlLegacyPythonImportStore.ReadAsync(c,tx,key,ct);
            var keys=LegacyPythonImportReports.Keys(evidence);
            var targets=keys.Count==0?new LegacyPythonTargetSnapshot([],ReviewPreparation.Hash("[]"))
                :await SqlLegacyPythonTargetQuery.ReadAsync(c,tx,keys,ct);
            var report=LegacyPythonImportReports.Build(evidence,targets);
            if(report.ReportHash!=reportHash)throw new InvalidDataException("ExpertiseReview.LegacyReportChanged");
            var verified=await new LegacyPythonPackageReader(root).ReadAsync(manifestPath,manifestHash,ct);
            if(verified.ReportHash!=evidence.Package.ReportHash)throw new InvalidDataException("ExpertiseReview.LegacyEvidenceChanged");
            LegacyPythonImportSnapshot? snapshot=existing?.Snapshot;
            if(report.Eligible>0)
            {
                var candidate=LegacyPythonImportSnapshots.Freeze(evidence,targets,reportHash);
                snapshot=snapshot is null?candidate:LegacyPythonImportSnapshots.Append(snapshot,candidate);
            }
            var imported=snapshot?.Cases.Count??0;var added=imported-(existing?.Results.Count??0);
            var id=existing?.RunId;
            if(added>0)
            {
                snapshot=LegacyPythonImportSnapshots.RecordImport(snapshot!,actor,DateTimeOffset.UtcNow,reportHash,added);
                id??=Guid.NewGuid();
                await PersistAsync(c,tx,id.Value,snapshot,existing,actor,ct);
                var saved=await SqlLegacyPythonImportStore.ReadAsync(c,tx,key,ct)??throw new InvalidDataException("ExpertiseReview.LegacySnapshotCorrupt");
                if(saved.Snapshot.InputHash!=snapshot.InputHash||saved.Results.Count!=imported)throw new InvalidDataException("ExpertiseReview.LegacySnapshotCorrupt");
            }
            await SqlReviewRunStore.CommitAsync(tx,key,ct);
            return new(id,key,manifestHash,reportHash,report.Total,imported,added,report.Total-imported,existing is not null&&added==0);
        }
        catch(SqlException ex) when(ct.IsCancellationRequested)
        {throw new OperationCanceledException("ExpertiseReview.LegacyImportCancelled",ex,ct);}
    }
    private static async Task PersistAsync(SqlConnection c,SqlTransaction tx,Guid id,LegacyPythonImportSnapshot snapshot,
        StoredLegacyPythonImport? existing,string actor,CancellationToken ct)
    {
        await using var q=new SqlCommand("""
            IF @new=1
                INSERT dbo.QC_EXPERTISE_AI_RUN(RUN_ID,RUN_KEY,SCOPE_JSON,INPUT_HASH,RULES_HASH,RULES_SNAPSHOT,SETTINGS_JSON,STATUS,CREATED_BY,SCHEMA_VERSION)
                VALUES(@id,@key,@scope,@input,@rulesHash,@rules,@settings,@status,@actor,1);
            ELSE
                UPDATE dbo.QC_EXPERTISE_AI_RUN SET SCOPE_JSON=@scope,INPUT_HASH=@input,STATUS=@status
                WHERE RUN_ID=@id AND RUN_KEY=@key;
            INSERT dbo.QC_EXPERTISE_AI_RESULT(RUN_ID,QC_RPT_SEQ,INPUT_HASH,PREVIOUS_TEXT,CURRENT_TEXT,DECISION_STATUS,REMARK_STATUS,
                LOCAL_CHECK_JSON,MODEL_RESULT_JSON,FINAL_CODES_JSON,OPTION_REMARKS_JSON,NEEDS_REVIEW,UPDATED_AT)
            SELECT @id,qc,inputHash,previousText,currentText,decisionStatus,remarkStatus,localJson,modelJson,finalCodesJson,optionRemarksJson,needsReview,SYSDATETIMEOFFSET()
            FROM OPENJSON(@cases) WITH(qc int '$.qcRptSeq',inputHash char(64) '$.inputHash',previousText nvarchar(max) '$.previousText',currentText nvarchar(max) '$.currentText',
                decisionStatus varchar(24) '$.decisionStatus',remarkStatus varchar(24) '$.remarkStatus',localJson nvarchar(max) '$.localJson',modelJson nvarchar(max) '$.modelJson',
                finalCodesJson nvarchar(max) '$.finalCodesJson',optionRemarksJson nvarchar(max) '$.optionRemarksJson',needsReview bit '$.needsReview');
            """,c,tx){CommandTimeout=120};
        var previous=(existing?.Snapshot.Cases??[]).Select(x=>x.CaseId).ToHashSet(StringComparer.Ordinal);
        q.Parameters.Add("@id",SqlDbType.UniqueIdentifier).Value=id;
        q.Parameters.Add("@new",SqlDbType.Bit).Value=existing is null;
        q.Parameters.Add("@key",SqlDbType.Char,64).Value=snapshot.RunKey;
        q.Parameters.Add("@input",SqlDbType.Char,64).Value=snapshot.InputHash;
        q.Parameters.Add("@rulesHash",SqlDbType.Char,64).Value=snapshot.RulesHash;
        q.Parameters.Add("@actor",SqlDbType.NVarChar,12).Value=actor;
        q.Parameters.Add("@status",SqlDbType.VarChar,24).Value=snapshot.Status;
        foreach(var pair in new[]{("@scope",snapshot.ScopeJson),("@rules",snapshot.RulesJson),("@settings",snapshot.SettingsJson),
            ("@cases",ReviewPreparation.CanonicalJson(snapshot.Cases.Where(x=>!previous.Contains(x.CaseId))))})
            q.Parameters.Add(pair.Item1,SqlDbType.NVarChar,-1).Value=pair.Item2;
        await q.ExecuteNonQueryAsync(ct);
    }
}
