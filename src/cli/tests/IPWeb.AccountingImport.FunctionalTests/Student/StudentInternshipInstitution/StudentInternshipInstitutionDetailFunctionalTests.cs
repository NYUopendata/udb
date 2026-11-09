using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed partial class StudentInternshipInstitutionDetailFunctionalTests
{
    private static readonly string[] Headers = ["學年度", "學校代碼", "學系代碼", "學系名稱", "學制名稱", "實習機構行業別", "實習機構數", "投保勞保", "投保校外實習保險", "投保兩者皆有", "投保兩者皆無", "待遇工資", "待遇獎學金", "待遇津貼", "待遇無"];

    [Fact]
    public void Detail_groups_repeated_rows_and_preserves_all_canonical_cells_in_default_diagnostics()
    {
        var row = Row("", " -2 ");
        row[8] = "NULL";
        var request = Fixture([row, row]);
        var persistence = new Persistence();
        var schools = new Schools();
        var systems = new Systems();
        var outcome = StudentInternshipInstitutionImporter.CreateDefault(persistence, schools, systems).Import(request);
        Assert.True(outcome.Success);
        Assert.Equal(2, outcome.SourceRowCount);
        Assert.Equal(9, outcome.PreparedRowCount);
        Assert.Equal(1, schools.Calls);
        Assert.Equal(1, systems.Calls);
        Assert.Equal(0, Assert.Single(persistence.Plan!.InstitutionRows).Count);
        Assert.Equal(-4, persistence.Plan.EquityRows[0].Count);
        Assert.Equal(0, persistence.Plan.EquityRows[1].Count);
        Assert.Equal(new[] { 2, 3 }, Assert.Single(outcome.SourceGroups).SourceRows);
        Assert.Equal(6, outcome.DiagnosticCount);
        using var diagnostics = JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        var rows = diagnostics.RootElement.GetProperty("rows").EnumerateArray().ToArray();
        Assert.All(rows, item => Assert.Equal(row, item.GetProperty("originalCells").EnumerateArray().Select(cell => cell.GetString())));
        Assert.Contains(rows, item => item.GetProperty("reason").GetString() == "LegacyNegativeValuePreserved" && item.GetProperty("importedValue").GetInt32() == -2);
    }

    [Theory]
    [InlineData("1,000")]
    [InlineData("2147483648")]
    [InlineData("1.5")]
    public void Detail_failed_integer_parse_matches_legacy_zero_with_original_value_warning(string raw)
    {
        var persistence = new Persistence();
        var outcome = Import(Fixture([Row("0", raw)]), persistence);
        Assert.True(outcome.Success);
        Assert.Equal(0, persistence.Plan!.EquityRows[0].Count);
        Assert.Equal(1, outcome.DiagnosticCount);
        using var artifact = JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        var warning = Assert.Single(artifact.RootElement.GetProperty("rows").EnumerateArray());
        Assert.Equal(raw, warning.GetProperty("originalValue").GetString());
        Assert.Equal("LegacyTryParseDefaultZero", warning.GetProperty("reason").GetString());
        Assert.Equal(0, warning.GetProperty("importedValue").GetInt32());
    }

    [Fact]
    public void Detail_multiple_negative_fields_keep_values_and_each_warning_in_same_source_row()
    {
        var row = Row("-1", "-2"); row[8] = "-3";
        var persistence = new Persistence();
        var outcome = Import(Fixture([row]), persistence);
        Assert.True(outcome.Success);
        Assert.Equal(-1, Assert.Single(persistence.Plan!.InstitutionRows).Count);
        Assert.Equal(-2, persistence.Plan.EquityRows[0].Count);
        Assert.Equal(-3, persistence.Plan.EquityRows[1].Count);
        Assert.Equal(3, outcome.DiagnosticCount);
        using var artifact = JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        Assert.All(artifact.RootElement.GetProperty("rows").EnumerateArray(), warning =>
        {
            Assert.Equal(2, warning.GetProperty("sourceRowNumber").GetInt32());
            Assert.Equal("LegacyNegativeValuePreserved", warning.GetProperty("reason").GetString());
            Assert.Equal(row, warning.GetProperty("originalCells").EnumerateArray().Select(cell => cell.GetString()));
        });
    }

    [Fact]
    public void Detail_without_diagnostics_creates_no_diagnostic_file()
    {
        var request = Fixture([Row("0", "1")]);
        var outcome = Import(request, new Persistence());
        Assert.True(outcome.Success);
        Assert.Equal(0, outcome.DiagnosticCount);
        Assert.Null(outcome.DiagnosticArtifactPath);
        Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(request.FilePath)!, Path.GetFileName(request.FilePath) + ".diagnostics.*"));
    }

    [Fact]
    public void Detail_diagnostics_survive_later_commit_failure()
    {
        var request = Fixture([Row("", "1")]);
        var outcome = Import(request, new Persistence { Fail = true });
        Assert.False(outcome.Success);
        Assert.Equal(1, outcome.DiagnosticCount);
        Assert.True(File.Exists(outcome.DiagnosticArtifactPath));
        Assert.Contains(outcome.Issues, issue => issue.Message == "simulated write failure");
        Assert.DoesNotContain(outcome.StageTraces, stage => stage.Stage == "Commit");
    }

    [Fact]
    public void Detail_group_overflow_rejects_before_write_and_exports_every_contributing_row()
    {
        var persistence = new Persistence();
        var outcome = Import(Fixture([Row("0", int.MaxValue.ToString()), Row("0", "1")]), persistence);
        Assert.False(outcome.Success);
        Assert.Null(persistence.Plan);
        Assert.Equal(new int?[] { 2, 3 }, outcome.Issues.Where(issue => issue.Code == "AggregateCountOverflow").Select(issue => issue.SourceRowNumber));
        Assert.Equal(2, outcome.DiagnosticCount);
        using var artifact = JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));
        Assert.All(artifact.RootElement.GetProperty("rows").EnumerateArray(), row => Assert.Equal(15, row.GetProperty("originalCells").GetArrayLength()));
    }

    [Fact]
    public void Detail_unknown_system_does_not_drop_source_row_or_lose_prior_warning()
    {
        var row = Row("", "1"); row[4] = "未知學制";
        var persistence = new Persistence();
        var outcome = Import(Fixture([row]), persistence);
        Assert.False(outcome.Success);
        Assert.Null(persistence.Plan);
        Assert.Equal(2, outcome.DiagnosticCount);
        Assert.Contains(outcome.Issues, issue => issue.Code == "EducationSystemLookupNotFound" && issue.SourceRowNumber == 2);
    }

    [Fact]
    public void Detail_full_business_key_keeps_different_industry_as_separate_parents()
    {
        var row = Row("0", "2"); var other = Row("0", "3"); other[5] = "其他業";
        var persistence = new Persistence();
        var outcome = Import(Fixture([row, other]), persistence);
        Assert.True(outcome.Success);
        Assert.Equal(2, persistence.Plan!.InstitutionRows.Count);
        Assert.Equal(2, persistence.Plan.InstitutionRows.Select(parent => parent.Id).Distinct().Count());
    }

    [Theory]
    [InlineData("hash")]
    [InlineData("cell")]
    [InlineData("config")]
    [InlineData("range")]
    public void Detail_rejects_manifest_or_canonical_binding_tampering(string kind)
    {
        var source = Row("0", "1"); var output = Row("0", "1");
        if (kind == "cell") output[7] = "2";
        var request = Fixture([source], [output]);
        if (kind == "hash") File.AppendAllText(request.FilePath, "tamper");
        if (kind == "config") File.AppendAllText(request.ConfigPath!, " ");
        if (kind == "range")
        {
            var text = File.ReadAllText(request.SourceManifestPath!);
            File.WriteAllText(request.SourceManifestPath!, text.Replace("\"sourceDataEndRow\":2", "\"sourceDataEndRow\":3"));
        }
        var persistence = new Persistence(); var outcome = Import(request, persistence);
        Assert.False(outcome.Success);
        Assert.Null(persistence.Plan);
        Assert.Contains(outcome.Issues, issue => issue.Code == "InvalidDetailManifest");
    }

    private static string[] Row(string institutions, string labor) => ["114", "0001", "D1", " 系所 ", "學士後第二專長學位學程(日間)", "教育業", institutions, labor, "2", "3", "4", "5", "6", "7", "8"];
    private static StudentInternshipInstitutionImportOutcome Import(StudentInternshipInstitutionImportRequest request, Persistence persistence)
        => StudentInternshipInstitutionImporter.CreateDefault(persistence, new Schools(), new Systems()).Import(request);
    private static StudentInternshipInstitutionImportRequest Fixture(string[][] sourceRows, string[][]? outputRows = null)
    {
        var source = TestWorkbookFactory.CreateWorkbook("canonical.xlsx", "標準", [Headers, .. sourceRows]);
        var output = TestWorkbookFactory.CreateWorkbook("normalized.xlsx", "標準", [Headers, .. (outputRows ?? sourceRows)]);
        var config = output + ".config.json";
        File.WriteAllText(config, JsonSerializer.Serialize(new { schema = "ipweb.student.normalization-config.v1", mappings = new[] { new { id = "test", headers = Headers } } }));
        var manifest = output + ".manifest.json";
        File.WriteAllText(manifest, JsonSerializer.Serialize(new
        {
            schema = "ipweb.student.normalized-sheet.v1", configId = "test", configSha256 = Hash(config), sourcePath = source,
            sourceSha256 = Hash(source), sourceSheet = "標準", sourceDataStartRow = 2, sourceDataEndRow = sourceRows.Length + 1,
            outputPath = output, outputSha256 = Hash(output), outputSheet = "標準", headers = Headers, dataRowCount = sourceRows.Length,
            sourceRowMapping = new { kind = "contiguous", sourceStartRow = 2, outputStartRow = 2, count = sourceRows.Length }, normalizationSuccess = true
        }));
        return new(output, "標準", true, "json", SourceProfile: "institution-details-v1", DataSource: "HEDB", SourceManifestPath: manifest, ConfigPath: config);
    }
    private static string Hash(string file) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
    private sealed class Schools : IUniversityKeyResolver
    {
        public int Calls { get; private set; }
        public string Mode => "Dapper";
        public string Resolve(string id, int row) { Calls++; return "000000000001"; }
    }
    private sealed class Systems : IEduSystemResolver
    {
        public int Calls { get; private set; }
        public ResolvedEduSystem Resolve(string name, int row)
        {
            Calls++;
            if (name == "未知學制") throw new StudentInternshipInstitutionImportException([new("EducationSystemLookupNotFound", name, row, "EducationSystemName")]);
            return new("000174", "RB6", name);
        }
    }
    private sealed class Persistence : IStudentInternshipInstitutionPersistence
    {
        public bool Fail { get; init; }
        public StudentInternshipInstitutionWritePlan? Plan { get; private set; }
        public StudentInternshipInstitutionPersistenceResult Commit(StudentInternshipInstitutionWritePlan plan, StudentInternshipInstitutionImportRequest request)
        {
            if (Fail) throw new InvalidOperationException("simulated write failure");
            Plan = plan;
            var count = plan.InstitutionRows.Count + plan.EquityRows.Count;
            return new("test", plan.PrimaryTableName, plan.DetailTableName, count, count, null, false);
        }
    }
}
