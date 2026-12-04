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

    [Theory]
    [Trait("CaseId", "R14")]
    [InlineData("行政單位", "SYS_B_UNIT")]
    [InlineData("學系", "SYS_B_DEPARTMENT")]
    [InlineData("學制", "SYS_B_DEP_DET")]
    public void NonemptyFieldsFromPythonHedbPackageKeepOriginalProjection(string sheet,string table)
    {
        var root=Path.Combine(AppContext.BaseDirectory,"Fixtures","nonempty-fields-package");
        var package=new IPWeb.Ulist.Infrastructure.StandardImportPackageReader().Read(Path.Combine(root,"standard.xlsx"),
            Path.Combine(root,"manifest.json"),new(114,1,"third","synthetic-nonempty-fields"));
        var refs=ImportCandidateTests.References();
        var plan=new ImportCandidatePlanner(new IPWeb.Ulist.Infrastructure.ImportStorageContract()).Build(package,refs,
            new(new(114,1,"second",refs.PeriodKey,[]),[],[]),DateTimeOffset.UnixEpoch);
        var row=Assert.Single(package.Tables.Single(t=>t.Schema.Name==sheet).Rows);
        Assert.Equal("Accepted",Assert.Single(plan.Dispositions,d=>d.SourceRowId==row.SourceRowId).Status);
        var candidate=Assert.Single(plan.Candidates,c=>c.SourceRowId==row.SourceRowId && c.Table==table);
        AssertOriginalColumns(row,candidate,"third");
        if(sheet=="學制")
        {Assert.Equal("不分系",candidate.Values["Additional"]);Assert.Equal("院設班別",candidate.Values["SchoolSystemType"]);}
        else
        {
            Assert.Equal(sheet=="行政單位"?"991":"992",row.Text("傳真分機"));
            Assert.Equal(sheet=="行政單位"?"011":"012",candidate.Values["EXTENSION"]);
            Assert.DoesNotContain(candidate.Values.Values,v=>Equals(v,"991") || Equals(v,"992"));
            if(sheet=="學系")
            {
                Assert.Equal("對內招生",row.Text("系統補充"));Assert.Equal("特殊專班",row.Text("單位類別"));
                Assert.False(candidate.Values.ContainsKey("Additional"));Assert.False(candidate.Values.ContainsKey("SchoolSystemType"));
            }
        }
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
