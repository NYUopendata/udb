using System.Data;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using Microsoft.Data.SqlClient;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class SqlReviewResultStore : IReviewResultStore
{
    private readonly SqlReviewRunLease lease;
    private readonly ReviewArtifactStore artifacts;
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    private static readonly ReviewResultProjection Empty=new(1,null,[],[]);
    private sealed record Context(FrozenReviewCase Frozen,ReviewSettings Settings,ReviewRules Rules,ReviewResultState State);
    public SqlReviewResultStore(IReviewRunLease lease,ReviewArtifactStore artifacts)
    {
        this.lease=lease as SqlReviewRunLease??throw new ArgumentException("ExpertiseReview.SqlLeaseRequired");this.artifacts=artifacts;
    }
    private static ReviewAttemptConflictException Error(string code)=>new(code);
    private static string Canonical<T>(T value)=>ReviewPreparation.CanonicalJson(value);
    private static string Job(ReviewStage stage,string code)=>stage+":"+code;
    private static void ValidateShape(long id,ReviewResultProjection p)
    {
        if(id<1 || p.SchemaVersion!=1 || p.Remarks is null || p.Sources is null
            || p.Remarks.Any(x=>x is null || x.Result is null || string.IsNullOrWhiteSpace(x.Code))
            || p.Remarks.Select(x=>x.Code).Distinct(StringComparer.Ordinal).Count()!=p.Remarks.Count
            || p.Sources.Any(x=>x is null || x.Attempt is null || x.Attempt.Job is null || x.ResponseArtifact is null
                || x.Attempt.Job.ResultId!=id || x.Attempt.Number<1 || !Enum.IsDefined(x.Attempt.Job.Stage))
            || p.Sources.Select(x=>Job(x.Attempt.Job.Stage,x.Attempt.Job.OptionCode)).Distinct(StringComparer.Ordinal).Count()!=p.Sources.Count)
            throw Error("ResultProjectionInvalid");
        var jobs=p.Remarks.Select(x=>Job(ReviewStage.Remarks,x.Code)).ToHashSet(StringComparer.Ordinal);
        if(p.Model is not null)jobs.Add(Job(ReviewStage.Decision,""));
        if(!jobs.SetEquals(p.Sources.Select(x=>Job(x.Attempt.Job.Stage,x.Attempt.Job.OptionCode))))throw Error("ResultProjectionInvalid");
    }
    internal static ReviewResultState Calculate(long id,ReviewResultProjection p,FrozenReviewCase frozen,ReviewSettings settings,ReviewRules rules,byte[] version)
    {
        ValidateShape(id,p);
        if(p.Model is null)
        {
            if(p.Remarks.Count!=0)throw Error("ResultProjectionInvalid");
            return new(id,p,null,null,true,version);
        }
        var model=p.Model;
        if(model.Status is not ("ok" or "error" or "refusal") || model.Codes is null || model.Probabilities is null || model.Note is null
            || model.LengthCheck is not null || model.ModelResult is not null || model.ClassificationSource is not null || model.CodeSources is not null
            || model.Codes.Count!=model.Codes.Distinct(StringComparer.Ordinal).Count()
            || model.Codes.Any(c=>c=="K" || (c!="REVIEW" && !rules.Options.ContainsKey(c)))
            || (model.Status=="ok" && model.Codes.Count==0) || (model.Codes.Contains("A") && model.Codes.Count!=1)
            || model.Probabilities.Any(x=>!double.IsFinite(x.Value) || x.Value<0 || x.Value>1)
            || (model.Probability is double probability && (!double.IsFinite(probability) || probability<0 || probability>1))
            || (model.Confidence is double confidence && (!double.IsFinite(confidence) || confidence<0 || confidence>1)))throw Error("ResultProjectionInvalid");
        var final=ExpertiseReviewRules.MergeLength(model,frozen.Source.CurrentText);
        RemarkAggregate aggregate;
        if(final.Status!="ok" || (settings.Remarks.Method=="single" && final.Codes.Count!=1))
        {
            if(p.Remarks.Count!=0)throw Error("ResultProjectionInvalid");
            aggregate=new(frozen.CaseId,final.Status=="refusal"?"refusal":"error",[],final.Status=="ok"?"single備註方法不接受多分類":"分類未成功",null,true,[],"","",0,"");
        }
        else
        {
            var allowed=rules.Options.Keys.Append("K").ToHashSet(StringComparer.Ordinal);
            var jobs=ExpertiseRemarkRules.Plan(settings.Remarks.Method,frozen.CaseId,final,allowed);
            var results=new Dictionary<string,RemarkResult>(StringComparer.Ordinal);
            foreach(var item in p.Remarks)
            {
                var job=jobs.SingleOrDefault(x=>x.Code==item.Code)??throw Error("ResultProjectionInvalid");
                var r=item.Result;
                if(r.Status is not ("ok" or "error" or "refusal") || r.Note is null || r.Evidence is null
                    || !double.IsFinite(r.ElapsedSeconds) || r.ElapsedSeconds<0)throw Error("ResultProjectionInvalid");
                try
                {
                    // AI JSON retains Unicode code points; nvarchar(200) applies only to manual comments.
                    if(r.Note.EnumerateRunes().Count()>200)throw Error("ResultProjectionInvalid");
                    if(r.Status=="ok")
                    {
                        if(r.CategorySupported is not bool supported)throw Error("ResultProjectionInvalid");
                        ExpertiseRemarkRules.Validate(item.Code,frozen.ApiInput.PreviousExpertise,frozen.ApiInput.CurrentExpertise,r.Note,supported,r.NeedsReview,r.Evidence);
                    }
                }
                catch(ArgumentException){throw Error("ResultProjectionInvalid");}
                results.Add(job.JobId,r);
            }
            aggregate=ExpertiseRemarkRules.Aggregate(frozen.CaseId,jobs,results);
        }
        return new(id,p,final,aggregate,final.Status!="ok" || final.NeedsReview || aggregate.Status!="ok" || aggregate.NeedsReview,version);
    }
    public async Task<ReviewResultState?> GetAsync(long resultId,CancellationToken ct=default)
    {
        if(resultId<1)throw Error("ResultProjectionInvalid");
        var context=await lease.UseSessionAsync((c,t)=>Read(c,null,resultId,t),ct);return context?.State;
    }
    public async Task<ReviewResultState> ProjectAsync(long resultId,ReviewResultProjection projection,byte[] expectedRowVersion,CancellationToken ct=default)
    {
        ValidateShape(resultId,projection);
        // Own a stable snapshot rather than retaining mutable lists supplied by the caller.
        projection=JsonSerializer.Deserialize<ReviewResultProjection>(Canonical(projection),Json)??throw Error("ResultProjectionInvalid");
        var receipts=new Dictionary<string,ReviewResponseReceipt>(StringComparer.Ordinal);
        foreach(var source in projection.Sources)
        {
            var response=await artifacts.ReadJsonAsync<ReviewResponseReceipt>(source.ResponseArtifact,ct);
            if(response.SchemaVersion!=1 || response.RunId!=lease.RunId || response.Attempt!=source.Attempt || response.Body is null)throw Error("ResultResponseMismatch");
            receipts.Add(Job(source.Attempt.Job.Stage,source.Attempt.Job.OptionCode),response);
        }
        return await lease.UseSessionAsync(async(c,t)=>
        {
            await using var tx=(SqlTransaction)await c.BeginTransactionAsync(IsolationLevel.Serializable,t);
            await using(var gate=new SqlCommand("SELECT RUN_ID FROM dbo.QC_EXPERTISE_AI_RUN WITH(UPDLOCK,HOLDLOCK) WHERE RUN_ID=@run AND SCHEMA_VERSION=1",c,tx))
            {
                gate.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                if(await gate.ExecuteScalarAsync(t) is null)throw Error("ResultRunUnavailable");
            }
            var context=await Read(c,tx,resultId,t)??throw Error("ResultNotFound");
            var state=Calculate(resultId,projection,context.Frozen,context.Settings,context.Rules,context.State.RowVersion);
            foreach(var source in projection.Sources)
            {
                var job=source.Attempt.Job;var response=receipts[Job(job.Stage,job.OptionCode)];
                await using var q=new SqlCommand("""
                    SELECT STATUS,REQUEST_HASH,RESPONSE_ARTIFACT_PATH,RESPONSE_ARTIFACT_SHA256
                    FROM dbo.QC_EXPERTISE_AI_ATTEMPT WITH(UPDLOCK,HOLDLOCK)
                    WHERE RESULT_ID=@id AND STAGE=@stage AND OPTION_CODE COLLATE Latin1_General_100_BIN2=@option AND ATTEMPT_NO=@number;
                    """,c,tx);
                q.Parameters.Add("@id",SqlDbType.BigInt).Value=resultId;q.Parameters.Add("@stage",SqlDbType.VarChar,16).Value=job.Stage.ToString();
                q.Parameters.Add("@option",SqlDbType.NVarChar,12).Value=job.OptionCode;q.Parameters.Add("@number",SqlDbType.Int).Value=source.Attempt.Number;
                await using var reader=await q.ExecuteReaderAsync(t);
                if(!await reader.ReadAsync(t))throw Error("ResultAttemptMissing");
                if(reader.GetString(1)!=response.RequestHash || reader.IsDBNull(2) || reader.IsDBNull(3)
                    || reader.GetString(2)!=source.ResponseArtifact.Path || reader.GetString(3)!=source.ResponseArtifact.Sha256)throw Error("ResultResponseMismatch");
                var parsedStatus=job.Stage==ReviewStage.Decision?projection.Model!.Status:projection.Remarks.Single(x=>x.Code==job.OptionCode).Result.Status;
                var attemptStatus=reader.GetString(0);
                if(!(parsedStatus switch{"ok"=>attemptStatus=="Succeeded","refusal"=>attemptStatus=="Refused",
                    "error"=>attemptStatus is "RetryableFailure" or "FatalFailure" or "InvalidResponse",_=>false}))throw Error("ResultAttemptStatusMismatch");
            }
            if(Canonical(context.State.Projection)==Canonical(projection))return context.State;
            if(expectedRowVersion is not {Length:8} || !context.State.RowVersion.AsSpan().SequenceEqual(expectedRowVersion))throw Error("ResultVersionConflict");
            PreserveJobs(context.State.Projection,projection);
            await using(var q=new SqlCommand("""
                UPDATE dbo.QC_EXPERTISE_AI_RESULT SET MODEL_RESULT_JSON=@model,FINAL_CODES_JSON=@codes,OPTION_REMARKS_JSON=@remarks,
                    DECISION_STATUS=@decisionStatus,REMARK_STATUS=@remarkStatus,NEEDS_REVIEW=@review,UPDATED_AT=SYSDATETIMEOFFSET()
                WHERE RESULT_ID=@id AND RUN_ID=@run AND ROW_VERSION=@version;
                """,c,tx))
            {
                q.Parameters.Add("@id",SqlDbType.BigInt).Value=resultId;q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;
                q.Parameters.Add("@version",SqlDbType.Binary,8).Value=context.State.RowVersion;
                q.Parameters.Add("@model",SqlDbType.NVarChar,-1).Value=Canonical(projection);
                q.Parameters.Add("@codes",SqlDbType.NVarChar,-1).Value=Canonical(state.Classification?.Codes??[]);
                q.Parameters.Add("@remarks",SqlDbType.NVarChar,-1).Value=Canonical(state.RemarkAggregate?.Items??[]);
                q.Parameters.Add("@decisionStatus",SqlDbType.VarChar,24).Value=state.Classification?.Status??"pending";
                q.Parameters.Add("@remarkStatus",SqlDbType.VarChar,24).Value=state.RemarkAggregate?.Status??"pending";
                q.Parameters.Add("@review",SqlDbType.Bit).Value=state.NeedsReview;
                if(await q.ExecuteNonQueryAsync(t)!=1)throw Error("ResultVersionConflict");
            }
            var updated=(await Read(c,tx,resultId,t))!.State;
            t.ThrowIfCancellationRequested();lease.EnsureEligible();
            try{await tx.CommitAsync(t);}catch(Exception ex){throw new ReviewResultCommitUnknownException(lease.RunId,resultId,ex);}
            return updated;
        },ct);
    }
    private static void PreserveJobs(ReviewResultProjection old,ReviewResultProjection next)
    {
        var nextSources=next.Sources.ToDictionary(x=>Job(x.Attempt.Job.Stage,x.Attempt.Job.OptionCode),StringComparer.Ordinal);
        foreach(var source in old.Sources)
        {
            var job=Job(source.Attempt.Job.Stage,source.Attempt.Job.OptionCode);
            if(!nextSources.TryGetValue(job,out var replacement))throw Error("ResultJobMissing");
            var isDecision=source.Attempt.Job.Stage==ReviewStage.Decision;
            var oldRemark=isDecision?null:old.Remarks.Single(x=>x.Code==source.Attempt.Job.OptionCode).Result;
            if((isDecision?old.Model!.Status:oldRemark!.Status)!="ok")continue;
            var unchanged=isDecision?Canonical(old.Model)==Canonical(next.Model):Canonical(oldRemark)==Canonical(next.Remarks.Single(x=>x.Code==source.Attempt.Job.OptionCode).Result);
            if(source!=replacement || !unchanged)throw Error("ResultSuccessfulJobImmutable");
        }
    }
    private async Task<Context?> Read(SqlConnection c,SqlTransaction? tx,long id,CancellationToken ct)
    {
        await using var q=new SqlCommand("""
            SELECT r.LOCAL_CHECK_JSON,n.SETTINGS_JSON,n.RULES_SNAPSHOT,r.MODEL_RESULT_JSON,r.ROW_VERSION,
                r.DECISION_STATUS,r.REMARK_STATUS,r.FINAL_CODES_JSON,r.OPTION_REMARKS_JSON,r.NEEDS_REVIEW,
                r.INPUT_HASH,r.PREVIOUS_TEXT,r.CURRENT_TEXT,r.QC_RPT_SEQ,n.RULES_HASH,n.RUN_KEY,n.SCOPE_JSON,n.INPUT_HASH
            FROM dbo.QC_EXPERTISE_AI_RESULT r WITH(UPDLOCK,HOLDLOCK) JOIN dbo.QC_EXPERTISE_AI_RUN n ON n.RUN_ID=r.RUN_ID
            WHERE r.RUN_ID=@run AND r.RESULT_ID=@id AND n.SCHEMA_VERSION=1;
            """,c,tx);
        q.Parameters.Add("@run",SqlDbType.UniqueIdentifier).Value=lease.RunId;q.Parameters.Add("@id",SqlDbType.BigInt).Value=id;
        await using var reader=await q.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return null;
        using var local=JsonDocument.Parse(reader.GetString(0));
        var frozen=local.RootElement.GetProperty("frozenCase").Deserialize<FrozenReviewCase>(Json)??throw Error("ResultStoredStateInvalid");
        var settingsJson=reader.GetString(1);var rulesJson=reader.GetString(2);
        var expectedKey=ReviewPreparation.Hash(Canonical(new{SchemaVersion=1,Scope=JsonSerializer.Deserialize<JsonElement>(reader.GetString(16)),
            InputHash=reader.GetString(17),RulesHash=reader.GetString(14),SettingsHash=ReviewPreparation.Hash(settingsJson)}));
        if(local.RootElement.GetProperty("schemaVersion").GetInt32()!=1
            || local.RootElement.GetProperty("lengthCheck").Deserialize<LengthCheck>(Json)!=ExpertiseReviewRules.CheckLength(frozen.Source.CurrentText)
            || frozen.Source.QcRptSeq!=reader.GetInt32(13) || frozen.Source.PreviousText!=reader.GetString(11) || frozen.Source.CurrentText!=reader.GetString(12)
            || frozen.InputHash!=reader.GetString(10) || frozen.InputHash!=ReviewPreparation.Hash(Canonical(frozen.Source))
            || frozen.ApiInputHash!=ReviewPreparation.Hash(Canonical(frozen.ApiInput))
            || ReviewPreparation.Hash(rulesJson)!=reader.GetString(14) || expectedKey!=reader.GetString(15))throw Error("ResultStoredStateInvalid");
        var settings=ReviewPreparation.ParseSettings(settingsJson);var rules=JsonSerializer.Deserialize<ReviewRules>(reader.GetString(2),Json)??throw Error("ResultStoredStateInvalid");
        var projection=reader.IsDBNull(3)?Empty:JsonSerializer.Deserialize<ReviewResultProjection>(reader.GetString(3),Json)??throw Error("ResultStoredStateInvalid");
        var state=Calculate(id,projection,frozen,settings,rules,(byte[])reader.GetValue(4));
        if(reader.GetString(5)!=(state.Classification?.Status??"pending") || reader.GetString(6)!=(state.RemarkAggregate?.Status??"pending")
            || reader.GetString(7)!=Canonical(state.Classification?.Codes??[]) || reader.GetString(8)!=Canonical(state.RemarkAggregate?.Items??[])
            || reader.GetBoolean(9)!=state.NeedsReview)throw Error("ResultStoredStateInvalid");
        return new(frozen,settings,rules,state);
    }
}
