using System.Collections.ObjectModel;
namespace IPWeb.Ulist.Application.ExpertiseReview;

// Values come from the frozen Python prepared.samples, not from current teacher lookup.
public sealed record LegacyPythonCase(string CaseId,string QcKey,string TeacherKey,int Year,string UniversityCode,
    string PreviousText,string CurrentText,string? DataSource=null,string? PeriodKey=null,string? Provider=null,
    string? BatchId=null,string? SourceRowId=null);
public sealed record LegacyPythonTarget(int QcRptSeq,string QcKey,string TeacherKey,int Year,string UniversityCode,
    string DataSource,string PeriodKey,string PreviousText,string CurrentText,string Active,string CheckStatus,
    string? Provider=null,string? BatchId=null,string? SourceRowId=null);
public enum LegacyPythonMappingStatus { Ready,Stale,MissingQc,AmbiguousQc,IdentityMismatch,UnverifiableSource,DuplicateTarget }
public sealed record LegacyPythonMappingRow(string CaseId,int? QcRptSeq,LegacyPythonMappingStatus Status,
    string SourceHash,string? TargetHash);
public sealed record LegacyPythonMappingReport(string ManifestHash,string RulesHash,string ReportHash,
    ReadOnlyCollection<LegacyPythonMappingRow> Rows,int Total,int Eligible,int Stale,int Exceptions);

public static class LegacyPythonMapping
{
    public static LegacyPythonMappingReport Report(string manifestHash,string rulesHash,
        IEnumerable<LegacyPythonCase> cases,IEnumerable<LegacyPythonTarget> targets)
    {
        if(!Hash(manifestHash)||!Hash(rulesHash)||cases is null||targets is null)throw Invalid();
        var source=cases.ToArray();var current=targets.ToArray();
        foreach(var item in source)
        {
            if(item is null||!Token(item.CaseId)||!Token(item.QcKey)||!Token(item.TeacherKey)||item.Year<=0
                ||!Token(item.UniversityCode)||item.PreviousText is null||item.CurrentText is null
                ||item.DataSource is not (null or "SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")
                ||item.Provider is not (null or "HEDB" or "TVEDB")||!Optional(item.PeriodKey)
                ||!Optional(item.BatchId)||!Optional(item.SourceRowId))throw Invalid();
        }
        foreach(var item in current)
        {
            if(item is null||item.QcRptSeq<=0||!Token(item.QcKey)||!Token(item.TeacherKey)||item.Year<=0
                ||!Token(item.UniversityCode)||!Token(item.PeriodKey)||item.PreviousText is null||item.CurrentText is null
                ||item.DataSource is not ("SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")
                ||item.Provider is not (null or "HEDB" or "TVEDB")||!Optional(item.BatchId)||!Optional(item.SourceRowId)
                ||item.Active is not ("Y" or "N")||item.CheckStatus is not ("Y" or "N"))throw Invalid();
        }
        if(source.Select(x=>x.CaseId).Distinct(StringComparer.Ordinal).Count()!=source.Length
            ||current.Select(x=>x.QcRptSeq).Distinct().Count()!=current.Length)throw Invalid();
        var byKey=current.ToLookup(x=>x.QcKey,StringComparer.Ordinal);
        var rows=source.OrderBy(x=>x.CaseId,StringComparer.Ordinal).Select(item=>
        {
            // Check the entire QC key set before comparing identity; do not pick a convenient match.
            var matches=byKey[item.QcKey].OrderBy(x=>x.QcRptSeq).ToArray();
            var sourceHash=ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(item));
            var targetHash=matches.Length==0?null:ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(matches));
            if(matches.Length==0)return new LegacyPythonMappingRow(item.CaseId,null,LegacyPythonMappingStatus.MissingQc,sourceHash,null);
            if(matches.Length!=1)return new LegacyPythonMappingRow(item.CaseId,null,LegacyPythonMappingStatus.AmbiguousQc,sourceHash,targetHash);
            var target=matches[0];
            var pairs=new (string? Legacy,string? Current)[]{(item.DataSource,target.DataSource),(item.PeriodKey,target.PeriodKey),
                (item.Provider,target.Provider),(item.BatchId,target.BatchId),(item.SourceRowId,target.SourceRowId)};
            var mismatch=item.TeacherKey!=target.TeacherKey||item.Year!=target.Year||item.UniversityCode!=target.UniversityCode
                ||pairs.Any(p=>p.Legacy is not null&&p.Current is not null&&p.Legacy!=p.Current);
            var unverified=pairs.Any(p=>p.Legacy is not null&&p.Current is null);
            var stale=item.PreviousText!=target.PreviousText||item.CurrentText!=target.CurrentText||target.Active!="Y"||target.CheckStatus!="N";
            var status=mismatch?LegacyPythonMappingStatus.IdentityMismatch:unverified?LegacyPythonMappingStatus.UnverifiableSource
                :stale?LegacyPythonMappingStatus.Stale:LegacyPythonMappingStatus.Ready;
            return new LegacyPythonMappingRow(item.CaseId,target.QcRptSeq,status,sourceHash,targetHash);
        }).ToArray();
        var duplicated=rows.Where(x=>x.QcRptSeq is not null).GroupBy(x=>x.QcRptSeq!.Value)
            .Where(g=>g.Count()>1).Select(g=>g.Key).ToHashSet();
        rows=rows.Select(row=>row.QcRptSeq is int id&&duplicated.Contains(id)
            ?row with{Status=LegacyPythonMappingStatus.DuplicateTarget}:row).ToArray();
        var eligible=rows.Count(x=>x.Status is LegacyPythonMappingStatus.Ready or LegacyPythonMappingStatus.Stale);
        // The semantic version and all candidate fingerprints bind report/commit revalidation.
        var reportHash=ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(new{SchemaVersion=1,ManifestHash=manifestHash,RulesHash=rulesHash,Rows=rows}));
        return new(manifestHash,rulesHash,reportHash,Array.AsReadOnly(rows),rows.Length,eligible,
            rows.Count(x=>x.Status==LegacyPythonMappingStatus.Stale),rows.Length-eligible);
    }
    private static bool Hash(string? value)=>value is {Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Token(string? value)=>!string.IsNullOrWhiteSpace(value)&&value==value.Trim()&&!value.Any(char.IsControl);
    private static bool Optional(string? value)=>value is null||Token(value);
    private static ArgumentException Invalid()=>new("ExpertiseReview.LegacyMappingInvalid");
}
