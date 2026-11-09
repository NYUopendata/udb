using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.ReportImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourProvenanceTests
{
    [Fact]
    public void Approved_manifest_maps_normalized_rows_back_to_original_rows()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        var source = new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath);
        Assert.Equal(TeacherClassHourSourceKind.Hedb, source.Kind);
        Assert.Equal(fixture.OriginalPath, source.OriginalPath);
        Assert.Equal([4, 5], source.OriginalRowNumbers);
    }

    [Fact]
    public void Another_approved_profile_cannot_be_used_for_the_hedb_sheet()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-tvedb");
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath));
    }

    [Fact]
    public void Modified_normalized_file_must_be_rejected_before_business_rules()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        File.AppendAllText(fixture.OutputPath, "modified");
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath));
    }

    [Fact]
    public void Manifest_headers_and_column_mapping_must_match_approved_profile()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        fixture.Mutate(root => root["columnMapping"]![0] = 2);
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath));
    }

    [Fact]
    public void Manifest_checksums_must_agree_and_validation_report_must_be_untouched()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        fixture.Mutate(root => root["expectedDataChecksum"] = new string('c', 64));
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath));
    }

    [Fact]
    public void Changed_validation_report_is_rejected()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        File.AppendAllText(fixture.ReportPath, "modified");
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(fixture.Workbook, fixture.ManifestPath));
    }

    [Fact]
    public void Noncontiguous_normalized_physical_rows_cannot_claim_contiguous_original_mapping()
    {
        using var fixture = new ManifestFixture("teacher-class-hour-114-hedb");
        var workbook = fixture.Workbook with { Rows = [new WorksheetRow(2, new string[21]), new WorksheetRow(4, new string[21])] };
        Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage(fixture.Policy).Execute(workbook, fixture.ManifestPath));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Current_hedb_validates_actual_source_cells_even_when_file_hashes_match(bool tamper)
    {
        using var fixture = new ManifestFixture("teacher-class-hour-hedb-current");
        using (var doc = DocumentFormat.OpenXml.Packaging.SpreadsheetDocument.Create(fixture.OriginalPath, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook))
        {
            var book = doc.AddWorkbookPart();
            book.Workbook = new DocumentFormat.OpenXml.Spreadsheet.Workbook();
            var part = book.AddNewPart<DocumentFormat.OpenXml.Packaging.WorksheetPart>();
            var data = new DocumentFormat.OpenXml.Spreadsheet.SheetData();
            part.Worksheet = new DocumentFormat.OpenXml.Spreadsheet.Worksheet(data);
            book.Workbook.Append(new DocumentFormat.OpenXml.Spreadsheet.Sheets(new DocumentFormat.OpenXml.Spreadsheet.Sheet { Id = book.GetIdOfPart(part), SheetId = 1, Name = "教1" }));
            for (uint n = 1; n <= 3; n++)
            {
                var row = new DocumentFormat.OpenXml.Spreadsheet.Row { RowIndex = n };
                for (var i = 0; i < HedbHeaders.Length; i++)
                    row.Append(new DocumentFormat.OpenXml.Spreadsheet.Cell
                    {
                        CellReference = ((char)('A' + i)).ToString() + n,
                        DataType = DocumentFormat.OpenXml.Spreadsheet.CellValues.InlineString,
                        InlineString = new DocumentFormat.OpenXml.Spreadsheet.InlineString(new DocumentFormat.OpenXml.Spreadsheet.Text(n == 1 ? HedbHeaders[i] : "115"))
                    });
                data.Append(row);
            }
        }
        var configPath = fixture.OutputPath + ".config.json";
        var mapping = new { id = "teacher-class-hour-hedb-current" };
        File.WriteAllText(configPath, JsonSerializer.Serialize(new { schema = "ipweb.teacher.normalization-config.v1", mappings = new[] { mapping } }));
        string HashFile(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
        fixture.Mutate(root =>
        {
            root["sourceSha256"] = HashFile(fixture.OriginalPath);
            root["configPath"] = configPath;
            root["configSha256"] = HashFile(configPath);
            root["configMapping"] = JsonSerializer.SerializeToNode(mapping);
            root["sourceDataStartRow"] = 2;
            root["sourceDataEndRow"] = 3;
            root["sourceHeaderRows"] = new JsonArray(1);
            root["sourceRowMapping"]!["sourceStartRow"] = 2;
            root.Remove("sourceConversion");
        });
        var values = Enumerable.Repeat("115", 21).ToArray();
        if (tamper) values[17] = "999";
        var workbook = fixture.Workbook with { Rows = [new WorksheetRow(2, values), new WorksheetRow(3, Enumerable.Repeat("115", 21).ToArray())] };
        if (tamper)
            Assert.Throws<InvalidDataException>(() => new TeacherClassHourReadSourceStage().Execute(workbook, fixture.ManifestPath));
        else
            Assert.Equal(new[] { 2, 3 }, new TeacherClassHourReadSourceStage().Execute(workbook, fixture.ManifestPath).OriginalRowNumbers);
    }

    private sealed class ManifestFixture : IDisposable
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "teacher-class-hour-" + Guid.NewGuid().ToString("N"));
        public string OriginalPath => Path.Combine(_folder, "114【校庫】教職類.xls");
        public string OutputPath => Path.Combine(_folder, "normalized.xlsx");
        public string ConvertedPath => Path.Combine(_folder, "converted.xlsx");
        public string ManifestPath => Path.Combine(_folder, "manifest.json");
        public string ReportPath => Path.Combine(_folder, "validation-report.json");
        public TeacherClassHourSourcePolicy Policy => new(Hash(OriginalPath), Hash(OriginalPath), new string('a', 64));
        public SourceWorkbook Workbook => new(OutputPath, "教1", HedbHeaders, [new WorksheetRow(2, new string[21]), new WorksheetRow(3, new string[21])], ManifestPath);

        public ManifestFixture(string configId)
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(OriginalPath, "source");
            File.WriteAllText(OutputPath, "normalized");
            File.WriteAllText(ConvertedPath, "converted");
            File.WriteAllText(ReportPath, JsonSerializer.Serialize(new { schema = "ipweb.teacher.normalization-validation.v1", success = true, manifestPath = ManifestPath }));
            File.WriteAllText(ManifestPath, JsonSerializer.Serialize(new
            {
                schema = "ipweb.teacher.normalized-sheet.v1", configId, sourceSheet = "教1", sourcePath = OriginalPath,
                sourceSha256 = Hash(OriginalPath), outputPath = OutputPath, outputSha256 = Hash(OutputPath),
                configSha256 = new string('a', 64), dataRowCount = 2, sourceDataStartRow = 4, sourceDataEndRow = 5,
                sourceHeaderRows = new[] { 3 }, headers = HedbHeaders, columnMapping = Enumerable.Range(1, 21).ToArray(),
                sourceDataChecksum = new string('b', 64), dataChecksum = new string('b', 64), expectedDataChecksum = new string('b', 64),
                validationReportSha256 = Hash(ReportPath),
                allowedDataRowTransforms = Array.Empty<string>(), appliedDataRowTransforms = Array.Empty<string>(),
                sourceRowMapping = new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 4, count = 2 }
                ,sourceConversion = new { kind = "libreoffice_xls_to_xlsx", toolVersion = "test-fixture", convertedPath = ConvertedPath, convertedSha256 = Hash(ConvertedPath) }
            }));
        }

        public void Mutate(Action<JsonObject> change)
        {
            var root = JsonNode.Parse(File.ReadAllText(ManifestPath))!.AsObject();
            change(root);
            File.WriteAllText(ManifestPath, root.ToJsonString());
        }

        private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        public void Dispose() => Directory.Delete(_folder, recursive: true);
    }

    private static readonly string[] HedbHeaders = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "教師聘任情形", "主聘單位類別"];
}
