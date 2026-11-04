using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonImportRow(string CaseId,int? QcRptSeq,string EvidenceStatus,string MappingStatus,bool Eligible,bool Completed);
public sealed record LegacyPythonImportReport(string ManifestHash,string EvidenceHash,string TargetHash,string ReportHash,
    IReadOnlyList<LegacyPythonImportRow> Rows,int Total,int Eligible,int Stale,int Exceptions,int CompletedCases,
    int IncompleteCostCases,int MissingFiles,int HashMismatchFiles,int SkippedJournalLines)
{
    public string CostSource=>"LegacyPython";
    public string CostStatus=>"Incomplete";
}
public static class LegacyPythonImportReports
{
    public static LegacyPythonImportReport Build(LegacyPythonEvidenceReport evidence,LegacyPythonTargetSnapshot targets)
    {
        var ids=evidence.Package.Manifest.Cases.Select(c=>c.CaseId).ToHashSet(StringComparer.Ordinal);
        if(evidence.Cases.Count!=ids.Count||!ids.SetEquals(evidence.Cases.Select(c=>c.CaseId))
            ||targets.Rows.Select(r=>r.QcRptSeq).Distinct().Count()!=targets.Rows.Count
            ||targets.Rows.Any(r=>r.QcRptSeq<=0||r.Target is null&&r.Error is null
                ||r.Target is not null&&(r.Error is not null||r.QcRptSeq!=r.Target.QcRptSeq||r.QcKey!=r.Target.QcKey)))
            throw new ArgumentException("ExpertiseReview.LegacyReportInventoryInvalid");
        var source=evidence.Source;
        var sourceCases=source?.Cases.ToDictionary(c=>c.CaseId,StringComparer.Ordinal);
        var keys=CaseKeys(evidence);
        var candidates=targets.Rows.ToLookup(r=>r.QcKey,StringComparer.Ordinal);
        var mapping=source is null?null:LegacyPythonMapping.Report(evidence.Package.ManifestHash,source.RulesHash,
            source.Cases.Where(c=>c.Mapping is not null).Select(c=>c.Mapping!),
            targets.Rows.Where(r=>r.Target is not null).Select(r=>r.Target!));
        var mapped=mapping?.Rows.ToDictionary(r=>r.CaseId,StringComparer.Ordinal);
        var fileStatuses=evidence.Package.Files.ToDictionary(f=>f.Expected.Path,f=>f.Status,StringComparer.Ordinal);
        var failures=evidence.Package.Cases.ToDictionary(c=>c.CaseId,c=>c.FailedFiles,StringComparer.Ordinal);
        var rows=new List<LegacyPythonImportRow>();
        foreach(var item in evidence.Cases.OrderBy(c=>c.CaseId,StringComparer.Ordinal))
        {
            var matches=keys.TryGetValue(item.CaseId,out var key)?candidates[key].ToArray():[];
            int? seq=matches.Length==1?matches[0].QcRptSeq:null;
            var status=sourceCases?.GetValueOrDefault(item.CaseId)?.Mapping is null?"SourceIncomplete"
                :matches.Length==0?"MissingQc":matches.Length>1?"AmbiguousQc"
                :matches[0].Error??mapped![item.CaseId].Status.ToString();
            if(matches.Length>1)status="AmbiguousQc";
            var evidenceStatus=EvidenceStatus(evidence,item,failures[item.CaseId].Select(path=>fileStatuses[path]).ToArray());
            var eligible=evidenceStatus=="Verified"&&status is "Ready" or "Stale";
            rows.Add(new(item.CaseId,seq,evidenceStatus,status,eligible,
                eligible&&item.Decision?.Classification?.Status=="ok"&&item.Aggregate?.Status=="ok"));
        }
        // Reserve a uniquely identified QC even when that case has incomplete source or invalid artifacts.
        var duplicate=rows.Where(r=>r.QcRptSeq is not null).GroupBy(r=>r.QcRptSeq!.Value)
            .Where(g=>g.Count()>1).Select(g=>g.Key).ToHashSet();
        rows=rows.Select(r=>r.QcRptSeq is int id&&duplicate.Contains(id)
            ?r with{MappingStatus="DuplicateTarget",Eligible=false,Completed=false}:r).ToList();
        var targetHash=Digest(new{targets.EvidenceHash,Rows=targets.Rows.OrderBy(r=>r.QcRptSeq).ToArray()});
        var hash=Digest(new{Version=1,evidence.Package.ManifestHash,evidence.EvidenceHash,TargetHash=targetHash,
            MappingHash=mapping?.ReportHash,SourceCases=source?.Cases.OrderBy(c=>c.CaseId,StringComparer.Ordinal).ToArray(),Rows=rows});
        var eligibleCount=rows.Count(r=>r.Eligible);
        return new(evidence.Package.ManifestHash,evidence.EvidenceHash,targetHash,hash,rows.AsReadOnly(),rows.Count,eligibleCount,
            rows.Count(r=>r.Eligible&&r.MappingStatus=="Stale"),rows.Count-eligibleCount,rows.Count(r=>r.Completed),eligibleCount,
            evidence.Package.Files.Count(f=>f.Status==LegacyPythonFileStatus.Missing),
            evidence.Package.Files.Count(f=>f.Status==LegacyPythonFileStatus.HashMismatch),evidence.SkippedJournalLines.Count);
    }
    public static IReadOnlyList<string> Keys(LegacyPythonEvidenceReport evidence)
        =>Array.AsReadOnly(CaseKeys(evidence).Values.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray());
    private static Dictionary<string,string> CaseKeys(LegacyPythonEvidenceReport evidence)
    {
        var keys=new Dictionary<string,string>(StringComparer.Ordinal);
        if(evidence.Source is not { } source)return keys;
        var samples=source.Prepared.GetProperty("samples").EnumerateArray().ToDictionary(r=>r.GetProperty("case_id").GetString()!,StringComparer.Ordinal);
        foreach(var c in source.Cases)
        {
            var key=c.Mapping?.QcKey;
            if(key is null&&samples.TryGetValue(c.CaseId,out var sample)&&sample.TryGetProperty("qc_key",out var raw)
                &&raw.ValueKind==System.Text.Json.JsonValueKind.String)key=raw.GetString();
            if(!string.IsNullOrWhiteSpace(key)&&key==key.Trim()&&!key.Any(char.IsControl))keys.Add(c.CaseId,key);
        }
        return keys;
    }
    private static string EvidenceStatus(LegacyPythonEvidenceReport evidence,LegacyPythonCaseEvidence row,LegacyPythonFileStatus[] statuses)
    {
        if(statuses.Contains(LegacyPythonFileStatus.Missing))return "ArtifactMissing";
        if(statuses.Contains(LegacyPythonFileStatus.HashMismatch))return "ArtifactHashMismatch";
        if(statuses.Contains(LegacyPythonFileStatus.Unreadable))return "ArtifactUnreadable";
        if(row.Error is not null)return "EvidenceInvalid";
        if(row.Decision?.Status!=LegacyPythonDecisionStatus.Verified||row.Decision.CaseId!=row.CaseId||evidence.Source is null
            ||row.Decision.RunSignature!=evidence.Source.Run.GetProperty("signature").GetString()
            ||row.Remarks.Any(r=>r.Status!=LegacyPythonRemarkStatus.Verified))return "EvidenceInvalid";
        return "Verified";
    }
    private static string Digest(object value)=>ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(value));
}
public sealed class SqlLegacyPythonImportReporter(string root,string connectionString)
{
    public async Task<LegacyPythonImportReport> ReportAsync(string manifestPath,string? expectedManifestHash=null,CancellationToken ct=default)
    {
        var evidence=await new LegacyPythonEvidenceReader(root).ReadAsync(manifestPath,expectedManifestHash,ct);
        var keys=LegacyPythonImportReports.Keys(evidence);
        var targets=keys.Count==0?new LegacyPythonTargetSnapshot([],ReviewPreparation.Hash("[]"))
            :await new SqlLegacyPythonTargetQuery(connectionString).ReadAsync(keys,ct);
        ct.ThrowIfCancellationRequested();
        return LegacyPythonImportReports.Build(evidence,targets);
    }
}
