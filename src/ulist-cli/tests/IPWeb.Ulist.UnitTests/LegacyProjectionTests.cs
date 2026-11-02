using System.Globalization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.LegacyOracle;

namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyProjectionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EveryBusinessColumnMatchesOriginalDataTablesWithDeclaredCompatibilityDifferences(bool rejectSchool)
    {
        var p = ImportCandidateTests.Fixture();
        var history = p.Tables.Single(t=>t.Schema.Name=="沿革");
        var school = p.Tables.Single(t=>t.Schema.Name=="學校").Rows.Single();
        var historyId = new string('a',64);
        var historyValues = new Dictionary<string,string> { ["來源列識別碼"]=historyId,["來源單位"]=school.Provider,
            ["校庫學校唯一識別碼"]=school.Text("校庫學校唯一識別碼"),["學校沿革"]="創校",["年月"]="",["備註"]="School's history" };
        var historyRow = new StandardSourceRow(history.Schema,2,history.Schema.Headers.Select(h=>historyValues.GetValueOrDefault(h,"")));
        var origins = p.Origins.ToDictionary(x=>x.Key,x=>x.Value);
        origins.Add(historyId,p.Origins[school.SourceRowId] with { SourceRowId=historyId,StandardSheet="沿革",SourceSheet="沿革",StandardRow=2 });
        p = p with { Tables=p.Tables.Select(t=>t==history ? new StandardSourceTable(history.Schema,[historyRow]) : t).ToArray(),Origins=origins };
        p = ImportCandidateTests.Change(p,"校區",new() { ["校區分類"]="校本部",["郵遞區號"]="001234" });
        p = ImportCandidateTests.Change(p,"行政單位",new() { ["是否獨立聘任教師"]="是",["是否有獨立研究成效者"]="否",["單位類型"]="一級行政單位" });
        p = ImportCandidateTests.Change(p,"學制",new() { ["畢業學分"]="1.5",["一般修業年限"]="1.25",["最高修業年限"]="4",["學制代碼"]="B" });
        foreach (var sheet in new[] { "行政主管","學院主管","系所主管" })
            p = ImportCandidateTests.Change(p,sheet,new() { ["是否代理"]="是",["教師姓名"]="測試代理",["職稱"]="副校長",["電話區碼"]="(02)",["傳真區碼"]="(03)",["電話號碼"]="12345678轉9",["傳真號碼"]="1234567",["電子郵件"]="o'reilly@example.test" });
        if (rejectSchool) p = ImportCandidateTests.Change(p,"學校",new() { ["學校中文名稱"]=new string('文',81) });
        var refs = ImportCandidateTests.References();
        var plan = new ImportCandidatePlanner(new ImportStorageContract()).Build(p,refs,ImportCandidateTests.Campuses(p),DateTimeOffset.UnixEpoch);
        var rows = p.Tables.SelectMany(t=>t.Rows).ToDictionary(r=>r.SourceRowId);
        var tables = new HashSet<string>();
        var exceptions = new List<string>();
        foreach (var candidate in plan.Candidates.Where(c=>c.Table!="SBR_IMPORT_ERROR"))
        {
            var row = rows[candidate.SourceRowId];
            var source = row.Schema.Headers.Select((h,i)=>(h,Value:row.Values[i] ?? "")).ToDictionary(x=>x.h,x=>x.Value);
            var original = LegacyProjection.Project(row.Schema.Name,candidate.Table,source,row.Provider,p.Scope.Section,
                new(refs.PeriodKey,refs.Cities.Select(c=>(c.Name,c.Id)).ToArray(),refs.Systems.Select(s=>(s.Key,s.HigherEducationCode!,s.TechnicalEducationCode!)).ToArray()),
                "Y"); // Independent fixed campus baseline in this fixture, never the candidate's own value.
            var comparison = ProjectionCompatibility.ExpectedBusinessValues(candidate.Table,source,original);
            var expected = comparison.Values; exceptions.AddRange(comparison.CompatibilityDifferences);
            foreach (var key in expected.Keys.Union(candidate.Values.Keys).Where(ProjectionCompatibility.IsBusinessColumn))
                Assert.True(Value(expected.GetValueOrDefault(key)) == Value(candidate.Values.GetValueOrDefault(key)),
                    $"{row.Schema.Name}/{candidate.Table}/{key}: legacy={Value(expected.GetValueOrDefault(key)) ?? "<null>"}; actual={Value(candidate.Values.GetValueOrDefault(key)) ?? "<null>"}");
            tables.Add(candidate.Table);
        }
        Assert.Equal(rejectSchool ? 4 : 12,tables.Count);
        Assert.Contains("SqlLiteralEscapingRemoved:EMAIL",exceptions);
        Assert.Contains("ExternalIdNotInvented:CUSTOMIEZ_TEACHER_ID",exceptions);
    }
    private static string? Value(object? value) => value is null ? null : Convert.ToString(value,CultureInfo.InvariantCulture);
}
