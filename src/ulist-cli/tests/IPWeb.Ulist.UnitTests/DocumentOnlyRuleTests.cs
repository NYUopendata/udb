using System.Globalization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.LegacyOracle;

namespace IPWeb.Ulist.UnitTests;

public sealed class DocumentOnlyRuleTests
{
    // 格式參考：表9／10／11第5列要求技專剔除離職，但實際三個AddTeacher仍新增資料。
    [Theory]
    [Trait("CaseId", "R10")]
    [InlineData("行政教師")]
    [InlineData("院聘教師")]
    [InlineData("系聘教師")]
    public void ResignedTeachersRemainAcceptedAsOriginalCodeDespiteDocumentExclusion(string sheet)
    {
        var package=ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(),sheet,new(){["任職狀態"]="離職"});
        var plan=ImportProjectionTests.Plan(package);
        foreach(var source in package.Tables.Single(t=>t.Schema.Name==sheet).Rows)
        {
            var candidate=Assert.Single(plan.Candidates,c=>c.SourceRowId==source.SourceRowId && c.Table=="SYS_B_TEACHER");
            Assert.Equal("離職",candidate.Values["EMPLOYED_STATE"]);
            Assert.Equal("Accepted",Assert.Single(plan.Dispositions,d=>d.SourceRowId==source.SourceRowId).Status);
            AssertOriginalColumns(source,candidate,package.Scope.Section);
        }
    }

    // 格式參考：表3第5列要求技專剔除校外教學；原AreaType明確對應2，匯入未排除。
    [Fact]
    [Trait("CaseId", "R10")]
    public void OffCampusTeachingKeepsOriginalCategoryAndDeliveryInsteadOfDocumentExclusion()
    {
        var package=ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(),"校區",new(){["校區分類"]="校外教學"});
        var source=package.Tables.Single(t=>t.Schema.Name=="校區").Rows.Single();
        var plan=ImportProjectionTests.Plan(package);
        var candidate=Assert.Single(plan.Candidates,c=>c.Table=="SYS_B_UNIVERSITY_AREA");
        Assert.Equal("2",candidate.Values["UNIVERSITY_TYPE"]);
        Assert.Equal("Y",candidate.Values["COL_OF_LEETER"]);
        Assert.Equal("Accepted",Assert.Single(plan.Dispositions,d=>d.SourceRowId==source.SourceRowId).Status);
        AssertOriginalColumns(source,candidate,package.Scope.Section);
    }

    [Theory]
    [Trait("CaseId", "R11")]
    [InlineData("Y", "對內招生", "一般系所")]
    [InlineData("Y", "", "特殊專班")]
    [InlineData("N", "對內招生", "特殊專班")]
    public void ProgramClassificationDoesNotIntroduceAnImportExclusion(string status,string additional,string category)
    {
        var package=ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(),"學制",new()
        { ["學制狀態"]=status,["系統補充"]=additional,["單位類別"]=category });
        var source=package.Tables.Single(t=>t.Schema.Name=="學制").Rows.Single();
        var plan=ImportProjectionTests.Plan(package);
        var candidate=Assert.Single(plan.Candidates,c=>c.Table=="SYS_B_DEP_DET");
        Assert.Equal(status,candidate.Values["STATUS"]);
        Assert.Equal(additional,candidate.Values["Additional"]);
        Assert.Equal(category,candidate.Values["SchoolSystemType"]);
        Assert.Equal("Accepted",Assert.Single(plan.Dispositions,d=>d.SourceRowId==source.SourceRowId).Status);
        AssertOriginalColumns(source,candidate,package.Scope.Section);
    }

    internal static void AssertOriginalColumns(StandardSourceRow source,DatabaseCandidate candidate,string section)
    {
        var refs=ImportCandidateTests.References();
        var fields=source.Schema.Headers.Select((h,i)=>(h,v:source.Values[i]??"")).ToDictionary(p=>p.h,p=>p.v);
        var original=LegacyProjection.Project(source.Schema.Name,candidate.Table,fields,source.Provider,section,
            new(refs.PeriodKey,refs.Cities.Select(c=>(c.Name,c.Id)).ToArray(),
                refs.Systems.Select(s=>(s.Key,s.HigherEducationCode!,s.TechnicalEducationCode!)).ToArray()),"Y");
        var expected=ProjectionCompatibility.ExpectedBusinessValues(candidate.Table,fields,original).Values;
        foreach(var name in expected.Keys.Union(candidate.Values.Keys).Where(ProjectionCompatibility.IsBusinessColumn))
            Assert.Equal(Convert.ToString(expected.GetValueOrDefault(name),CultureInfo.InvariantCulture),
                Convert.ToString(candidate.Values.GetValueOrDefault(name),CultureInfo.InvariantCulture));
    }
}
