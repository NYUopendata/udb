using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;
public sealed record LegacyPythonRunSummary(Guid RunId,string RunKey,string Status,string Origin,LegacyPythonImportSettings Settings,
    int Cases,int ManifestCases,int Exceptions,int CompletedCases,int DecisionJobs,int? RemarkJobs,int SuccessfulJobs,
    int? Attempts,int UnknownCostCases,string CostStatus,decimal? EstimatedCost,IReadOnlyDictionary<string,decimal> KnownCosts);
public sealed record ReviewWorkbookCase(string CaseId,ReviewReportRow Row,RemarkAggregate? Remark);
public sealed record ReviewWorkbookData(Guid RunId,string RunKey,IReadOnlyList<ReviewWorkbookCase> Cases,string Decision,string Remarks,
    string ScopeNote,IReadOnlyList<KeyValuePair<string,string>> ExtraSummary);
public static class LegacyPythonReviewPresentation
{
    public static LegacyPythonRunSummary Summary(StoredLegacyPythonImport run)
    {
        var decoded=LegacyPythonImportSnapshots.Decode(run.Snapshot);
        var models=decoded.Models;var options=Options(decoded);
        int? remarkJobs=decoded.Settings.Remarks is null?null:models.Sum(m=>m.Evidence.Decision!.Classification!.Status=="ok"
            ?ExpertiseRemarkRules.Plan(decoded.Settings.Remarks.Method,m.Evidence.CaseId,m.Evidence.Decision.Classification,options.Keys.ToHashSet(StringComparer.Ordinal)).Count:0);
        return new(run.RunId,run.Snapshot.RunKey,run.Snapshot.Status,LegacyPythonImportSnapshots.Origin,decoded.Settings,
            models.Count,decoded.Scope.Manifest.Cases.Count,decoded.Scope.Manifest.Cases.Count-models.Count,
            run.Snapshot.Cases.Count(c=>c.DecisionStatus=="ok"&&c.RemarkStatus=="ok"),models.Count,remarkJobs,
            models.Count(m=>m.Evidence.Decision!.Classification!.Status=="ok")+models.Sum(m=>m.Evidence.Remarks.Count(r=>r.Result?.Status=="ok")),
            null,models.Count,"Incomplete",null,new Dictionary<string,decimal>());
    }
    public static ReviewWorkbookData Workbook(StoredLegacyPythonImport run)
    {
        var decoded=LegacyPythonImportSnapshots.Decode(run.Snapshot);var options=Options(decoded);
        var samples=decoded.Scope.Prepared.GetProperty("samples").EnumerateArray().ToDictionary(s=>s.GetProperty("case_id").GetString()!,StringComparer.Ordinal);
        var cases=decoded.Sources.Select((local,i)=>
        {
            var native=samples[local.CaseId];var source=local.Source;var model=decoded.Models[i].Evidence;
            string? Text(string key)=>native.TryGetProperty(key,out var value)?value.GetString():null;
            var display=new ReviewReportSource(local.CaseId,source.Year,Text("university"),source.UniversityCode,Text("unit"),Text("teacher_name"),source.PreviousText,source.CurrentText);
            var row=ReviewReportRow.Create(display,model.Decision!.Classification,model.Aggregate,options);
            var values=row.Values.ToArray();values[14]+="；歷史承接";
            if(local.Stale){values[17]="是";values[18]=string.Join("；",new[]{values[18],"匯入時已過期"}.Where(x=>x.Length>0));}
            return new ReviewWorkbookCase(local.CaseId,new(values,row.NeedsReview||local.Stale),model.Aggregate);
        }).ToArray();
        return new(run.RunId,run.Snapshot.RunKey,cases,decoded.Settings.Decision.Method+" / "+decoded.Settings.Decision.Model,
            decoded.Settings.Remarks is {} remarks?remarks.Method+" / "+remarks.Model:"未記錄",
            "歷史承接：使用Python原始快照，不代表目前原文或目前審查建議；過期標記僅記錄匯入時狀態。原備註完整保留，人工欄留空。",
            [new("來源",LegacyPythonImportSnapshots.Origin),new("費用狀態","Incomplete"),new("費用與嘗試次數","未知，不補零"),
             new("manifest案例數",decoded.Scope.Manifest.Cases.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)),
             new("未承接案例數",(decoded.Scope.Manifest.Cases.Count-cases.Length).ToString(System.Globalization.CultureInfo.InvariantCulture)),
             new("匯入時已過期",decoded.Sources.Count(s=>s.Stale).ToString(System.Globalization.CultureInfo.InvariantCulture))]);
    }
    private static Dictionary<string,string> Options(LegacyPythonDecodedImport decoded)
        =>decoded.Scope.Prepared.GetProperty("options").EnumerateObject().ToDictionary(p=>p.Name,p=>p.Value.GetString()!,StringComparer.Ordinal);
}
