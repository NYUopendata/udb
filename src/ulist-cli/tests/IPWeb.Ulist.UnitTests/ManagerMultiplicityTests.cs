using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.UnitTests;

public sealed class ManagerMultiplicityTests
{
    /// Given：同校、同單位有13筆主管，姓名及外部人員ID相同，來源列各自獨立。
    /// When：依實際儲存schema建立匯入候選。
    /// Then：13筆主管及對應關係全部保留，各有獨立鍵；不套用文件中的12位限制。
    [Theory]
    [Trait("CaseId", "R12")]
    [Trait("CaseId", "R02")]
    [InlineData("行政主管", "SYS_B_UNI_TEA")]
    [InlineData("學院主管", "SYS_B_COL_TEA")]
    [InlineData("系所主管", "SYS_B_DEP_TEA")]
    public void ThirteenIdenticalManagersKeepIndependentCandidatesAndRelations(string sheet, string relationTable)
    {
        var package = ImportCandidateTests.Change(ImportProjectionTests.ValidFixture(), sheet,
            new() { ["教師姓名"] = "測試主管", ["職稱"] = "主任", ["校庫人員唯一識別碼"] = "same-person" });
        var template = package.Tables.Single(t => t.Schema.Name == sheet).Rows.Single();
        var origin = package.Origins[template.SourceRowId];
        var rows = Enumerable.Range(0, 13).Select(i => new StandardSourceRow(template.Schema, i + 2,
            template.Schema.Headers.Select((h, c) => h == "來源列識別碼" ? $"manager-{i:D2}" : template.Values[c]))).ToArray();
        var origins = package.Origins.Where(p => p.Key != template.SourceRowId).ToDictionary(p => p.Key, p => p.Value);
        foreach (var row in rows)
            origins.Add(row.SourceRowId, origin with { SourceRowId = row.SourceRowId, SourceRow = row.RowNumber, StandardRow = row.RowNumber });
        package = package with
        {
            Tables = package.Tables.Select(t => t.Schema.Name == sheet ? new StandardSourceTable(t.Schema, rows) : t).ToArray(),
            Origins = origins
        };

        var plan = ImportProjectionTests.Plan(package);

        Assert.Equal(package.Origins.Count, plan.Dispositions.Count);
        var keys = new HashSet<CandidateKey>();
        foreach (var source in rows)
        {
            var teacher = Assert.Single(plan.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == "SYS_B_TEACHER");
            Assert.True(keys.Add(teacher.Key));
            Assert.Equal("same-person", teacher.Values["CUSTOMIEZ_TEACHER_ID"]);
            Assert.Equal("測試主管", teacher.Values["TEACHER_NAME"]);
            Assert.Equal("Manager", teacher.Values["TEACHER_TYPE"]);
            var relation = Assert.Single(plan.Candidates, c => c.SourceRowId == source.SourceRowId && c.Table == relationTable);
            Assert.Contains(teacher.Key, relation.Values.Values.OfType<CandidateKey>());
            Assert.Equal("Accepted", Assert.Single(plan.Dispositions, d => d.SourceRowId == source.SourceRowId).Status);
        }
        Assert.Equal(13, keys.Count);
    }
}
