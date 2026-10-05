using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.Governance;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class CompulsoryCourseCreditsReadSourceStage(IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, ISirdAssistancesForStudentReportMasterQueryService masters, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, CompulsoryCourseCreditsSource>
{
    public CompulsoryCourseCreditsSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.compulsory-course-credits.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        using var doc = SpreadsheetDocument.Open(input.FilePath, false);
        var book = doc.WorkbookPart ?? throw Fail("InvalidWorkbook", "Workbook part missing.");
        var selected = book.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault(s => input.SheetName is null || s.Name?.Value == input.SheetName);
        if (selected?.Id?.Value is null)
            throw Fail("SheetNotFound", "Worksheet not found.");
        var sheet = (WorksheetPart)book.GetPartById(selected.Id.Value);
        if (sheet.Worksheet.Descendants<MergeCell>().Any())
            throw Fail("UnsupportedSourceShape", "平面來源不得含合併儲存格。");
        var physical = sheet.Worksheet.Descendants<Row>().ToArray();
        if (physical.Length == 0 || physical[0].RowIndex?.Value != 1)
            throw Fail("InvalidHeaders", "表頭必須位於第 1 列。");
        var shared = book.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(x => x.InnerText).ToArray() ?? [];
        var headers = Cells(book, physical[0], shared).ToDictionary(c => c.Column, c => c.Value.Trim());
        var rows = new List<CompulsoryCourseCreditsSourceRow>();
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var systemCache = new Dictionary<(string, string), string>();
        var masterCache = new Dictionary<(string, string), string>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank)) break;
            var universityKey = "";
            var systemKeys = new Dictionary<int, string>();
            string year = "", semester = "";
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.IsBlank && cell.Column > cells.Count) break;
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", checked((int)row.RowIndex!.Value));
                    var value = cell.Value.Trim();
                    if (header == "學年度") year = value;
                    if (header == "學期") semester = value switch { "上" => "1", "下" => "2", _ => value };
                    if (header == "學校代碼")
                    {
                        var code = value.PadLeft(4, '0');
                        if (!universityCache.TryGetValue(code, out universityKey))
                            universityCache[code] = universityKey = universities.GetUniversityKey(code)?.UNIVERSITY_KEY?.Trim() ?? "";
                    }
                    if (header is "學制名稱" or "學制代碼")
                    {
                        if (!systemCache.TryGetValue((header, value), out var key))
                            systemCache[(header, value)] = key = (header == "學制名稱" ? systems.ByName(value) : systems.ByCode(value))?.SYSTEM_DET_KEY?.Trim() ?? "";
                        systemKeys[cell.Column] = key;
                    }
                }
                if (!masterCache.TryGetValue((year, semester), out var master))
                    masterCache[(year, semester)] = master = masters.GetKey(year, semester)?.Key ?? "";
                rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)), cells, universityKey, systemKeys, master, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture)));
            }
            catch (AccountingImportException) { throw; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw Fail("ReferenceLookupUnavailable", "校務參照不可用。", checked((int)row.RowIndex!.Value)); }
        }
        return new(original, headers, rows);
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<CompulsoryCourseCreditsCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<CompulsoryCourseCreditsCell>();
        foreach (var cell in row.Elements<Cell>())
        {
            if (cell.CellFormula is not null)
                throw Fail("UnsupportedSourceShape", "公式需要獨立核准來源 profile。");
            var col = 0;
            foreach (var ch in (cell.CellReference?.Value ?? "").TakeWhile(char.IsLetter))
                col = checked(col * 26 + char.ToUpperInvariant(ch) - 'A' + 1);
            if (col == 0 || result.Any(c => c.Column == col - 1))
                throw Fail("InvalidCellReference", "欄座標缺漏或重複。");
            var raw = cell.CellValue?.InnerText ?? "";
            var blank = cell.CellValue is null && cell.InlineString is null && cell.DataType is null;
            if (cell.DataType?.Value == CellValues.SharedString)
                raw = shared[int.Parse(raw, CultureInfo.InvariantCulture)];
            else if (cell.DataType?.Value == CellValues.InlineString)
                raw = cell.InlineString?.InnerText ?? "";
            else if (cell.DataType is null || cell.DataType.Value == CellValues.Number)
            {
                var format = book.WorkbookStylesPart?.Stylesheet?.CellFormats?.Elements<CellFormat>().ElementAtOrDefault((int)(cell.StyleIndex?.Value ?? 0))?.NumberFormatId?.Value ?? 0;
                if (!blank && format is not (0 or 49))
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0 && decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                {
                    raw = number.ToString("G29", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);

    ErrorCollection<CompulsoryCourseCreditsSource> IStage<ImportRequest, ErrorCollection<CompulsoryCourseCreditsSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class CompulsoryCourseCreditsValidateStage(AccountingSeedPipelineContext context) : IValidateStage<CompulsoryCourseCreditsSource, CompulsoryCourseCreditsValidated>
{
    public CompulsoryCourseCreditsValidated Execute(CompulsoryCourseCreditsSource input)
    {
        var h = input.Headers.Values.ToArray();
        string[] required = ["學年度", "學期", "學校代碼", "學院名稱", "學系代碼", "學系名稱", "專業必修學分數", "專業選修學分數"];
        if (h.Distinct(StringComparer.Ordinal).Count() != h.Length || required.Any(x => !h.Contains(x)) || !h.Any(x => x is "學制名稱" or "學制代碼"))
            throw CompulsoryCourseCreditsReadSourceStage.Fail("InvalidHeaders", "校2表頭缺漏或重複。");
        return new(input);
    }
    ErrorCollection<CompulsoryCourseCreditsValidated> IStage<CompulsoryCourseCreditsSource, ErrorCollection<CompulsoryCourseCreditsValidated>>.Execute(CompulsoryCourseCreditsSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class CompulsoryCourseCreditsApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<CompulsoryCourseCreditsValidated, CompulsoryCourseCreditsRuled>
{
    public CompulsoryCourseCreditsRuled Execute(CompulsoryCourseCreditsValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var (token, code) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal)) origin = code;
        var rows = new List<CompulsoryCourseCreditsBusinessRow>();
        foreach (var row in source.Rows)
        {
            string? college = null, isced = null, department = null, name = null, system = null;
            decimal compulsory = 0, elective = 0;
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw CompulsoryCourseCreditsReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                switch (header)
                {
                    case "學院名稱": college = value; break;
                    case "學系代碼(舊制統計處)": department = value; break;
                    case "學系代碼": isced = value; break;
                    case "學系名稱": name = value; break;
                    case "學制代碼": case "學制名稱": system = row.SystemKeys.GetValueOrDefault(cell.Column, ""); break;
                    case "專業必修學分數": compulsory = Credit(value, row.RowNumber, header); break;
                    case "專業選修學分數": elective = Credit(value, row.RowNumber, header); break;
                }
            }
            if (string.IsNullOrEmpty(row.UniversityKey) || string.IsNullOrEmpty(isced)) isced = "-";
            if (string.IsNullOrEmpty(name)) name = "-";
            rows.Add(new(row.ReportMasterKey, origin, row.UniversityKey, college, isced, department, name, system, compulsory, elective, row.AuditDate));
        }
        return new(source.OriginalPath, rows);
    }
    private static decimal Credit(string value, int row, string field)
    {
        if (!decimal.TryParse(value, NumberStyles.Number, CultureInfo.GetCultureInfo("zh-TW"), out var result))
            throw CompulsoryCourseCreditsReadSourceStage.Fail("InvalidCredit", "學分必須可解析為 decimal。", row, field);
        return result;
    }
    ErrorCollection<CompulsoryCourseCreditsRuled> IStage<CompulsoryCourseCreditsValidated, ErrorCollection<CompulsoryCourseCreditsRuled>>.Execute(CompulsoryCourseCreditsValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class CompulsoryCourseCreditsShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<CompulsoryCourseCreditsRuled, CompulsoryCourseCreditsShaped>
{
    public CompulsoryCourseCreditsShaped Execute(CompulsoryCourseCreditsRuled input) => new(input.OriginalPath, input.Rows.Select(r => new CompulsoryCourseCreditsTargetRow(r.ReportMasterKey, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.CompulsoryCredits, r.ElectiveCredits, r.AuditDate)).ToArray());
    ErrorCollection<CompulsoryCourseCreditsShaped> IStage<CompulsoryCourseCreditsRuled, ErrorCollection<CompulsoryCourseCreditsShaped>>.Execute(CompulsoryCourseCreditsRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class CompulsoryCourseCreditsPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<CompulsoryCourseCreditsShaped, CompulsoryCourseCreditsWritePlan>
{
    public CompulsoryCourseCreditsWritePlan Execute(CompulsoryCourseCreditsShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new CompulsoryCourseCreditsPlanRow(i, "", 1, r.ReportMasterKey, r.DataSource, r.UniversityKey, r.CollageName, r.IscedId, r.DepartmentId, r.DepartmentName, r.SystemId, r.CompulsoryCredits, r.ElectiveCredits, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<CompulsoryCourseCreditsWritePlan> IStage<CompulsoryCourseCreditsShaped, ErrorCollection<CompulsoryCourseCreditsWritePlan>>.Execute(CompulsoryCourseCreditsShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class CompulsoryCourseCreditsCommitStage(ICompulsoryCourseCreditsPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<CompulsoryCourseCreditsWritePlan, CompulsoryCourseCreditsCommitResult>
{
    public CompulsoryCourseCreditsCommitResult Execute(CompulsoryCourseCreditsWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<CompulsoryCourseCreditsCommitResult> IStage<CompulsoryCourseCreditsWritePlan, ErrorCollection<CompulsoryCourseCreditsCommitResult>>.Execute(CompulsoryCourseCreditsWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class CompulsoryCourseCreditsProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<CompulsoryCourseCreditsCommitResult, CompulsoryCourseCreditsOutcome>
{
    public CompulsoryCourseCreditsOutcome Execute(CompulsoryCourseCreditsCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
