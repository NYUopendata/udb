using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using NSubstitute;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class TeacherClassHourImporterTests
{
    [Fact]
    public void Seven_stages_preserve_two_source_rows_and_project_committed_result()
    {
        using var files = new Fixture();
        var schools = Substitute.For<IUniversityQueryService>();
        var periods = Substitute.For<ITeacherClassHourReportMasterQuery>();
        var persistence = Substitute.For<ITeacherClassHourPersistence>();
        schools.GetUniversityKey("0001").Returns(new UniversityKeyDto("UNI-1", "某大學"));
        periods.GetReportMasterKey("114", "1").Returns("RPT-114-1");
        TeacherClassHourWritePlan? captured = null;
        persistence.Commit(Arg.Any<TeacherClassHourWritePlan>()).Returns(call =>
        {
            captured = call.Arg<TeacherClassHourWritePlan>();
            return captured.Rows.Count;
        });
        var importer = new TeacherClassHourImporter(new TeacherClassHourWorksheetReader(), schools, periods, persistence,
            new TeacherClassHourReadSourceStage(files.Policy));

        var result = importer.Import(files.OutputPath, files.ManifestPath, TeacherClassHourSourceKind.Tvedb);

        Assert.True(result.Success);
        Assert.Equal((2, 2), (result.SourceRowCount, result.WrittenRowCount));
        Assert.NotNull(captured);
        Assert.Equal("教4-1", captured.SourceSheet);
        Assert.Equal([2, 3], captured.Rows.Select(r => r.OriginalRowNumber));
        Assert.All(captured.Rows, row =>
        {
            Assert.Equal(0m, row.ClassHour);
            Assert.Equal("N", row.Active);
            Assert.Equal("UNI-1", row.UniversityKey);
            Assert.Equal("RPT-114-1", row.RptMstKey);
            Assert.Equal(45, row.Columns!.Count);
        });
        persistence.Received(1).Commit(Arg.Any<TeacherClassHourWritePlan>());
    }

    private sealed class Fixture : IDisposable
    {
        private readonly string _folder = Directory.CreateTempSubdirectory("teacher-class-hour-importer-").FullName;
        public string SourcePath => Path.Combine(_folder, "教職類.xlsx");
        public string OutputPath => Path.Combine(_folder, "normalized.xlsx");
        public string ManifestPath => Path.Combine(_folder, "normalized.manifest.json");
        private string ReportPath => Path.Combine(_folder, "normalized.validation-report.json");
        public TeacherClassHourSourcePolicy Policy => new(Hash(SourcePath), new string('b', 64), new string('a', 64));

        public Fixture()
        {
            File.WriteAllText(SourcePath, "approved test source");
            using (var doc = SpreadsheetDocument.Create(OutputPath, SpreadsheetDocumentType.Workbook))
            {
                var book = doc.AddWorkbookPart(); book.Workbook = new Workbook();
                var sheet = book.AddNewPart<WorksheetPart>(); var data = new SheetData(); sheet.Worksheet = new Worksheet(data);
                data.Append(MakeRow(1, Headers));
                var values = new string[20];
                values[0] = "114"; values[1] = "上"; values[2] = "0001"; values[4] = "某師";
                values[5] = "男"; values[6] = "TW"; values[8] = "編制內"; values[9] = "專任";
                values[10] = "011"; values[11] = "某系"; values[14] = "一般教師"; values[16] = "教授";
                values[17] = "0"; values[18] = "新任"; values[19] = "T-1";
                data.Append(MakeRow(2, values)); data.Append(MakeRow(3, values));
                book.Workbook.Append(new Sheets(new Sheet { Id = book.GetIdOfPart(sheet), SheetId = 1, Name = "教4-1" }));
                book.Workbook.Save(); sheet.Worksheet.Save();
            }
            File.WriteAllText(ReportPath, JsonSerializer.Serialize(new { schema = "ipweb.teacher.normalization-validation.v1", success = true, manifestPath = ManifestPath }));
            File.WriteAllText(ManifestPath, JsonSerializer.Serialize(new
            {
                schema = "ipweb.teacher.normalized-sheet.v1", configId = "teacher-class-hour-114-tvedb",
                sourceSheet = "教4-1", sourcePath = SourcePath, sourceSha256 = Hash(SourcePath),
                outputPath = OutputPath, outputSha256 = Hash(OutputPath), configSha256 = new string('a', 64),
                sourceDataStartRow = 2, sourceDataEndRow = 3, sourceHeaderRows = new[] { 1 }, dataRowCount = 2,
                headers = Headers, columnMapping = Enumerable.Range(1, 20).ToArray(),
                sourceDataChecksum = new string('b', 64), dataChecksum = new string('b', 64), expectedDataChecksum = new string('b', 64),
                allowedDataRowTransforms = Array.Empty<string>(), appliedDataRowTransforms = Array.Empty<string>(),
                sourceRowMapping = new { kind = "contiguous", outputStartRow = 2, sourceStartRow = 2, count = 2 },
                validationReportSha256 = Hash(ReportPath)
            }));
        }

        private static Row MakeRow(int number, IReadOnlyList<string> values)
        {
            var row = new Row { RowIndex = (uint)number };
            for (var i = 0; i < values.Count; i++)
                row.Append(new Cell(new InlineString(new Text(values[i]) { Space = SpaceProcessingModeValues.Preserve }))
                { CellReference = $"{(char)('A' + i)}{number}", DataType = CellValues.InlineString });
            return row;
        }
        private static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        public void Dispose() => Directory.Delete(_folder, true);
    }

    private static readonly string[] Headers = ["學年度", "學期", "學校代碼(統計處)", "學校名稱", "姓名", "性別", "國籍/地區代碼", "國籍/地區", "編制內/編制外", "專兼任", "主聘單位代碼(統計處)", "主聘單位", "合聘單位代碼(統計處)", "合聘單位", "教師分類", "借調", "聘書職級", "每周授課時數", "任職狀態", "資料庫教師識別碼"];
}
