using IPWeb.AccountingImport.Cli.CommandLine;
using IPWeb.AccountingImport.Cli.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherPrivateUniversityBackPayContractTests
{
    private readonly TeacherPrivateUniversityBackPayContractBoundary _boundary = new();

    [Fact]
    public void T18_RED_01_approved_source_contract_is_accepted()
        => Assert.True(_boundary.VerifyNormalizedContract(
            TeacherPrivateUniversityBackPayContractBoundary.ApprovedSourceSha,
            TeacherPrivateUniversityBackPayContractBoundary.ConfigId, "工作表1",
            TeacherPrivateUniversityBackPayContractBoundary.Headers, 2, 100));

    [Theory]
    [InlineData("source")]
    [InlineData("sheet")]
    [InlineData("header")]
    [InlineData("rows")]
    public void T18_RED_02_wrong_source_contract_rejects(string defect)
    {
        var headers = TeacherPrivateUniversityBackPayContractBoundary.Headers.ToArray();
        if (defect == "header") headers[5] = "是否有積欠專任教師薪資情形";
        Assert.Throws<InvalidDataException>(() => _boundary.VerifyNormalizedContract(
            defect == "source" ? "wrong" : TeacherPrivateUniversityBackPayContractBoundary.ApprovedSourceSha,
            TeacherPrivateUniversityBackPayContractBoundary.ConfigId,
            defect == "sheet" ? "11410公開教18-1140201-1141015無" : "工作表1",
            headers, 2, defect == "rows" ? 99 : 100));
    }

    [Fact]
    public void T18_RED_03_manifest_and_lineage_are_verified()
        => Assert.True(_boundary.VerifyArtifacts(Manifest(), Report(), "config", "output", "report",
            Enumerable.Range(2, 100).ToArray()));

    [Theory]
    [InlineData("mapping")]
    [InlineData("output")]
    [InlineData("report")]
    [InlineData("source_rows")]
    public void T18_RED_04_tampered_artifact_or_lineage_rejects(string defect)
        => Assert.Throws<InvalidDataException>(() => _boundary.VerifyArtifacts(
            Manifest(), Report(), defect == "mapping" ? "wrong" : "config",
            defect == "output" ? "wrong" : "output", defect == "report" ? "wrong" : "report",
            defect == "source_rows" ? Enumerable.Range(3, 100).ToArray()
                : Enumerable.Range(2, 100).ToArray()));

    [Theory]
    [InlineData("否", "N")]
    [InlineData("是", "Y")]
    public void T18_RED_05_flag_and_four_literal_hyphens_shape_one_row(string flag, string expected)
    {
        var target = Assert.Single(_boundary.Shape(Source(8, flag), "CURRENT-1001"));
        Assert.Equal((114, "MOE", "CURRENT-1001", expected),
            (target.Year, target.DataSource, target.UniversityKey, target.BackPay));
        Assert.Equal(("-", "-", "-", "-"),
            (target.StartDate, target.LastDate, target.ImprovementDate, target.Reason));
        Assert.Equal("N", target.Active);
    }

    [Fact]
    public void T18_G3_01_religious_school_alphanumeric_code_is_valid()
    {
        var source = Source(36) with { OriginalCells = ["114", "私立", "宗教研修學院",
            "1R02", "輔仁聖博敏神學院", "否", "-", "-", "-", "-"] };
        var target = Assert.Single(_boundary.Shape(source, "CURRENT-1R02"));
        Assert.Equal("1R02", target.UniversityId);
    }

    [Theory]
    [InlineData(0, "115", "學年度")]
    [InlineData(3, "", "學校代碼")]
    [InlineData(5, "", "是否積欠專任教師薪資情形")]
    [InlineData(5, "\n■否", "是否積欠專任教師薪資情形")]
    [InlineData(6, "", "開始積欠時間")]
    [InlineData(7, "12345678901234567890", "最後積欠時間")]
    [InlineData(9, "", "欠薪理由")]
    public void T18_RED_06_invalid_cell_rejects_with_original_row_and_column(int index,
        string value, string column)
    {
        var row = Source(31);
        var cells = row.OriginalCells.ToArray(); cells[index] = value;
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.Shape(
            row with { OriginalCells = cells }, "CURRENT-1001"));
        Assert.Contains("31", ex.Message);
        Assert.Contains(column, ex.Message);
    }

    [Fact]
    public void T18_RED_07_duplicate_source_key_rejects()
    {
        var first = Source(2);
        Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [first, first with { OriginalRowNumber = 3 }], Schools()));
    }

    [Fact]
    public void T18_RED_08_missing_current_school_reference_reports_source_row()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.ReconcileSources(
            [Source(19)], new Dictionary<string, string>()));
        Assert.Contains("19", ex.Message);
    }

    [Fact]
    public void T18_RED_09_same_values_ignore_existing_active_y()
        => Assert.Equal("ignored", _boundary.ClassifyExisting(Target(), Target() with { Active = "Y" }));

    [Theory]
    [InlineData("flag")]
    [InlineData("start")]
    [InlineData("last")]
    [InlineData("improvement")]
    [InlineData("reason")]
    public void T18_RED_10_any_different_business_value_rejects(string field)
    {
        var existing = field switch
        {
            "flag" => Target() with { BackPay = "Y" },
            "start" => Target() with { StartDate = "113/1" },
            "last" => Target() with { LastDate = "113/2" },
            "improvement" => Target() with { ImprovementDate = "113/3" },
            _ => Target() with { Reason = "原因" }
        };
        Assert.Equal("rejected", _boundary.ClassifyExisting(Target(), existing));
    }

    [Fact]
    public void T18_RED_11_missing_existing_row_inserts_active_n()
        => Assert.Equal("inserted", _boundary.ClassifyExisting(Target(), null));

    [Fact]
    public void T18_RED_12_any_old_key_existing_rejects_with_both_keys()
    {
        var ex = Assert.Throws<InvalidDataException>(() => _boundary.EnsureNoOldKeyConflict(
            "1036", "CURRENT-1036", new Dictionary<string, int> { ["OLD-1036"] = 1 }));
        Assert.Contains("CURRENT-1036", ex.Message);
        Assert.Contains("OLD-1036", ex.Message);
    }

    [Fact]
    public void T18_RED_13_xlsx_issue_contains_complete_original_row_and_diagnostics()
    {
        var path = Path.Combine(Path.GetTempPath(), $"teacher18-issues-{Guid.NewGuid():N}.xlsx");
        try
        {
            Assert.True(_boundary.ProjectIssuesXlsx(path,
                [new(31, Source(31).OriginalCells, "欠薪理由", "空白", "114|MOE|CURRENT-1001", "-")]));
            Assert.True(File.Exists(path));
            using var zip = System.IO.Compression.ZipFile.OpenRead(path);
            var entry = Assert.Single(zip.Entries, e => e.FullName == "xl/worksheets/sheet1.xml");
            using var reader = new StreamReader(entry.Open());
            var xml = reader.ReadToEnd();
            Assert.Contains("東海大學", xml);
            Assert.Contains("欠薪理由", xml);
            Assert.Contains("CURRENT-1001", xml);
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void T18_RED_14_unattributed_issue_keeps_ten_original_cells_empty()
    {
        var path = Path.Combine(Path.GetTempPath(), $"teacher18-issues-{Guid.NewGuid():N}.xlsx");
        try
        {
            Assert.True(_boundary.ProjectIssuesXlsx(path,
                [new(null, [], "manifest", "雜湊不符", "", "")]));
            using var zip = System.IO.Compression.ZipFile.OpenRead(path);
            var entry = Assert.Single(zip.Entries, e => e.FullName == "xl/worksheets/sheet1.xml");
            using var reader = new StreamReader(entry.Open());
            var xml = System.Xml.Linq.XDocument.Parse(reader.ReadToEnd());
            var cells = xml.Descendants().Where(x => x.Name.LocalName == "row").Skip(1)
                .SelectMany(x => x.Elements().Where(y => y.Name.LocalName == "c")).ToArray();
            Assert.DoesNotContain(cells, x => x.Attribute("r")?.Value is "A2" or "B2" or "C2"
                or "D2" or "E2" or "F2" or "G2" or "H2" or "I2" or "J2" or "K2");
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [Fact]
    public void T18_RED_15_cli_requires_normalized_input_and_xlsx_issue_output()
    {
        var dir = Path.Combine(Path.GetTempPath(), "teacher18-red-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            var flat = Path.Combine(dir, "input.normalized.xlsx");
            var manifest = Path.Combine(dir, "input.manifest.json");
            var config = Path.Combine(dir, "mapping.json");
            var issues = Path.Combine(dir, "issues.xlsx");
            File.WriteAllText(flat, "placeholder"); File.WriteAllText(manifest, "{}");
            File.WriteAllText(config, "{}");
            using var output = new StringWriter(); using var error = new StringWriter();
            var exit = TeacherPrivateUniversityBackPayCommand.Run(
                ["teacher-private-university-back-pay", "import", "--file", flat,
                    "--manifest", manifest, "--config", config, "--target", "json",
                    "--error-output", issues], output, error);
            Assert.Equal(2, exit);
            Assert.True(File.Exists(issues));
        }
        finally { Directory.Delete(dir, recursive: true); }
    }

    private static string Manifest() => """{"schema":"ipweb.teacher.normalized-sheet.v1","configId":"teacher-private-university-back-pay-114-moe","sourceSha256":"0a38f364ac6e83b8f8113654a192d4a4c5786fa7ddb073c12670db21349a4203","sourceSheet":"工作表1","configSha256":"config","outputSha256":"output","validationReportSha256":"report","dataRowCount":100,"sourceRowMapping":{"kind":"contiguous","sourceStartRow":2,"outputStartRow":2,"count":100}}""";
    private static string Report() => """{"success":true,"checks":[{"passed":true}]}""";
    private static TeacherPrivateUniversityBackPaySourceRow Source(int row, string flag = "否")
        => new(row, ["114", "私立", "一般大學", "1001", "東海大學", flag, "-", "-", "-", "-"]);
    private static Dictionary<string, string> Schools() => new() { ["1001"] = "CURRENT-1001" };
    private static TeacherPrivateUniversityBackPayTargetRow Target()
        => new(1, 114, "MOE", "1001", "CURRENT-1001", "N", "-", "-", "-", "-", "N");
}
