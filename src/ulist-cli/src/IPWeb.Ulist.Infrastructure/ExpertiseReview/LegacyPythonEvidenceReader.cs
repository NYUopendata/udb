using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonJournalSkip(int Line,string Sha256);
public sealed record LegacyPythonCaseEvidence(string CaseId,string? Error,LegacyPythonDecisionCheck? Decision,
    IReadOnlyList<LegacyPythonRemarkCheck> Remarks,RemarkAggregate? Aggregate,JsonElement? NativeDecision,IReadOnlyList<JsonElement> NativeRemarks);
public sealed record LegacyPythonEvidenceReport(LegacyPythonPackageReport Package,LegacyPythonSourceSnapshot? Source,
    ReviewRemarkSettings? RemarkSettings,IReadOnlyList<LegacyPythonCaseEvidence> Cases,IReadOnlyList<LegacyPythonJournalSkip> SkippedJournalLines,
    string EvidenceHash,int Total,int VerifiedCases,int Exceptions,int CompletedCases,int DecisionRecords,int RemarkRecords);
public sealed class LegacyPythonEvidenceReader(string root)
{
    private readonly ReviewArtifactStore artifacts=new(root);
    public async Task<LegacyPythonEvidenceReport> ReadAsync(string manifestPath,string? expectedManifestHash=null,CancellationToken ct=default)
    {
        var package=await new LegacyPythonPackageReader(root).ReadAsync(manifestPath,expectedManifestHash,ct);
        var manifest=package.Manifest;
        LegacyPythonSourceSnapshot? source=null;
        ReviewRemarkSettings? settings=null;
        var skipped=new List<LegacyPythonJournalSkip>();
        var cases=new List<LegacyPythonCaseEvidence>();
        var decisions=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
        var remarks=new Dictionary<string,JsonElement>(StringComparer.Ordinal);
        var errors=new Dictionary<string,string>(StringComparer.Ordinal);
        var ids=manifest.Cases.Select(c=>c.CaseId).ToHashSet(StringComparer.Ordinal);
        string? sharedError=null;
        try
        {
            source=await new LegacyPythonSourceReader(root).ReadAsync(manifest,ct);
            foreach(var row in (await ReadJson(manifest.Decisions,ct)).EnumerateArray())
            {
                var id=CaseId(row,ids);
                if(!decisions.TryAdd(id,row))errors[id]="DuplicateDecisionResult";
            }
            if(manifest.Remarks is not null)
                foreach(var row in (await ReadJson(manifest.Remarks,ct)).EnumerateArray())
                {
                    var id=CaseId(row,ids);var job=JobId(row);
                    if(!remarks.TryAdd(job,row))errors[id]="DuplicateRemarkResult";
                }
            if(manifest.RemarkJournal is not null)
            {
                if(manifest.Remarks is not null&&Parent(manifest.Remarks.Path)!=Parent(manifest.RemarkJournal.Path))
                    throw new InvalidDataException();
                var content=new UTF8Encoding(false,true).GetString(await artifacts.ReadAsync(manifest.RemarkJournal,ct));
                var lines=Regex.Split(content,@"\r\n|[\n\r\v\f\x1c-\x1e\x85\u2028\u2029]");
                var count=lines.Length-(lines[^1].Length==0?1:0);
                for(var i=0;i<count;i++)
                {
                    JsonDocument doc;
                    try {doc=JsonDocument.Parse(lines[i]);}
                    catch(JsonException){skipped.Add(new(i+1,ReviewPreparation.Hash(lines[i])));continue;}
                    using(doc)
                    {
                        var row=doc.RootElement;LegacyPythonJson.Canonical(row);
                        CaseId(row,ids);var job=JobId(row);
                        if(remarks.TryGetValue(job,out var previous)&&Text(previous,"case_id")!=Text(row,"case_id"))throw new InvalidDataException();
                        remarks[job]=row.Clone();
                    }
                }
            }
            foreach(var row in remarks.Values)
            {
                var method=Text(row,"method");var executor=Text(row,"executor");
                const string prefix="OpenAI/Responses/";
                if(method is not ("single" or "per-option")||!executor.StartsWith(prefix,StringComparison.Ordinal)||executor.Length==prefix.Length)
                    throw new InvalidDataException();
                var current=new ReviewRemarkSettings(method,executor[prefix.Length..]);
                if(settings is not null&&settings!=current)throw new InvalidDataException();
                settings=current;
            }
        }
        catch(Exception ex) when(IsEvidenceError(ex)){sharedError="SharedEvidenceInvalid";}
        foreach(var item in manifest.Cases)
        {
            ct.ThrowIfCancellationRequested();
            LegacyPythonDecisionCheck? decision=null;JsonElement? nativeDecision=null;
            var checks=new List<LegacyPythonRemarkCheck>();var nativeRemarks=new List<JsonElement>();
            RemarkAggregate? aggregate=null;
            var error=sharedError;
            try
            {
                if(error is not null)throw new InvalidDataException(error);
                if(package.Cases.Single(c=>c.CaseId==item.CaseId).FailedFiles.Count>0)throw new InvalidDataException("ArtifactInvalid");
                if(errors.TryGetValue(item.CaseId,out var inventoryError))throw new InvalidDataException(inventoryError);
                if(!decisions.TryGetValue(item.CaseId,out var row))throw new InvalidDataException("MissingDecisionResult");
                nativeDecision=row;
                var used=new HashSet<string>(StringComparer.Ordinal);
                async Task<JsonElement> ReadCase(string path)
                {
                    var reference=item.Artifacts.SingleOrDefault(a=>a.Path==path)??throw new InvalidDataException("UndeclaredArtifact");
                    used.Add(path);return await ReadJson(reference,ct);
                }
                var stem=Parent(manifest.Decisions.Path)+item.CaseId;
                decision=LegacyPythonDecisionVerifier.Verify(source!,item.CaseId,row,
                    await ReadCase(stem+".request.json"),await ReadCase(stem+".response.json"));
                if(decision.Status!=LegacyPythonDecisionStatus.Verified)throw new InvalidDataException("Decision"+decision.Status);
                var lengthPath=stem+".length-check.json";
                if(item.Artifacts.Any(a=>a.Path==lengthPath)
                    &&!JsonElement.DeepEquals(await ReadCase(lengthPath),row.GetProperty("length_check")))
                    throw new InvalidDataException("LengthCheckMismatch");
                var selected=remarks.Values.Where(r=>Text(r,"case_id")==item.CaseId).ToArray();
                if(settings is not null&&decision.Classification is {Status:"ok"} classification)
                {
                    var jobs=ExpertiseRemarkRules.Plan(settings.Method,item.CaseId,classification,
                        source!.Prepared.GetProperty("options").EnumerateObject().Select(o=>o.Name).ToHashSet(StringComparer.Ordinal));
                    var results=new Dictionary<string,RemarkResult>(StringComparer.Ordinal);
                    foreach(var remark in selected)
                    {
                        var job=JobId(remark);
                        if(!jobs.Any(j=>j.JobId==job))throw new InvalidDataException("UnexpectedRemarkJob");
                        var remarkStem=Parent((manifest.Remarks??manifest.RemarkJournal)!.Path)+job;
                        var check=LegacyPythonRemarkVerifier.Verify(source!,item.CaseId,decision,remark,
                            await ReadCase(remarkStem+".request.json"),await ReadCase(remarkStem+".response.json"));
                        if(check.Status!=LegacyPythonRemarkStatus.Verified)throw new InvalidDataException("Remark"+check.Status);
                        checks.Add(check);nativeRemarks.Add(remark);results.Add(job,check.Result!);
                    }
                    if(settings.Method=="per-option")aggregate=ExpertiseRemarkRules.Aggregate(item.CaseId,jobs,results);
                    else if(results.TryGetValue(jobs[0].JobId,out var result))
                        aggregate=new(item.CaseId,result.Status,[new(jobs[0].Code,result)],result.Note,result.CategorySupported,
                            result.NeedsReview,result.Evidence,result.Executor,result.ResponseId,result.ElapsedSeconds,result.Timestamp);
                }
                else if(selected.Length>0)throw new InvalidDataException("DecisionUnavailable");
                if(item.Artifacts.Any(a=>!used.Contains(a.Path)))throw new InvalidDataException("UnmatchedArtifact");
            }
            catch(Exception ex) when(IsEvidenceError(ex)){error??=ex is InvalidDataException?ex.Message:"CaseEvidenceInvalid";}
            cases.Add(new(item.CaseId,error,decision,checks.AsReadOnly(),aggregate,nativeDecision,nativeRemarks.AsReadOnly()));
        }
        await artifacts.ReadAsync(new(manifestPath,package.ManifestHash),ct);
        var verified=cases.Count(c=>c.Error is null);
        var hash=ReviewPreparation.Hash(JsonSerializer.Serialize(new {Version=1,package.ReportHash,settings,
            Cases=cases.Select(c=>new{c.CaseId,c.Error,Decision=c.Decision?.Status,Aggregate=c.Aggregate?.Status}),Skipped=skipped}));
        return new(package,source,settings,cases.AsReadOnly(),skipped.AsReadOnly(),hash,cases.Count,verified,cases.Count-verified,
            cases.Count(c=>c.Error is null&&c.Decision?.Classification?.Status=="ok"&&c.Aggregate?.Status=="ok"),
            cases.Count(c=>c.Decision?.Status==LegacyPythonDecisionStatus.Verified),cases.Sum(c=>c.Remarks.Count));
    }
    private async Task<JsonElement> ReadJson(ReviewArtifactRef reference,CancellationToken ct)
    {
        using var doc=JsonDocument.Parse(await artifacts.ReadAsync(reference,ct));
        LegacyPythonJson.Canonical(doc.RootElement);return doc.RootElement.Clone();
    }
    private static string Parent(string path)=>path.Contains('/')?path[..(path.LastIndexOf('/')+1)]:"";
    private static string Text(JsonElement value,string key)=>value.GetProperty(key).GetString()??throw new InvalidDataException();
    private static string CaseId(JsonElement row,HashSet<string> ids)
    {var id=Text(row,"case_id");if(!ids.Contains(id))throw new InvalidDataException();return id;}
    private static string JobId(JsonElement row)=>row.TryGetProperty("job_id",out var job)?job.GetString()??throw new InvalidDataException():Text(row,"case_id");
    private static bool IsEvidenceError(Exception ex)=>ex is InvalidDataException or IOException or UnauthorizedAccessException or JsonException
        or InvalidOperationException or KeyNotFoundException or ArgumentException or FormatException or OverflowException;
}
