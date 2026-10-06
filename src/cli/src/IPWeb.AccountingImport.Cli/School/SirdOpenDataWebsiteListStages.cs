using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using IPWeb.AccountingImport.Contracts.Governance;
namespace IPWeb.AccountingImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListReadSourceStage(AccountingSeedPipelineContext context, SirdOpenDataWebsiteListReportOptions? options = null) : IReadSourceStage<ImportRequest, SirdOpenDataWebsiteListSource>
{
    public SirdOpenDataWebsiteListSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.sird-opendata-website-list.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        try { SirdOpenDataWebsiteListExcelReportExporter.ValidatePath(input, original, options ?? new()); }
        catch (Exception ex) when (ex is not OutOfMemoryException) { throw Fail("InvalidReportOutput", ex.Message); }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校14僅接受第一工作表。");
        using var doc = SpreadsheetDocument.Open(input.FilePath, false);
        var book = doc.WorkbookPart ?? throw Fail("InvalidWorkbook", "Workbook part missing.");
        var selected = book.Workbook.Sheets?.Elements<Sheet>().FirstOrDefault(s => true);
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
        var rows = new List<SirdOpenDataWebsiteListSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            rows.Add(new(checked((int)row.RowIndex!.Value), cells));
        }
        var source = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT") })
            if (Path.GetFileName(original).Contains(token, StringComparison.Ordinal)) source = value;

        return new(original, source, headers, rows);
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<SirdOpenDataWebsiteListCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<SirdOpenDataWebsiteListCell>();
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
                if (!blank && format != 0)
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0)
                {
                    if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || !double.IsFinite(stored))
                        throw Fail("UnsupportedNumericPrecision", "General數值必須是有限數值。");
                    raw = stored.ToString("G15", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);


    ErrorCollection<SirdOpenDataWebsiteListSource> IStage<ImportRequest, ErrorCollection<SirdOpenDataWebsiteListSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class SirdOpenDataWebsiteListValidateStage(AccountingSeedPipelineContext context) : IValidateStage<SirdOpenDataWebsiteListSource, SirdOpenDataWebsiteListValidated>
{
    public SirdOpenDataWebsiteListValidated Execute(SirdOpenDataWebsiteListSource input)
    {
        var required = new[] { "學年度", "學校代碼", "學校名稱", "課程資訊公開網址", "採購案件公告網址", "學校資訊公開網址" };
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)) || headers.Any(h => !required.Contains(h) && h != "採購案件公告網址2")) throw SirdOpenDataWebsiteListReadSourceStage.Fail("InvalidHeaders", "校14完整六欄或七欄表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                if (!input.Headers.TryGetValue(cell.Column, out var header)) throw SirdOpenDataWebsiteListReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }
            if (headers.Any(h => !present.Contains(h))) throw SirdOpenDataWebsiteListReadSourceStage.Fail("IncompleteSourceProfile", "每列必須保留完整六欄或七欄實體儲存格。", row.RowNumber);
        }
        return new(input);
    }

    ErrorCollection<SirdOpenDataWebsiteListValidated> IStage<SirdOpenDataWebsiteListSource, ErrorCollection<SirdOpenDataWebsiteListValidated>>.Execute(SirdOpenDataWebsiteListSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListApplyBusinessRulesStage(ISirdOpenDataWebsiteListQueryService query, AccountingSeedPipelineContext context, ISirdOpenDataWebsiteListUrlChecker? checker = null, SirdOpenDataWebsiteListReportOptions? options = null) : IApplyBusinessRulesStage<SirdOpenDataWebsiteListValidated, SirdOpenDataWebsiteListRuled>
{
    public SirdOpenDataWebsiteListRuled Execute(SirdOpenDataWebsiteListValidated input)
    {
        var source = input.Source;
        var rows = new List<SirdOpenDataWebsiteListBusinessRow>();
        var diagnostics = new List<SirdOpenDataWebsiteListDiagnostic>();
        var requests = new List<SirdOpenDataWebsiteListUrlRequest>();
        // Complete the entire workbook's reference lookups before ShapeTarget coerces any year.
        foreach (var row in source.Rows)
        {
            var cells = row.Cells.OrderBy(c => c.Column).ToArray();
            var values = cells.ToDictionary(c => source.Headers[c.Column], c => c.Value.Trim(), StringComparer.Ordinal);
            var university = query.GetUniversityKey(values["學校代碼"].PadLeft(4, '0'));
            foreach (var cell in cells)
            {
                var category = source.Headers[cell.Column] switch
                {
                    "課程資訊公開網址" => "COURSE",
                    "採購案件公告網址" => "PURCHASE",
                    "採購案件公告網址2" => "PURCHASE2",
                    "學校資訊公開網址" => "IR",
                    _ => null
                };
                if (category is null) continue;
                requests.Add(new(row.RowNumber, values["學年度"], values["學校代碼"], values["學校名稱"], source.Headers[cell.Column], category, cell.Value));
                var address = cell.Value.Trim();
                if (address.Length == 0 && category != "PURCHASE2")
                {
                    diagnostics.Add(new("BlankUrl", row.RowNumber, category));
                    address = "-";
                }
                rows.Add(new(values["學年度"], source.DataSource, university, category, address));
            }
        }
        var selectedOptions = options ?? new();
        var checks = (checker ?? new SirdOpenDataWebsiteListHttpUrlChecker()).Check(requests, selectedOptions);
        if (selectedOptions.SkipUrlChecks) diagnostics.Add(new("URL_ACCESSIBILITY_NOT_EVALUATED", 0, "URL"));
        diagnostics.AddRange(checks.Where(c => c.IsProblem).Select(c => new SirdOpenDataWebsiteListDiagnostic("Url" + c.Result, c.Request.SourceRowNumber, c.Request.Category)));
        return new(source.OriginalPath, rows, diagnostics, new(source, checks));
    }

    ErrorCollection<SirdOpenDataWebsiteListRuled> IStage<SirdOpenDataWebsiteListValidated, ErrorCollection<SirdOpenDataWebsiteListRuled>>.Execute(SirdOpenDataWebsiteListValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class SirdOpenDataWebsiteListShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<SirdOpenDataWebsiteListRuled, SirdOpenDataWebsiteListShaped>
{
    public SirdOpenDataWebsiteListShaped Execute(SirdOpenDataWebsiteListRuled input)
    {
        var rows = new List<SirdOpenDataWebsiteListTargetRow>();
        foreach (var row in input.Rows)
        {
            if (!int.TryParse(row.Year, NumberStyles.Integer, CultureInfo.CurrentCulture, out var year))
                throw SirdOpenDataWebsiteListReadSourceStage.Fail("InvalidYear", "學年度必須符合 legacy signed Int32 欄位。", field: "學年度");
            rows.Add(new(year, row.DataSource, row.UniversityKey, row.Category, row.WebAddress));
        }
        return new(input.OriginalPath, rows, input.Diagnostics, input.ReportContext);
    }

    ErrorCollection<SirdOpenDataWebsiteListShaped> IStage<SirdOpenDataWebsiteListRuled, ErrorCollection<SirdOpenDataWebsiteListShaped>>.Execute(SirdOpenDataWebsiteListRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class SirdOpenDataWebsiteListPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<SirdOpenDataWebsiteListShaped, SirdOpenDataWebsiteListWritePlan>
{
    public SirdOpenDataWebsiteListWritePlan Execute(SirdOpenDataWebsiteListShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new SirdOpenDataWebsiteListPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.Category, r.WebAddress, "Y", "N", "Robot", 1)).ToArray(), input.Diagnostics, input.ReportContext);
    ErrorCollection<SirdOpenDataWebsiteListWritePlan> IStage<SirdOpenDataWebsiteListShaped, ErrorCollection<SirdOpenDataWebsiteListWritePlan>>.Execute(SirdOpenDataWebsiteListShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListCommitStage(ISirdOpenDataWebsiteListPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<SirdOpenDataWebsiteListWritePlan, SirdOpenDataWebsiteListCommitResult>
{
    public SirdOpenDataWebsiteListCommitResult Execute(SirdOpenDataWebsiteListWritePlan input) => new(persistence.Commit(input, context.Request), input.Diagnostics, input.ReportContext);
    ErrorCollection<SirdOpenDataWebsiteListCommitResult> IStage<SirdOpenDataWebsiteListWritePlan, ErrorCollection<SirdOpenDataWebsiteListCommitResult>>.Execute(SirdOpenDataWebsiteListWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult", StageBoundary.Effect)]
public sealed class SirdOpenDataWebsiteListProjectResultStage(AccountingSeedPipelineContext context, ISirdOpenDataWebsiteListReportExporter? exporter = null, SirdOpenDataWebsiteListReportOptions? options = null) : IProjectResultStage<SirdOpenDataWebsiteListCommitResult, SirdOpenDataWebsiteListOutcome>
{
    public SirdOpenDataWebsiteListOutcome Execute(SirdOpenDataWebsiteListCommitResult input)
    {
        var diagnostics = input.Diagnostics.ToList();
        SirdOpenDataWebsiteListReportResult? report = null;
        if (input.ReportContext is not null)
        {
            var selectedOptions = options ?? new();
            try { report = (exporter ?? new SirdOpenDataWebsiteListExcelReportExporter()).Export(input.ReportContext, context.Request, selectedOptions); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                report = new(false, SirdOpenDataWebsiteListExcelReportExporter.ResolvePath(context.Request, selectedOptions), input.ReportContext.Checks.Where(c => c.IsProblem).Select(c => c.Request.SourceRowNumber).Distinct().Count(), input.ReportContext.Checks.Count, "匯入已完成，報表匯出失敗，請勿重跑匯入：" + ex.Message);
            }
            if (!report.Success) diagnostics.Add(new("ReportExportFailed", 0, "Report"));
        }
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence, diagnostics, report);
    }
}
