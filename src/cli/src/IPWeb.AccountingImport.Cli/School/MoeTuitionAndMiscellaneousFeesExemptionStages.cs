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
public sealed class MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage(AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MoeTuitionAndMiscellaneousFeesExemptionSource>
{
    public MoeTuitionAndMiscellaneousFeesExemptionSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校12僅接受第一工作表。");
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
        var rows = new List<MoeTuitionAndMiscellaneousFeesExemptionSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            rows.Add(new(checked((int)row.RowIndex!.Value), cells));
        }
        var source = "";
        foreach (var (token, value) in new[] { ("高教", "HEDB"), ("技專", "TVEDB"), ("統計處", "STAT"), ("會計處", "ACCOUNTING") })
            if (original.Contains(token, StringComparison.Ordinal)) source = value;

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
    private static IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<MoeTuitionAndMiscellaneousFeesExemptionCell>();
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
                    if (!decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var stored) || stored != decimal.Truncate(stored) || stored < int.MinValue || stored > int.MaxValue)
                        throw Fail("UnsupportedNumericPrecision", "校12 numeric General 必須為 Int32 整數。");
                    raw = stored.ToString("0", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);

    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionSource> IStage<ImportRequest, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeTuitionAndMiscellaneousFeesExemptionSource, MoeTuitionAndMiscellaneousFeesExemptionValidated>
{
    public MoeTuitionAndMiscellaneousFeesExemptionValidated Execute(MoeTuitionAndMiscellaneousFeesExemptionSource input)
    {
        var required = new[]
        {
            "學年度",
            "學期",
            "學校代碼"
        }.Concat(MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage.ItemMappings.Keys).ToArray();
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("InvalidHeaders", "校12完整5類來源表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!input.Headers.TryGetValue(cell.Column, out var header))
                    throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }

            if (required.Any(h => !present.Contains(h)))
                throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("IncompleteItemProfile", "每列必須含年度、學校碼及5類實體儲存格，不補零。", row.RowNumber);
        }

        return new(input);
    }


    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionValidated> IStage<MoeTuitionAndMiscellaneousFeesExemptionSource, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionValidated>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionApplyBusinessRulesStage(IMoeTuitionAndMiscellaneousFeesExemptionQueryService query, AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MoeTuitionAndMiscellaneousFeesExemptionValidated, MoeTuitionAndMiscellaneousFeesExemptionRuled>
{
    internal static readonly IReadOnlyDictionary<string, string> ItemMappings = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["低收入戶學生人數"] = "Low-Income",
        ["中低收入戶學生人數"] = "Middle-low-Income",
        ["身心障礙學生及身心障礙人士子女人數"] = "Disability",
        ["特殊境遇家庭之子女人數"] = "SpecialSituation",
        ["原住民學生人數"] = "Native"
    };
    public MoeTuitionAndMiscellaneousFeesExemptionRuled Execute(MoeTuitionAndMiscellaneousFeesExemptionValidated input)
    {
        var source = input.Source;
        // Parse every count before opening any reference connection.
        var parsed = new List<(MoeTuitionAndMiscellaneousFeesExemptionSourceRow Row, string Year, string Semester, string Id, IReadOnlyList<MoeTuitionAndMiscellaneousFeesExemptionItem> Items)>();
        foreach (var row in source.Rows)
        {
            string year = "", semester = "", id = ""; var items = new List<MoeTuitionAndMiscellaneousFeesExemptionItem>();
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count) break;
                var header = source.Headers[cell.Column]; var value = cell.Value.Trim();
                if (header == "學年度") year = value;
                if (header == "學期") semester = value;
                if (header == "學校代碼") id = value;
                if (ItemMappings.TryGetValue(header, out var kind))
                {
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.GetCultureInfo("zh-TW"), out var count))
                        throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("InvalidInteger", "減免人數必須是 signed Int32 整數。", row.RowNumber, header);
                    items.Add(new(kind, count));
                }
            }
            parsed.Add((row, year, semester, id, items));
        }
        var masters = new Dictionary<(string Year, string Semester), string>();
        var result = new List<MoeTuitionAndMiscellaneousFeesExemptionBusinessRow>();
        foreach (var row in parsed)
        {
            try
            {
                var pair = (row.Year, row.Semester);
                if (!masters.TryGetValue(pair, out var master)) masters[pair] = master = query.GetReportMasterKey(row.Year, row.Semester);
                var university = query.GetUniversityKey(row.Id);
                result.Add(new(row.Row.RowNumber, row.Year, row.Semester, master, source.DataSource, university, row.Items));
            }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw MoeTuitionAndMiscellaneousFeesExemptionReadSourceStage.Fail("ReferenceLookupUnavailable", "校12參照查詢失敗。", row.Row.RowNumber); }
        }
        return new(source.OriginalPath, result);
    }

    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionRuled> IStage<MoeTuitionAndMiscellaneousFeesExemptionValidated, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionRuled>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MoeTuitionAndMiscellaneousFeesExemptionRuled, MoeTuitionAndMiscellaneousFeesExemptionShaped>
{
    public MoeTuitionAndMiscellaneousFeesExemptionShaped Execute(MoeTuitionAndMiscellaneousFeesExemptionRuled input) => new(input.OriginalPath, input.Rows.SelectMany(r => r.Items.Select(i => new MoeTuitionAndMiscellaneousFeesExemptionTargetRow(r.ReportMasterKey, r.DataSource, r.UniversityKey, i.Kind, i.Count))).ToArray());
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionShaped> IStage<MoeTuitionAndMiscellaneousFeesExemptionRuled, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionShaped>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MoeTuitionAndMiscellaneousFeesExemptionShaped, MoeTuitionAndMiscellaneousFeesExemptionWritePlan>
{
    public MoeTuitionAndMiscellaneousFeesExemptionWritePlan Execute(MoeTuitionAndMiscellaneousFeesExemptionShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new MoeTuitionAndMiscellaneousFeesExemptionPlanRow(i, "", 1, r.ReportMasterKey, r.DataSource, r.UniversityKey, r.Kind, r.Count, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionWritePlan> IStage<MoeTuitionAndMiscellaneousFeesExemptionShaped, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionCommitStage(IMoeTuitionAndMiscellaneousFeesExemptionPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MoeTuitionAndMiscellaneousFeesExemptionWritePlan, MoeTuitionAndMiscellaneousFeesExemptionCommitResult>
{
    public MoeTuitionAndMiscellaneousFeesExemptionCommitResult Execute(MoeTuitionAndMiscellaneousFeesExemptionWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionCommitResult> IStage<MoeTuitionAndMiscellaneousFeesExemptionWritePlan, ErrorCollection<MoeTuitionAndMiscellaneousFeesExemptionCommitResult>>.Execute(MoeTuitionAndMiscellaneousFeesExemptionWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MoeTuitionAndMiscellaneousFeesExemptionProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MoeTuitionAndMiscellaneousFeesExemptionCommitResult, MoeTuitionAndMiscellaneousFeesExemptionOutcome>
{
    public MoeTuitionAndMiscellaneousFeesExemptionOutcome Execute(MoeTuitionAndMiscellaneousFeesExemptionCommitResult input) { context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount); return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence); }
}
