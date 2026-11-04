using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonImportScope(int SchemaVersion,string Origin,string ManifestHash,LegacyPythonManifest Manifest,
    JsonElement Prepared,JsonElement Run,IReadOnlyList<LegacyPythonImportReport> Reports,
    [property: JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<LegacyPythonImportAction>? Actions=null);
public sealed record LegacyPythonImportAction(string Actor,DateTimeOffset ImportedAt,string ReportHash,int Added,int Stored);
public sealed record LegacyPythonImportSettings(int SchemaVersion,string Origin,ReviewDecisionSettings Decision,ReviewRemarkSettings? Remarks);
public sealed record LegacyPythonImportLocal(int SchemaVersion,string Origin,string CaseId,LegacyPythonCase Source,
    LegacyPythonTarget TargetAtImport,bool Stale,string ReportHash);
public sealed record LegacyPythonImportModel(int SchemaVersion,string Origin,LegacyPythonCaseEvidence Evidence,string CostSource,string CostStatus);
public sealed record LegacyPythonFrozenResult(string CaseId,int QcRptSeq,string InputHash,string PreviousText,string CurrentText,
    string DecisionStatus,string RemarkStatus,string LocalJson,string ModelJson,string FinalCodesJson,string OptionRemarksJson,bool NeedsReview);
public sealed record LegacyPythonImportSnapshot(string RunKey,string InputHash,string RulesHash,string ScopeJson,string RulesJson,
    string SettingsJson,string Status,IReadOnlyList<LegacyPythonFrozenResult> Cases);
public sealed record LegacyPythonDecodedImport(LegacyPythonImportScope Scope,LegacyPythonImportSettings Settings,
    IReadOnlyList<LegacyPythonImportLocal> Sources,IReadOnlyList<LegacyPythonImportModel> Models);
public static class LegacyPythonImportSnapshots
{
    public const string Origin="LegacyPython";
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    public static LegacyPythonImportSnapshot Freeze(LegacyPythonEvidenceReport evidence,LegacyPythonTargetSnapshot targets,string expectedReportHash)
    {
        var report=LegacyPythonImportReports.Build(evidence,targets);
        if(report.ReportHash!=expectedReportHash)throw new InvalidDataException("ExpertiseReview.LegacyReportChanged");
        if(report.Eligible==0)throw new InvalidDataException("ExpertiseReview.LegacyNoEligibleCases");
        var source=evidence.Source!;
        var scope=new LegacyPythonImportScope(1,Origin,report.ManifestHash,evidence.Package.Manifest,source.Prepared,source.Run,[report]);
        var settings=new LegacyPythonImportSettings(1,Origin,source.Decision,evidence.RemarkSettings);
        var proof=evidence.Cases.ToDictionary(c=>c.CaseId,StringComparer.Ordinal);
        var sources=source.Cases.ToDictionary(c=>c.CaseId,StringComparer.Ordinal);
        var current=targets.Rows.ToDictionary(r=>r.QcRptSeq);
        var cases=report.Rows.Where(r=>r.Eligible).OrderBy(r=>r.QcRptSeq).Select(row=>
        {
            var local=new LegacyPythonImportLocal(1,Origin,row.CaseId,sources[row.CaseId].Mapping!,
                current[row.QcRptSeq!.Value].Target!,row.MappingStatus=="Stale",report.ReportHash);
            var model=new LegacyPythonImportModel(1,Origin,proof[row.CaseId],Origin,"Incomplete");
            return Project(local,model);
        }).ToArray();
        var snapshot=new LegacyPythonImportSnapshot(RunKey(report.ManifestHash),"",source.RulesHash,
            Canonical(scope),Rules(source.Prepared),Canonical(settings),
            report.CompletedCases==report.Total?"Completed":"Partial",Array.AsReadOnly(cases));
        snapshot=snapshot with{InputHash=Fingerprint(snapshot)};
        Decode(snapshot);return snapshot;
    }
    public static LegacyPythonDecodedImport Decode(LegacyPythonImportSnapshot snapshot)
    {
        try
        {
            if(snapshot.InputHash!=Fingerprint(snapshot)||snapshot.Cases.Count==0||snapshot.Status is not ("Completed" or "Partial"))throw Invalid();
            var scope=Parse<LegacyPythonImportScope>(snapshot.ScopeJson);
            var settings=Parse<LegacyPythonImportSettings>(snapshot.SettingsJson);
            if(scope.SchemaVersion!=1||scope.Origin!=Origin||settings.SchemaVersion!=1||settings.Origin!=Origin
                ||snapshot.RunKey!=RunKey(scope.ManifestHash)||scope.Reports.Count==0
                ||scope.Reports.Select(r=>r.ReportHash).Distinct(StringComparer.Ordinal).Count()!=scope.Reports.Count
                ||Rules(scope.Prepared)!=snapshot.RulesJson)throw Invalid();
            using var rulesDoc=JsonDocument.Parse(snapshot.RulesJson);
            if(ReviewPreparation.Hash(LegacyPythonJson.Canonical(rulesDoc.RootElement))!=snapshot.RulesHash)throw Invalid();
            var ids=scope.Manifest.Cases.Select(c=>c.CaseId).ToHashSet(StringComparer.Ordinal);
            foreach(var report in scope.Reports)
                if(report.ManifestHash!=scope.ManifestHash||report.Total!=ids.Count||report.Rows.Count!=ids.Count
                    ||!ids.SetEquals(report.Rows.Select(r=>r.CaseId))||report.Eligible!=report.Rows.Count(r=>r.Eligible)
                    ||report.Eligible+report.Exceptions!=report.Total)throw Invalid();
            if(snapshot.Cases.Select(c=>c.QcRptSeq).Distinct().Count()!=snapshot.Cases.Count
                ||snapshot.Cases.Select(c=>c.CaseId).Distinct(StringComparer.Ordinal).Count()!=snapshot.Cases.Count
                ||!snapshot.Cases.Select(c=>c.QcRptSeq).SequenceEqual(snapshot.Cases.Select(c=>c.QcRptSeq).Order()))throw Invalid();
            var sources=new List<LegacyPythonImportLocal>();var models=new List<LegacyPythonImportModel>();
            var samples=scope.Prepared.GetProperty("samples").EnumerateArray().ToDictionary(r=>r.GetProperty("case_id").GetString()!,StringComparer.Ordinal);
            foreach(var item in snapshot.Cases)
            {
                var local=Parse<LegacyPythonImportLocal>(item.LocalJson);var model=Parse<LegacyPythonImportModel>(item.ModelJson);
                var report=scope.Reports.SingleOrDefault(r=>r.ReportHash==local.ReportHash)??throw Invalid();
                var row=report.Rows.SingleOrDefault(r=>r.CaseId==item.CaseId)??throw Invalid();
                if(local.SchemaVersion!=1||local.Origin!=Origin||model.SchemaVersion!=1||model.Origin!=Origin
                    ||model.CostSource!=Origin||model.CostStatus!="Incomplete"||local.CaseId!=local.Source.CaseId
                    ||local.CaseId!=item.CaseId||!row.Eligible||row.QcRptSeq!=item.QcRptSeq||local.Stale!=(row.MappingStatus=="Stale")
                    ||model.Evidence.Error is not null||model.Evidence.CaseId!=item.CaseId
                    ||model.Evidence.Decision is not {Status:LegacyPythonDecisionStatus.Verified,Classification:not null} decision
                    ||decision.CaseId!=item.CaseId||decision.RunSignature!=scope.Run.GetProperty("signature").GetString()
                    ||model.Evidence.NativeDecision is null||model.Evidence.NativeRemarks.Count!=model.Evidence.Remarks.Count
                    ||model.Evidence.Remarks.Any(r=>r.Status!=LegacyPythonRemarkStatus.Verified)||Canonical(Project(local,model))!=Canonical(item))throw Invalid();
                var native=samples[item.CaseId];
                if(native.GetProperty("previous").GetString()!=local.Source.PreviousText||native.GetProperty("current_text").GetString()!=local.Source.CurrentText
                    ||native.GetProperty("qc_key").GetString()!=local.Source.QcKey||native.GetProperty("teacher_key").GetString()!=local.Source.TeacherKey
                    ||native.GetProperty("year").GetInt32()!=local.Source.Year||native.GetProperty("university_id").GetString()!=local.Source.UniversityCode)throw Invalid();
                var mapped=LegacyPythonMapping.Report(scope.ManifestHash,snapshot.RulesHash,[local.Source],[local.TargetAtImport]);
                if(mapped.Rows[0].Status.ToString()!=row.MappingStatus)throw Invalid();
                sources.Add(local);models.Add(model);
            }
            if(snapshot.Status!=Status(snapshot.Cases,ids.Count))throw Invalid();
            if(scope.Actions is {Count:>0} actions)
            {
                for(var i=0;i<actions.Count;i++)
                {
                    var action=actions[i];SqlReviewRunStore.ValidateActor(action.Actor);
                    if(action.ImportedAt.Offset!=TimeSpan.Zero||action.Added<=0||action.Stored<action.Added||action.Stored>ids.Count
                        ||!scope.Reports.Any(r=>r.ReportHash==action.ReportHash)||i>0&&action.Stored!=actions[i-1].Stored+action.Added)throw Invalid();
                }
                if(actions[^1].Stored!=snapshot.Cases.Count)throw Invalid();
            }
            if(settings.Decision.Method!=scope.Run.GetProperty("method").GetString()||settings.Decision.Model!=scope.Run.GetProperty("model").GetString())throw Invalid();
            return new(scope,settings,sources.AsReadOnly(),models.AsReadOnly());
        }
        catch(Exception ex) when(ex is ArgumentException or JsonException or InvalidOperationException or KeyNotFoundException or NullReferenceException)
        {throw Invalid();}
    }
    public static LegacyPythonImportSnapshot Append(LegacyPythonImportSnapshot previous,LegacyPythonImportSnapshot candidate)
    {
        var before=Decode(previous);var incoming=Decode(candidate);
        if(previous.RunKey!=candidate.RunKey||previous.RulesHash!=candidate.RulesHash||previous.RulesJson!=candidate.RulesJson
            ||previous.SettingsJson!=candidate.SettingsJson||Canonical(before.Scope.Manifest)!=Canonical(incoming.Scope.Manifest)
            ||LegacyPythonJson.Canonical(before.Scope.Prepared)!=LegacyPythonJson.Canonical(incoming.Scope.Prepared)
            ||LegacyPythonJson.Canonical(before.Scope.Run)!=LegacyPythonJson.Canonical(incoming.Scope.Run))throw new InvalidDataException("ExpertiseReview.LegacyImportConflict");
        var cases=previous.Cases.ToDictionary(c=>c.CaseId,StringComparer.Ordinal);
        foreach(var item in candidate.Cases)
        {
            if(cases.TryGetValue(item.CaseId,out var saved))
            {
                if(saved.QcRptSeq!=item.QcRptSeq||saved.InputHash!=item.InputHash||saved.ModelJson!=item.ModelJson
                    ||saved.PreviousText!=item.PreviousText||saved.CurrentText!=item.CurrentText)throw new InvalidDataException("ExpertiseReview.LegacyImportConflict");
                continue;
            }
            if(cases.Values.Any(c=>c.QcRptSeq==item.QcRptSeq))throw new InvalidDataException("ExpertiseReview.LegacyImportConflict");
            cases.Add(item.CaseId,item);
        }
        if(cases.Count==previous.Cases.Count)return previous;
        var reports=before.Scope.Reports.Concat(incoming.Scope.Reports).DistinctBy(r=>r.ReportHash).ToArray();
        var merged=previous with{ScopeJson=Canonical(before.Scope with{Reports=reports}),Cases=Array.AsReadOnly(cases.Values.OrderBy(c=>c.QcRptSeq).ToArray())};
        // The new action is attached before persistence; validation of the previous action count resumes then.
        merged=merged with{Status=Status(merged.Cases,before.Scope.Manifest.Cases.Count)};
        return merged with{InputHash=Fingerprint(merged)};
    }
    public static LegacyPythonImportSnapshot RecordImport(LegacyPythonImportSnapshot snapshot,string actor,DateTimeOffset importedAt,string reportHash,int added)
    {
        SqlReviewRunStore.ValidateActor(actor);
        var scope=Parse<LegacyPythonImportScope>(snapshot.ScopeJson);
        var actions=(scope.Actions??[]).Append(new LegacyPythonImportAction(actor,importedAt,reportHash,added,snapshot.Cases.Count)).ToArray();
        var result=snapshot with{ScopeJson=Canonical(scope with{Actions=actions})};
        result=result with{InputHash=Fingerprint(result)};Decode(result);return result;
    }
    private static string Status(IReadOnlyList<LegacyPythonFrozenResult> cases,int total)
        =>cases.Count==total&&cases.All(c=>c.DecisionStatus=="ok"&&c.RemarkStatus=="ok")?"Completed":"Partial";
    public static string RunKey(string manifestHash)
    {
        if(manifestHash.Length!=64||manifestHash.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new ArgumentException("ExpertiseReview.LegacyManifestHashInvalid");
        return ReviewPreparation.Hash(Canonical(new{SchemaVersion=1,Origin,ManifestHash=manifestHash}));
    }
    private static LegacyPythonFrozenResult Project(LegacyPythonImportLocal local,LegacyPythonImportModel model)
    {
        var decision=model.Evidence.Decision!.Classification!;var aggregate=model.Evidence.Aggregate;
        return new(local.CaseId,local.TargetAtImport.QcRptSeq,ReviewPreparation.Hash(Canonical(local.Source)),
            local.Source.PreviousText,local.Source.CurrentText,decision.Status,aggregate?.Status??"pending",Canonical(local),Canonical(model),
            Canonical(decision.Codes),Canonical(aggregate?.Items??[]),local.Stale||decision.Status!="ok"||decision.NeedsReview||aggregate?.NeedsReview!=false);
    }
    private static string Rules(JsonElement prepared)
    {
        var rules=new JsonObject();foreach(var key in new[]{"context","context_version","options","standards"})
            rules[key]=JsonNode.Parse(prepared.GetProperty(key).GetRawText());
        return Canonical(rules);
    }
    private static T Parse<T>(string value)
    {
        using var doc=JsonDocument.Parse(value);LegacyPythonJson.Canonical(doc.RootElement);
        var parsed=JsonSerializer.Deserialize<T>(value,Json)??throw Invalid();
        if(Canonical(parsed)!=value)throw Invalid();return parsed;
    }
    private static string Fingerprint(LegacyPythonImportSnapshot value)=>ReviewPreparation.Hash(Canonical(new
        {Version=1,value.RunKey,value.RulesHash,value.ScopeJson,value.RulesJson,value.SettingsJson,value.Status,value.Cases}));
    private static string Canonical(object value)=>ReviewPreparation.CanonicalJson(value);
    private static InvalidDataException Invalid()=>new("ExpertiseReview.LegacySnapshotCorrupt");
}
