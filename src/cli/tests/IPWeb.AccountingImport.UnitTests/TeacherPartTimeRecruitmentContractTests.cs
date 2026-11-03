using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPartTimeRecruitmentContractTests
{
    private readonly TeacherPartTimeRecruitmentContractBoundary _boundary = new();

    [Fact]
    public void T15_RED_01_approved_flat_contract_is_accepted()
        => Assert.True(_boundary.VerifyNormalizedContract(
            TeacherPartTimeRecruitmentContractBoundary.ApprovedSourceSha,
            TeacherPartTimeRecruitmentContractBoundary.ConfigId, "工作表1",
            TeacherPartTimeRecruitmentContractBoundary.Headers, 2, 147));

    [Theory]
    [InlineData("source")]
    [InlineData("sheet")]
    [InlineData("header")]
    [InlineData("rows")]
    public void T15_RED_02_wrong_flat_contract_rejects(string defect)
    {
        var headers = TeacherPartTimeRecruitmentContractBoundary.Headers.ToArray();
        if (defect == "header") headers[5] = "公告小計";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            defect == "source" ? "wrong" : TeacherPartTimeRecruitmentContractBoundary.ApprovedSourceSha,
            TeacherPartTimeRecruitmentContractBoundary.ConfigId,
            defect == "sheet" ? "114-教15" : "工作表1", headers, 2,
            defect == "rows" ? 146 : 147));
    }

    [Fact]
    public void T15_RED_03_manifest_report_and_source_rows_are_verified()
    {
        var manifest = """{"schema":"ipweb.teacher.normalized-sheet.v1","configId":"teacher-part-time-recruitment-114-moe","sourceSha256":"494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c","sourceSheet":"工作表1","configSha256":"config","outputSha256":"output","validationReportSha256":"report","dataRowCount":147,"sourceRowMapping":{"kind":"contiguous","sourceStartRow":2,"outputStartRow":2,"count":147}}""";
        var report = """{"success":true,"checks":[{"passed":true}]}""";
        Assert.True(_boundary.VerifyArtifactContract(manifest, report, "config", "output", "report",
            Enumerable.Range(2, 147).ToArray()));
    }

    [Theory]
    [InlineData("mapping")]
    [InlineData("output")]
    [InlineData("report")]
    [InlineData("source_rows")]
    public void T15_RED_03B_tampered_artifact_or_lineage_rejects(string defect)
    {
        var manifest = """{"schema":"ipweb.teacher.normalized-sheet.v1","configId":"teacher-part-time-recruitment-114-moe","sourceSha256":"494c45288f94d18e919ddc801a873b5cb84a4be489531276b4ede23b65a5603c","sourceSheet":"工作表1","configSha256":"config","outputSha256":"output","validationReportSha256":"report","dataRowCount":147,"sourceRowMapping":{"kind":"contiguous","sourceStartRow":2,"outputStartRow":2,"count":147}}""";
        var report = """{"success":true,"checks":[{"passed":true}]}""";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifactContract(manifest, report,
            defect == "mapping" ? "wrong" : "config", defect == "output" ? "wrong" : "output",
            defect == "report" ? "wrong" : "report",
            defect == "source_rows" ? Enumerable.Range(3, 147).ToArray() : Enumerable.Range(2, 147).ToArray()));
    }

    [Fact]
    public void T15_RED_04_school_expands_six_situation_major_job_targets()
    {
        var rows = _boundary.Shape(Source(2), "00001820B2E6");
        Assert.Equal(6, rows.Count);
        Assert.Equal(["fired:Y", "fired:N", "rehired:Y", "rehired:N", "new:Y", "new:N"],
            rows.Select(x => x.Situation + ":" + x.MajorJob));
        Assert.Equal([152, 29, 207, 110, 149, 0], rows.Select(x => x.Count));
        Assert.All(rows, x => { Assert.Equal(114, x.Year); Assert.Equal("MOE", x.DataSource);
            Assert.Equal("00001820B2E6", x.UniversityKey); Assert.Equal("N", x.Active); });
    }

    [Theory]
    [InlineData(5, "")]
    [InlineData(6, "1.5")]
    [InlineData(7, "-1")]
    [InlineData(8, "2147483648")]
    public void T15_RED_05_bad_count_rejects_with_original_row_and_column(int index, string bad)
    {
        var row = Source(19);
        var cells = row.OriginalCells.ToArray(); cells[index] = bad;
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.Shape(row with { OriginalCells = cells }, "00001820B2E6"));
        Assert.Contains("19", ex.Message);
        Assert.Contains(TeacherPartTimeRecruitmentContractBoundary.Headers[index], ex.Message);
    }

    [Fact]
    public void T15_RED_06_duplicate_source_school_rejects()
    {
        var row = Source(2);
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [row, row with { OriginalRowNumber = 3 }],
            new Dictionary<string, string> { ["0001"] = "00001820B2E6" }));
    }

    [Fact]
    public void T15_RED_06B_wrong_year_rejects_with_source_row()
    {
        var row = Source(27); var cells = row.OriginalCells.ToArray(); cells[0] = "113";
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.Shape(row with { OriginalCells = cells }, "00001820B2E6"));
        Assert.Contains("27", ex.Message);
        Assert.Contains("學年度", ex.Message);
    }

    [Fact]
    public void T15_RED_07_missing_school_reference_reports_original_row()
    {
        var ex = Assert.Throws<InvalidDataException>(() =>
            _boundary.ReconcileSources([Source(19)], new Dictionary<string, string>()));
        Assert.Contains("19", ex.Message);
    }

    [Fact]
    public void T15_RED_08_same_count_ignores_existing_active_y()
    {
        var row = Target();
        Assert.Equal("ignored", _boundary.ClassifyExisting(row, row with { Active = "Y" }));
    }

    [Fact]
    public void T15_RED_09_different_count_rejects_existing_key()
    {
        var row = Target();
        Assert.Equal("rejected", _boundary.ClassifyExisting(row, row with { Count = 999 }));
    }

    [Fact]
    public void T15_RED_10_old_key_conflict_reports_both_keys_and_count()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.EnsureNoOldKeyConflict(
            "0007", "00001820B2E6", new Dictionary<string, int> { ["0000000A4983"] = 6 }));
        Assert.Contains("00001820B2E6", ex.Message);
        Assert.Contains("0000000A4983", ex.Message);
        Assert.Contains("6", ex.Message);
    }

    [Fact]
    public void T15_RED_11_issue_csv_preserves_raw_value_and_header()
    {
        var csv = _boundary.ProjectIssuesCsv([new(19, "0007", "具本職不予再聘人數", "1,2", "非整數")]);
        Assert.StartsWith("source_row,university_id,column_name,raw_value,reason", csv);
        Assert.Contains("19,0007,具本職不予再聘人數,\"1,2\",非整數", csv);
    }

    private static TeacherPartTimeRecruitmentSourceRow Source(int sourceRow) => new(sourceRow,
        ["114", "公立", "一般大學", "0001", "國立政治大學", "152", "29", "207", "110", "149", "0"]);

    private static TeacherPartTimeRecruitmentTargetRow Target() =>
        new(1, 114, "MOE", "0007", "00001820B2E6", "fired", "Y", 310, "N");
}
