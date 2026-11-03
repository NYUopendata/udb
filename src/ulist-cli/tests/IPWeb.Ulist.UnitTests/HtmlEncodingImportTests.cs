using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;

namespace IPWeb.Ulist.UnitTests;

public sealed class HtmlEncodingImportTests
{
    [Theory]
    [InlineData("amp;", true)]
    [InlineData("#123;", true)]
    [InlineData("&amp;", true)]
    [InlineData("&nbsp;", true)]
    [InlineData("&#123;", true)]
    [InlineData("&#x4E00;", true)]
    [InlineData("&#X4e00;", true)]
    [InlineData("&AMP;", true)]
    [InlineData("&CounterClockwiseContourIntegral;", true)]
    [InlineData("&amp;lt;", true)]
    [InlineData("研究 & 服務", false)]
    [InlineData("<b>研究</b>", false)]
    [InlineData("https://example.test/?a=1&b=2", false)]
    [InlineData("中文；", false)]
    [InlineData("-", false)]
    [InlineData(null, false)]
    public void EncodingsRejectTheSourceWithoutDecodingOrdinaryText(string? value, bool rejected)
    {
        var p = ChangeFirst(ImportCandidateTests.Fixture(), "行政單位", new() { ["單位名稱"] = value });
        var row = p.Tables.Single(t => t.Schema.Name == "行政單位").Rows[0];
        var plan = Build(p);
        Assert.Equal(rejected ? 1 : 0, plan.Issues.Count(i => i.SourceRowId == row.SourceRowId && i.Code == "UL-R26"));
        Assert.Equal(value, row["單位名稱"]);
        if (rejected)
        {
            Assert.Equal("Rejected", Assert.Single(plan.Dispositions, d => d.SourceRowId == row.SourceRowId).Status);
            Assert.DoesNotContain(plan.Candidates, c => c.SourceRowId == row.SourceRowId);
        }
    }

    [Fact]
    public void EveryStandardColumnIsCheckedBeforeConversionAndProjection()
    {
        var fixture = ImportCandidateTests.Fixture();
        var checkedColumns = 0;
        foreach (var table in fixture.Tables)
        foreach (var column in table.Schema.Headers)
        {
            var p = ChangeFirst(fixture, table.Schema.Name, new() { [column] = "&amp;" });
            var row = p.Tables.Single(t => t.Schema.Name == table.Schema.Name).Rows[0];
            var plan = Build(p);
            Assert.Contains(plan.Issues, i => i.SourceRowId == row.SourceRowId && i.Column == column && i.Code == "UL-R26" && i.Disposition == "Rejected");
            Assert.DoesNotContain(plan.Candidates, c => c.SourceRowId == row.SourceRowId);
            Assert.Equal("Rejected", Assert.Single(plan.Dispositions, d => d.SourceRowId == row.SourceRowId).Status);
            checkedColumns++;
        }
        Assert.Equal(new StandardWorkbookContract().Sheets.Sum(s => s.Headers.Count), checkedColumns);
    }

    [Fact]
    public void EveryOffendingFieldIsReportedBeforeOtherFieldParsingFails()
    {
        var p = ChangeFirst(ImportCandidateTests.Fixture(), "學制", new()
        { ["最高修業年限"] = "&#123;", ["畢業學分"] = "&amp;", ["備註"] = "amp; amp;" });
        var row = p.Tables.Single(t => t.Schema.Name == "學制").Rows[0];
        var issues = Build(p).Issues.Where(i => i.SourceRowId == row.SourceRowId && i.Code == "UL-R26").ToArray();
        Assert.Equal(new[] { "備註", "最高修業年限", "畢業學分" }.Order(), issues.Select(i => i.Column).Order());
        Assert.All(issues, i => Assert.Equal("Rejected", i.Disposition));
    }

    [Fact]
    public void RejectedSchoolCannotProduceNormalChildrenOrOrphanQualityRows()
    {
        var p = ChangeFirst(ImportCandidateTests.Fixture(), "學校", new() { ["學校中文名稱"] = "示範&amp;學校" });
        var plan = Build(p);
        Assert.Single(plan.Issues, i => i.Code == "UL-R26");
        Assert.All(plan.Candidates, c => Assert.EndsWith("_WRONG", c.Table));
    }

    [Fact]
    public void ReusedParentCannotHideEncodedFieldsInALaterSourceRow()
    {
        var p = ImportCandidateTests.Fixture();
        var table = p.Tables.Single(t => t.Schema.Name == "學系");
        var first = table.Rows[0];
        const string id = "reused-department-with-encoding";
        var row = new StandardSourceRow(table.Schema, table.Rows.Max(r => r.RowNumber) + 1,
            table.Schema.Headers.Select((h, i) => h switch
            { "來源列識別碼" => id, "學系名稱" => "&amp;", _ => first.Values[i] }));
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        origins[id] = origins[first.SourceRowId] with { SourceRowId = id, StandardRow = row.RowNumber };
        p = p with { Tables = p.Tables.Select(t => t == table ? new StandardSourceTable(t.Schema, [..t.Rows, row]) : t).ToArray(), Origins = origins };
        var plan = Build(p);
        Assert.Equal("Rejected", Assert.Single(plan.Dispositions, d => d.SourceRowId == id).Status);
        Assert.Single(plan.Issues, i => i.SourceRowId == id && i.Code == "UL-R26");
        Assert.Single(plan.Candidates, c => c.Table == "SYS_B_DEPARTMENT" && c.SourceRowId == first.SourceRowId);
    }

    private static VerifiedImportPackage ChangeFirst(VerifiedImportPackage p, string sheet, Dictionary<string, string?> changes)
    {
        var table = p.Tables.Single(t => t.Schema.Name == sheet);
        if (table.Rows.Count == 0)
        {
            var school = p.Tables.Single(t => t.Schema.Name == "學校").Rows[0];
            var synthetic = new StandardSourceRow(table.Schema, 2, table.Schema.Headers.Select(h => h switch
            {
                "來源列識別碼" => "synthetic-" + sheet,
                "學校沿革" => "創校", "年月" => "2000/01",
                _ => school.Schema.Headers.Contains(h) ? school[h] : ""
            }));
            var addedOrigins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
            addedOrigins[synthetic.SourceRowId] = new(synthetic.SourceRowId, synthetic.Provider, "synthetic", sheet, 2, sheet, 2, "emitted", []);
            p = p with { Tables = p.Tables.Select(t => t == table ? new StandardSourceTable(t.Schema, [synthetic]) : t).ToArray(), Origins = addedOrigins };
            table = p.Tables.Single(t => t.Schema.Name == sheet);
        }
        var old = table.Rows[0];
        var row = new StandardSourceRow(old.Schema, old.RowNumber,
            old.Schema.Headers.Select((h, i) => changes.GetValueOrDefault(h, old.Values[i])));
        var origins = p.Origins.ToDictionary(x => x.Key, x => x.Value);
        var origin = origins[old.SourceRowId];
        origins.Remove(old.SourceRowId);
        origins[row.SourceRowId] = origin with { SourceRowId = row.SourceRowId };
        return p with { Tables = p.Tables.Select(t => t == table ? new StandardSourceTable(t.Schema, [row, ..t.Rows.Skip(1)]) : t).ToArray(), Origins = origins };
    }
    private static ImportCandidatePlan Build(VerifiedImportPackage p) => new ImportCandidatePlanner(new ImportStorageContract())
        .Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch);
}
