using System.Text.Json;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.TestSupport;

namespace IPWeb.Ulist.UnitTests;

public sealed class ImportAcceptanceBoundaryTests
{
    /// Given：有效套件的父ID唯一，教師來源重複但各有獨立身份。
    /// When：母子表及同表來源列皆反轉，重新產生候選。
    /// Then：業務欄值、父參照、來源處置及問題重複基數不變。
    /// 原碼依首筆取父的重複父ID不在此順序不變情境內。
    [Fact]
    [Trait("CaseId", "R03")]
    public void ChildTablesBeforeParentsDoNotChangeValuesRelationsOrDispositions()
    {
        var package = ImportProjectionTests.ValidFixture();
        var original = ImportProjectionTests.Plan(package);
        var reversed = package with
        {
            Tables = package.Tables.Reverse().Select(t => new StandardSourceTable(t.Schema, t.Rows.Reverse().ToArray())).ToArray()
        };

        var actual = ImportProjectionTests.Plan(reversed);

        // 交易配置鍵及錯誤流水token沒有順序契約；比較其餘全部業務欄位與來源參照。
        static string[] Values(ImportCandidatePlan plan) => plan.Candidates.Select(c => JsonSerializer.Serialize(new
        {
            c.SourceRowId, c.Table,
            Values = c.Values.Where(p => c.Table != "SBR_IMPORT_ERROR" || p.Key != c.KeyColumn)
                .OrderBy(p => p.Key, StringComparer.Ordinal).ToArray()
        })).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(Values(original), Values(actual));
        Assert.Equal(original.Dispositions.OrderBy(d => d.SourceRowId), actual.Dispositions.OrderBy(d => d.SourceRowId));
        Assert.Equal(original.Issues.Select(i => JsonSerializer.Serialize(i)).Order(StringComparer.Ordinal),
            actual.Issues.Select(i => JsonSerializer.Serialize(i)).Order(StringComparer.Ordinal));
        var department = package.Tables.Single(t => t.Schema.Name == "學系").Rows.Single();
        var teachers = package.Tables.Single(t => t.Schema.Name == "系聘教師").Rows;
        Assert.Equal(2, teachers.Count);
        foreach (var source in teachers)
        {
            var relation = Assert.Single(actual.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == "SYS_B_DEP_TEA");
            Assert.Equal(new CandidateKey(department.SourceRowId + ":department"), relation.Values["DEPARTMENT_KEY"]);
            Assert.Equal(new CandidateKey(source.SourceRowId + ":teacher"), relation.Values["TEACHER_KEY"]);
        }
    }

    [Theory]
    [Trait("CaseId", "R09")]
    [InlineData("行政主管", "校長", "President")]
    [InlineData("行政主管", "副校長", "V_President")]
    [InlineData("行政主管", "副校長兼校長", "V_President")]
    [InlineData("行政主管", "主任", "Manager")]
    [InlineData("行政教師", "", "Teacher")]
    [InlineData("院聘教師", "", "Teacher")]
    [InlineData("系聘教師", "", "Teacher")]
    public void EverySourceHasOneRoleBeforeStorageAndMatchesOriginalQuality(string sheet, string title, string expected)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), sheet,
            new() { ["職稱"] = title, ["教師姓名"] = "測試人員" });
        var plan = ImportProjectionTests.Plan(package);
        foreach (var source in package.Tables.Single(t => t.Schema.Name == sheet).Rows)
        {
            var candidate = Assert.Single(plan.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == "SYS_B_TEACHER");
            Assert.Equal(expected, candidate.Values["TEACHER_TYPE"]);
            Assert.Equal("Accepted", Assert.Single(plan.Dispositions, d => d.SourceRowId == source.SourceRowId).Status);
        }
        var comparison = QualityComparison.Compare(package, plan, ImportCandidateTests.References(), ImportCandidateTests.Campuses(package));
        Assert.Empty(comparison.Mismatches);
    }

    [Theory]
    [Trait("CaseId", "R07")]
    [InlineData("Y", "", 2, "Included")]
    [InlineData("Y", "不分系", 2, "ExcludedUndeclaredDepartment")]
    [InlineData("N", "", 0, "Included")]
    [InlineData("?", "", 0, "Included")]
    public void FractionalDurationAndUnknownRecruitmentKeepOriginalIssuesAndEligibility(string status, string additional, int count, string eligibility)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), "學制", new()
        {
            ["一般修業年限"] = "3.5", ["最高修業年限"] = "4", ["畢業學分"] = "0",
            ["學制狀態"] = status, ["備註"] = "", ["系統補充"] = additional
        });
        var plan = ImportProjectionTests.Plan(package);
        var program = Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEP_DET");
        Assert.Equal(3.5m, program.Values["REQUIRED_YEAR"]);
        Assert.Equal(status, program.Values["STATUS"]);
        Assert.Equal(count, plan.Issues.Count(i => i.Code == "UL-R11"));
        Assert.All(plan.Issues.Where(i => i.Code == "UL-R11"), i => Assert.Equal(eligibility, i.ReportEligibility));
        Assert.Contains(plan.Issues, i => i.Code == "Storage.DecimalRounding" && i.Column == "REQUIRED_YEAR");
        var comparison = QualityComparison.Compare(package, plan, ImportCandidateTests.References(), ImportCandidateTests.Campuses(package));
        Assert.Empty(comparison.Mismatches);
    }
}
