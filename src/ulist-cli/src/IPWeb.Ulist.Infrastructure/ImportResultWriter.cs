using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>先完整寫入私人暫存目錄，再原子移至新結果目錄。字串一律為文字儲存格。</summary>
public sealed class ImportResultWriter
{
    public void WriteValidation(PreparedImport prepared, string destination)
        => Write(prepared, destination, null, null);

    internal void Write(PreparedImport prepared, string destination, ImportCommitReceipt? receipt, IReadOnlyList<ImportRowMap>? map)
    {
        destination = Path.GetFullPath(destination);
        if (Directory.Exists(destination) || File.Exists(destination)) throw new IOException("ResultDirectoryExists");
        var parent = Path.GetDirectoryName(destination)!;
        Directory.CreateDirectory(parent);
        var staging = Path.Combine(parent, ".ulist-result-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(staging);
        if (!OperatingSystem.IsWindows()) File.SetUnixFileMode(staging, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        try
        {
            var plan = prepared.Plan;
            var package = prepared.Package;
            var status = receipt is null ? (plan.Issues.Count == 0 ? "Validated" : "ValidatedWithIssues")
                : (plan.Issues.Count == 0 ? "Committed" : "CommittedWithIssues");
            var referenceFile = Path.Combine(staging, "reference-snapshot.json");
            var campusFile = Path.Combine(staging, "campus-comparison.json");
            using (var referenceOutput = File.Create(referenceFile)) JsonSerializer.Serialize(referenceOutput, prepared.References);
            using (var campusOutput = File.Create(campusFile)) JsonSerializer.Serialize(campusOutput, prepared.Campuses);
            string Hash(string fileName) { using var stream = File.OpenRead(fileName); return Convert.ToHexStringLower(SHA256.HashData(stream)); }
            var summary = new
            {
                SchemaVersion = "ulist.import-result.v1", Status = status, Committed = receipt is not null, Mode = receipt is null ? "validate" : "commit",
                package.Scope, package.ManifestSha256, package.ContentFingerprint, package.SemanticSha256,
                ProgramSha256 = AssemblyHash(typeof(ImportResultWriter)), RulesSha256 = AssemblyHash(typeof(IPWeb.Ulist.Domain.Rules.TeacherImportQuality)),
                ApplicationSha256 = AssemblyHash(typeof(ImportCandidatePlanner)),
                ReferenceSnapshotSha256 = Hash(referenceFile), CampusComparisonSha256 = Hash(campusFile),
                Dispositions = plan.Dispositions.GroupBy(d => d.Status).ToDictionary(g => g.Key, g => g.Count()),
                CandidateTables = plan.Candidates.GroupBy(c => c.Table).ToDictionary(g => g.Key, g => g.Count()),
                SourceRows = package.Origins.Count, Issues = plan.Issues.Count,
                CampusBaseline = new { prepared.Campuses.Baseline.Year, prepared.Campuses.Baseline.Semester, prepared.Campuses.Baseline.Section },
                prepared.Campuses.SkippedSchools,
                UrlInspectionStatus = prepared.UrlInspection is null ? "NotRun" : "Completed",
                prepared.UrlInspection,
                UrlInspectionSha256 = prepared.UrlInspection is null ? null : ImportCommitIdentity.Hash(prepared.UrlInspection),
                prepared.UrlInspectionReuse,
                OriginalValues = "原始值、清洗步驟及拒絕原文請依來源列識別碼查閱輸入套件provenance.jsonl；本報告不截斷原文。"
            };
            File.WriteAllText(Path.Combine(staging, "import-result.json"), JsonSerializer.Serialize(summary,
                new JsonSerializerOptions { WriteIndented = true, Converters = { new JsonStringEnumConverter() } }));
            WriteWorkbook(Path.Combine(staging, "import-result.xlsx"), prepared, status, receipt is not null);
            if (receipt is not null)
            {
                File.WriteAllText(Path.Combine(staging, "receipt.json"), JsonSerializer.Serialize(receipt));
                using var mappings = new StreamWriter(Path.Combine(staging, "row-map.jsonl"));
                foreach (var row in map!) mappings.WriteLine(JsonSerializer.Serialize(row));
            }
            using (var file = File.OpenRead(Path.Combine(staging, "import-result.xlsx")))
                File.WriteAllText(Path.Combine(staging, "import-result.xlsx.sha256"), Convert.ToHexStringLower(SHA256.HashData(file)) + "\n");
            if (!OperatingSystem.IsWindows())
                foreach (var file in Directory.EnumerateFiles(staging)) File.SetUnixFileMode(file, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            Directory.Move(staging, destination);
        }
        finally { if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true); }
    }
    internal static string AssemblyHash(Type type)
    {
        using var file = File.OpenRead(type.Assembly.Location);
        return Convert.ToHexStringLower(SHA256.HashData(file));
    }
    private static void WriteWorkbook(string path, PreparedImport prepared, string status, bool committed)
    {
        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart();
        workbook.Workbook = new Workbook(new Sheets());
        var sheets = workbook.Workbook.GetFirstChild<Sheets>()!;
        uint index = 0;
        void Sheet(string name, string[] headers, IEnumerable<string?[]> data)
        {
            var part = workbook.AddNewPart<WorksheetPart>();
            sheets.Append(new Sheet { Id = workbook.GetIdOfPart(part), SheetId = ++index, Name = name });
            using var writer = OpenXmlWriter.Create(part);
            writer.WriteStartElement(new Worksheet()); writer.WriteStartElement(new SheetData());
            uint row = 0;
            foreach (var values in new[] { headers }.Concat(data))
            {
                if (++row > 1_048_576) throw new InvalidOperationException("ResultSheetRowLimit");
                writer.WriteStartElement(new Row { RowIndex = row });
                foreach (var value in values)
                {
                    var text = value ?? "";
                    if (text.Length > 32767) throw new InvalidOperationException("ResultCellLengthLimit");
                    writer.WriteElement(new Cell { DataType = CellValues.InlineString, InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve }) });
                }
                writer.WriteEndElement();
            }
            writer.WriteEndElement(); writer.WriteEndElement();
        }
        var plan = prepared.Plan;
        var origins = prepared.Package.Origins;
        string?[] DispositionRow(CandidateDisposition d)
        {
            var o = origins[d.SourceRowId];
            return [d.SourceRowId, o.Provider, o.SourceId, o.SourceSheet, o.SourceRow.ToString(CultureInfo.InvariantCulture), o.StandardSheet,
                o.StandardRow?.ToString(CultureInfo.InvariantCulture), d.Status, d.RepresentativeSourceRowId];
        }
        Sheet("Summary", ["項目", "值"], new string?[][]
        {
            ["狀態", status], ["已提交", committed ? "true" : "false"],
            ["學年度", plan.Scope.Year.ToString(CultureInfo.InvariantCulture)], ["學期", plan.Scope.Semester.ToString(CultureInfo.InvariantCulture)],
            ["版本", plan.Scope.Section], ["批次", plan.Scope.BatchId], ["來源總列數", origins.Count.ToString(CultureInfo.InvariantCulture)],
            ["問題數", plan.Issues.Count.ToString(CultureInfo.InvariantCulture)], ["原文追溯", "依來源列識別碼查閱輸入provenance.jsonl"]
        }.Concat(plan.Dispositions.GroupBy(d => d.Status).Select(g => new string?[] { g.Key, g.Count().ToString(CultureInfo.InvariantCulture) })));
        string[] dispositionHeaders = ["來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列", "處置", "代表來源列"];
        Sheet("Accepted", dispositionHeaders, plan.Dispositions.Where(d => d.Status.StartsWith("Accepted", StringComparison.Ordinal)).Select(DispositionRow));
        Sheet("Excluded", dispositionHeaders, plan.Dispositions.Where(d => !d.Status.StartsWith("Accepted", StringComparison.Ordinal) && !d.Status.StartsWith("Rejected", StringComparison.Ordinal)).Select(DispositionRow));
        Sheet("Rejected", dispositionHeaders, plan.Dispositions.Where(d => d.Status.StartsWith("Rejected", StringComparison.Ordinal)).Select(DispositionRow));
        Sheet("Issues", ["來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列", "規則", "欄位", "說明", "處置", "舊版資料表", "錯誤表單", "錯誤種類", "檢查位置", "舊版錯誤輸出資格"],
            plan.Issues.Select(i =>
            {
                var o = origins[i.SourceRowId];
                return new string?[] { i.SourceRowId, o.Provider, o.SourceId, o.SourceSheet, o.SourceRow.ToString(CultureInfo.InvariantCulture), o.StandardSheet,
                    o.StandardRow?.ToString(CultureInfo.InvariantCulture), i.Code, i.Column, i.Message, i.Disposition, i.LegacyTable, i.LegacyForm, i.LegacyKind, i.CheckId, i.ReportEligibility };
            }));
        Sheet("UrlChecks", ["來源列識別碼", "來源單位", "來源檔識別", "來源工作表", "來源列", "標準工作表", "標準列",
            "欄位", "原始網址", "檢查網址", "結果", "HTTP狀態碼", "最終網址", "錯誤類型", "檢查時間UTC"],
            (prepared.UrlInspection?.Rows ?? []).Select(check =>
            {
                var o = origins[check.SourceRowId];
                return new string?[] { check.SourceRowId, o.Provider, o.SourceId, o.SourceSheet, o.SourceRow.ToString(CultureInfo.InvariantCulture),
                    o.StandardSheet, o.StandardRow?.ToString(CultureInfo.InvariantCulture), check.Column, check.OriginalValue,
                    check.RequestUrl, check.Result.Status.ToString(), check.Result.HttpStatus?.ToString(CultureInfo.InvariantCulture),
                    check.Result.FinalUrl, check.Result.Error, check.Result.CheckedAtUtc.ToString("O", CultureInfo.InvariantCulture) };
            }));
        workbook.Workbook.Save();
    }
}
