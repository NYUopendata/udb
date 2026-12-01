using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class TeacherStorageVocabularyTests
{
    [Theory]
    [InlineData("教授")]
    [InlineData("副教授")]
    [InlineData("86年03月21日前之助教")]
    [InlineData("無")]
    [InlineData("軍護教師")]
    // User decision 2026-12-01: labels outside the RANK dictionary keep the source text; never merged into 無
    // (the 113/114 hand-written UPDATE turned them into 無 and lost the rank).
    [InlineData("實習指導教師")]
    [InlineData("助教")]
    [InlineData("部派護理教師")]
    [InlineData("教官")]
    public void StoredRankKeepsSourceLabelForChineseConsumerDictionary(string rank)
    {
        var p = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "系聘教師", new() { ["聘書職級"] = rank });
        var plan = ImportProjectionTests.Plan(p);
        var ids = p.Tables.Single(t => t.Schema.Name == "系聘教師").Rows.Select(r => r.SourceRowId).ToHashSet();
        var candidates = plan.Candidates.Where(c => c.Table == "SYS_B_TEACHER" && ids.Contains(c.SourceRowId)).ToArray();
        Assert.Equal(ids.Count, candidates.Length);
        Assert.All(candidates, c => { Assert.Equal(rank, c.Values["RANK"]); Assert.Equal("教師", c.Values["JOB_TITLE"]); });
    }
    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData(" ")] [InlineData("NULL")] [InlineData("null")] [InlineData("-")]
    public void MissingRankIsStoredAsNoneInNormalAndWrongCandidates_U25(string? rank)
    {
        foreach (var wrong in new[] { false, true })
        {
            var changes = new Dictionary<string, string?> { ["聘書職級"] = rank };
            if (wrong) changes["校庫學系唯一識別碼"] = "missing";
            var p = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "系聘教師", changes);
            var ids = p.Tables.Single(t => t.Schema.Name == "系聘教師").Rows.Select(r => r.SourceRowId).ToHashSet();
            var rows = ImportProjectionTests.Plan(p).Candidates.Where(c => ids.Contains(c.SourceRowId) &&
                c.Table == (wrong ? "SYS_B_TEACHER_WRONG" : "SYS_B_TEACHER")).ToArray();
            Assert.Equal(ids.Count, rows.Length);
            Assert.All(rows, c => Assert.Equal("無", c.Values["RANK"]));
        }
    }
    [Fact]
    public void RejectedParentRetainsTeacherTitleAndUnmappedRankInWrongTable()
    {
        var p = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "系聘教師", new()
        { ["校庫學系唯一識別碼"] = "missing", ["聘書職級"] = "無" });
        var plan = ImportProjectionTests.Plan(p);
        var rows = plan.Candidates.Where(c => c.Table == "SYS_B_TEACHER_WRONG").ToArray();
        Assert.Equal(2, rows.Length);
        Assert.All(rows, c => { Assert.Equal("無", c.Values["RANK"]); Assert.Equal("教師", c.Values["JOB_TITLE"]); });
    }
    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData(" ")] [InlineData("NULL")] [InlineData("-")]
    public void ManagerMustSupplyTitleAndCannotUseMissingMarker(string? title)
    {
        var p = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "行政主管", new() { ["職稱"] = title });
        var id = p.Tables.Single(t => t.Schema.Name == "行政主管").Rows.Single().SourceRowId;
        var plan = ImportProjectionTests.Plan(p);
        Assert.DoesNotContain(plan.Candidates, c => c.SourceRowId == id);
        Assert.Contains(plan.Issues, i => i.SourceRowId == id && i.Code == "JobTitle.Required" && i.Disposition == "Rejected");
    }
    [Theory]
    [InlineData("校長", "President")]
    [InlineData("副校長", "V_President")]
    [InlineData("主任", "Manager")]
    [InlineData("代理校長", "President")]
    [InlineData("學術副校長", "V_President")]
    [InlineData("副校長兼校長", "V_President")]
    public void ManagerSourceTitleAndRoleAreSeparate(string title, string role)
    {
        var p = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "行政主管", new()
        { ["職稱"] = title, ["聘書職級"] = "教授" });
        var id = p.Tables.Single(t => t.Schema.Name == "行政主管").Rows.Single().SourceRowId;
        var c = Assert.Single(ImportProjectionTests.Plan(p).Candidates, c => c.Table == "SYS_B_TEACHER" && c.SourceRowId == id);
        Assert.Equal(title, c.Values["JOB_TITLE"]); Assert.Equal(role, c.Values["TEACHER_TYPE"]); Assert.Equal("教授", c.Values["RANK"]);
    }
}
