using IPWeb.Ulist.Application;
using IPWeb.Ulist.LegacyOracle;

namespace IPWeb.Ulist.TestSupport;

public sealed record QualityMismatch(OriginalQualityIssue Issue, int ExpectedCount, int ActualCount);
public sealed record QualityComparisonResult(int NormalObjects, int OriginalIssueCount, int ExpectedIssueCount, int ActualIssueCount,
    int IndependentTeacherDuplicates, IReadOnlyDictionary<string,int> ApprovedDifferences,
    IReadOnlyList<OriginalQualityIssue> ExpectedIssues, IReadOnlyList<QualityMismatch> Mismatches);

public static class QualityComparison
{
    public static QualityComparisonResult Compare(VerifiedImportPackage package, ImportCandidatePlan plan,
        ImportReferenceSnapshot references, CampusComparison campuses)
    {
        var sources=package.Tables.SelectMany(t=>t.Rows).ToDictionary(r=>r.SourceRowId);
        var deliveries=campuses.Rows.ToDictionary(r=>r.Input.SourceRowId,r=>r.DeliveryFlag);
        string[] primary=["SYS_B_UNIVERSITY","SYS_B_UNIVERSITY_DETAIL","SYS_B_UNIVERSITY_AREA","SYS_B_UNIT",
            "SYS_B_COLLEGE","SYS_B_DEPARTMENT","SYS_B_DEP_DET","SYS_B_TEACHER"];
        var oracleReferences=new OracleReferences(references.PeriodKey,references.Cities.Select(c=>(c.Name,c.Id)).ToArray(),
            references.Systems.Select(s=>(s.Key,s.HigherEducationCode!,s.TechnicalEducationCode!)).ToArray());
        var original=new List<OriginalQualityIssue>();var expected=new List<OriginalQualityIssue>();
        var exceptions=new Dictionary<string,int>();int normalObjects=0,independentDuplicates=0;
        foreach(var provider in plan.Candidates.Where(c=>primary.Contains(c.Table)).GroupBy(c=>sources[c.SourceRowId].Provider))
        {
            var input=provider.Select(c=>
            {
                var source=sources[c.SourceRowId];
                return new QualitySource(source.SourceRowId,source.Schema.Name,
                    source.Schema.Headers.Select((h,i)=>(h,v:source.Values[i]??"")).ToDictionary(x=>x.h,x=>x.v),
                    c.Table=="SYS_B_COLLEGE",deliveries.GetValueOrDefault(source.SourceRowId)!);
            }).ToArray();
            var result=LegacyProjection.Quality(input,provider.Key,package.Scope.Section,oracleReferences);
            normalObjects+=result.NormalObjects;independentDuplicates+=result.IndependentTeacherDuplicates;
            original.AddRange(result.OriginalIssues);expected.AddRange(result.ExpectedIssues);
            foreach(var (key,count) in result.ApprovedDifferences)exceptions[key]=exceptions.GetValueOrDefault(key)+count;
        }
        var actual=plan.Candidates.Where(c=>c.Table=="SBR_IMPORT_ERROR").Select(c=>new OriginalQualityIssue(c.SourceRowId,
            ((CandidateKey)c.Values["UNIVERSITY_KEY"]!).Token[..^":school".Length],
            c.Values["DATA_KEY"] is CandidateKey key ? key.Token : (string)c.Values["DATA_KEY"]!,
            (string)c.Values["TABLE_NAME"]!,(string)c.Values["ERROR_DATA_FORM"]!,(string)c.Values["ERROR_DATA_KIND"]!,(string)c.Values["COMMENT"]!)).ToArray();
        var oldCounts=expected.GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
        var newCounts=actual.GroupBy(x=>x).ToDictionary(g=>g.Key,g=>g.Count());
        var mismatches=oldCounts.Keys.Union(newCounts.Keys).Where(k=>oldCounts.GetValueOrDefault(k)!=newCounts.GetValueOrDefault(k))
            .Select(k=>new QualityMismatch(k,oldCounts.GetValueOrDefault(k),newCounts.GetValueOrDefault(k))).ToArray();
        return new(normalObjects,original.Count,expected.Count,actual.Length,independentDuplicates,exceptions,expected,mismatches);
    }
}
