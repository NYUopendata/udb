using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class LegacyQualityTests
{
    /// Given：學校簡史含「#」與「<br>」，沿革、校區、學院及所有人員表均為明示空表。
    /// When：對這所學校建立匯入品質結果。
    /// Then：保留原碼八筆錯誤，另依核定規則各加一筆「無校本部」與「學校無任何師資」。
    [Fact]
    public void R04_SchoolWithoutChildrenKeepsBothCampusMessagesAndOriginalCommentChecks()
    {
        var p=ImportCandidateTests.Change(ImportCandidateTests.Fixture(),"學校",new(){["學校簡史"]="#<br>"});
        var school=p.Tables.Single(t=>t.Schema.Name=="學校").Rows.Single();
        p=p with { Tables=p.Tables.Select(t=>t.Schema.Name=="學校" ? t : new StandardSourceTable(t.Schema,[])).ToArray(),
            Origins=p.Origins.Where(x=>x.Key==school.SourceRowId).ToDictionary(x=>x.Key,x=>x.Value) };
        var references=ImportCandidateTests.References();var campuses=ImportCandidateTests.Campuses(p);
        var plan=new ImportCandidatePlanner(new ImportStorageContract()).Build(p,references,campuses,DateTimeOffset.UnixEpoch);
        var comparison=QualityComparison.Compare(p,plan,references,campuses);
        Assert.Empty(comparison.Mismatches);
        Assert.Equal(8,comparison.OriginalIssueCount);
        Assert.Equal(10,comparison.ExpectedIssueCount);
        Assert.Contains(comparison.ExpectedIssues,i=>i.Message=="無校區資料");
        Assert.Contains(comparison.ExpectedIssues,i=>i.Message=="學校無任何校區");
        Assert.DoesNotContain(plan.Candidates,c=>c.Table=="SYS_B_UNIVERSITY_AREA");
        Assert.Single(comparison.ExpectedIssues,i=>i.Message=="無校本部");
        Assert.All(comparison.ExpectedIssues,i=>Assert.Equal("",i.DataKeyToken));
        Assert.Equal(1,comparison.ApprovedDifferences["ApprovedMainCampusRequired"]);
        Assert.Single(comparison.ExpectedIssues,i=>i.Message=="學校無任何師資");
        Assert.Equal(1,comparison.ApprovedDifferences["ApprovedUniversityTeacherRequired"]);
    }

    /// Given：主管姓名含問號、校區五碼郵遞區號、學制三數值為零且明示Y／N狀態，兩筆相同教師來源。
    /// When：對已選入正常資料的物件執行新版品質規則。
    /// Then：錯誤欄位與重複次數符合原 Form 迴圈，另套明訂六碼及35字當量例外。
    [Theory]
    [InlineData(false,"Y","工程學院",0,0)]
    [InlineData(true,"Y","工程學院",1,1)]
    [InlineData(true,"N","工程學院",0,0)]
    [InlineData(true,"Y","不分院",1,0)]
    public void R01_R04_R08_QualityMatchesOriginalBranchesAndRepeatedIssues(bool presidents,string status,string college,int missingDepartment,int missingCollege)
    {
        var p=ImportCandidateTests.Change(ImportCandidateTests.Fixture(),"學制",new()
        { ["一般修業年限"]="0",["最高修業年限"]="0",["畢業學分"]="0",["學制狀態"]=status,["備註"]="",["單位類別"]="一般系所" });
        p=ImportCandidateTests.Change(p,"學系",new(){["學院名稱"]=college});
        foreach(var sheet in new[]{"行政主管","學院主管","系所主管"})
            p=ImportCandidateTests.Change(p,sheet,new(){["教師姓名"]="?",["職稱"]=presidents ? "副校長" : "主任",["電子郵件"]="invalid",
                ["電話區碼"]="02",["電話號碼"]="12345678",["傳真區碼"]="03",["傳真號碼"]="1234567",["是否代理"]="否"});
        foreach(var sheet in new[]{"行政教師","院聘教師","系聘教師"})
            p=ImportCandidateTests.Change(p,sheet,new(){["教師姓名"]="?",["學術專長"]=new string('文',35)+"?"});
        p=ImportCandidateTests.Change(p,"校區",new(){["郵遞區號"]="12345",["地址"]="地址?",["校區分類"]="分部"});
        var references=ImportCandidateTests.References();var campuses=ImportCandidateTests.Campuses(p);
        var plan=new ImportCandidatePlanner(new ImportStorageContract()).Build(p,references,campuses,DateTimeOffset.UnixEpoch);
        var comparison=QualityComparison.Compare(p,plan,references,campuses);
        Assert.Empty(comparison.Mismatches);
        Assert.Equal(7,plan.Candidates.Count(c=>c.Table=="SYS_B_TEACHER"));
        Assert.True(comparison.IndependentTeacherDuplicates>0);
        Assert.Equal(1,comparison.ApprovedDifferences["ApprovedSixDigitPostalCode"]);
        Assert.Equal(4,comparison.ApprovedDifferences["Approved35ChineseEquivalent"]);
        Assert.Equal(2,comparison.ApprovedDifferences["ApprovedCollegeTeacherQuality"]);
        Assert.Equal(status=="Y" ? 6 : 0,comparison.ExpectedIssues.Count(i=>i.Kind=="ERROR_DEP_DET"));
        Assert.Equal(missingDepartment,comparison.ExpectedIssues.Count(i=>i.Kind=="ERROR_DEP_M"));
        Assert.Equal(missingCollege,comparison.ExpectedIssues.Count(i=>i.Kind=="ERROR_COL_M"));
        Assert.Equal(2,comparison.ExpectedIssues.Count(i=>i.Message=="學院主管姓名亂碼"));
        if(presidents) Assert.Equal(7,comparison.ApprovedDifferences["ApprovedPresidentQuality"]);
        Assert.Single(comparison.ExpectedIssues,i=>i.Message=="無校本部");
        Assert.Equal(1,comparison.ApprovedDifferences["ApprovedMainCampusRequired"]);
    }
}
