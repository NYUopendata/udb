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
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;
[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoeTuitionFeeStandardReadSourceStage(IUniversityQueryService universities, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, MoeTuitionFeeStandardSource>
{
    public MoeTuitionFeeStandardSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.moe-tuition-fee-standard.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex)when (ex is not OutOfMemoryException)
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
        var codeColumns = headers.Where(x => x.Value == "學校代碼").Select(x => x.Key).ToArray();
        var rows = new List<MoeTuitionFeeStandardSourceRow>();
        var cache = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            var code = codeColumns.Length == 1 ? cells.FirstOrDefault(c => c.Column == codeColumns[0])?.Value.Trim().Replace('\u00a0', ' ') ?? "" : "";
            if (!cache.TryGetValue(code, out var key))
            {
                try
                {
                    key = universities.GetUniversityKey(code)?.UNIVERSITY_KEY ?? "";
                }
                catch (Exception ex)when (ex is not OutOfMemoryException)
                {
                    throw Fail("UniversityLookupUnavailable", "學校參照不可用或有歧義。");
                }

                cache[code] = key;
            }

            rows.Add(new(checked((int)(row.RowIndex?.Value ?? 0)), cells, key));
        }

        return new(original, headers, rows, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
    }

    private static bool HasSymlink(string path)
    {
        for (string? current = Path.GetFullPath(path); current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null)
                return true;
        return false;
    }

    private static bool HashMatches(string path, string? expected) => string.Equals(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))), expected, StringComparison.OrdinalIgnoreCase);
    private static IReadOnlyList<MoeTuitionFeeStandardCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<MoeTuitionFeeStandardCell>();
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
                if (!blank && format is not (0 or 3 or 49))
                    throw Fail("UnsupportedNumericFormat", "不支援未核准數值格式。");
                if (raw.Length > 0 && decimal.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
                {
                    if (format == 3 && number != decimal.Truncate(number))
                        throw Fail("UnsupportedNumericFormat", "格式 #,##0 的非整數值尚未核准，拒絕捨入。");
                    raw = number.ToString(format == 3 ? "N0" : "G29", CultureInfo.InvariantCulture);
                }
            }
            else if (cell.DataType.Value != CellValues.String)
                throw Fail("UnsupportedSourceShape", "不支援此儲存格型別。");
            result.Add(new(col - 1, raw, blank));
        }

        return result;
    }

    internal static AccountingImportException Fail(string code, string message, int? row = null, string? field = null) => new([new(code, message, row, field)]);
    ErrorCollection<MoeTuitionFeeStandardSource> IStage<ImportRequest, ErrorCollection<MoeTuitionFeeStandardSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class MoeTuitionFeeStandardValidateStage(AccountingSeedPipelineContext context) : IValidateStage<MoeTuitionFeeStandardSource, MoeTuitionFeeStandardValidated>
{
    public MoeTuitionFeeStandardValidated Execute(MoeTuitionFeeStandardSource input)
    {
        var headers = input.Headers.Values.ToArray();
        if (headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || !headers.Contains("學年度") || !headers.Contains("學校代碼") || !headers.Any(MoeTuitionFeeStandardApplyBusinessRulesStage.Classifications.ContainsKey))
            throw MoeTuitionFeeStandardReadSourceStage.Fail("InvalidHeaders", "表頭缺漏、重複或沒有已知分類。");
        return new(input);
    }

    ErrorCollection<MoeTuitionFeeStandardValidated> IStage<MoeTuitionFeeStandardSource, ErrorCollection<MoeTuitionFeeStandardValidated>>.Execute(MoeTuitionFeeStandardSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class MoeTuitionFeeStandardApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<MoeTuitionFeeStandardValidated, MoeTuitionFeeStandardRuled>
{
    public static IReadOnlyDictionary<string, string> Classifications { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["日間學制學士班學雜費收費基準醫學系"] = "DB1",
        ["日間學制學士班學雜費收費基準牙醫學系"] = "DB2",
        ["日間學制學士班學雜費收費基準醫學院"] = "DB3",
        ["日間學制學士班學雜費收費基準工學院"] = "DB4",
        ["日間學制學士班學雜費收費基準理農學院"] = "DB5",
        ["日間學制學士班學雜費收費基準商學院"] = "DB6",
        ["日間學制學士班學雜費收費基準文法學院"] = "DB7",
        ["日間學制學士班學雜費收費基準其他"] = "DB8",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)工業類"] = "D21",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)商管類"] = "D22",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)醫護類"] = "D23",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)其他"] = "D24",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)護理類"] = "D25",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)衛生類"] = "D26",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)家事類"] = "D27",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)商業類"] = "D28",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)農業與食品類"] = "D29",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)餐旅類"] = "D30",
        ["日間學制副學士班學雜費收費基準(五專後2年、二專)藝術與設計類"] = "D31",
    };

    public MoeTuitionFeeStandardRuled Execute(MoeTuitionFeeStandardValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, code)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT"),
            ("教育部", "MOE")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = code;
        var rows = new List<MoeTuitionFeeStandardBusinessRow>();
        foreach (var row in source.Rows)
        {
            var yearRaw = "";
            var fees = new List<KeyValuePair<string, string>>();
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw MoeTuitionFeeStandardReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Replace('\u00a0', ' ').Trim();
                if (header == "學年度")
                    yearRaw = value;
                if (Classifications.TryGetValue(header, out var code))
                    fees.Add(new(code, value));
            }

            if (!int.TryParse(yearRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
                throw MoeTuitionFeeStandardReadSourceStage.Fail("InvalidYear", "學年度必須可轉為 Int32。", row.RowNumber, "學年度");
            rows.Add(new(year, row.UniversityKey.Replace('\u00a0', ' '), fees));
        }

        return new(source.OriginalPath, origin, source.AuditDate, rows);
    }

    ErrorCollection<MoeTuitionFeeStandardRuled> IStage<MoeTuitionFeeStandardValidated, ErrorCollection<MoeTuitionFeeStandardRuled>>.Execute(MoeTuitionFeeStandardValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class MoeTuitionFeeStandardShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<MoeTuitionFeeStandardRuled, MoeTuitionFeeStandardShaped>
{
    public MoeTuitionFeeStandardShaped Execute(MoeTuitionFeeStandardRuled input) => new(input.OriginalPath, input.AuditDate, input.Rows.SelectMany(r => r.Fees.Select(f => new MoeTuitionFeeStandardTargetRow(r.Year, input.DataSource, r.UniversityKey, f.Key, f.Value))).ToArray());
    ErrorCollection<MoeTuitionFeeStandardShaped> IStage<MoeTuitionFeeStandardRuled, ErrorCollection<MoeTuitionFeeStandardShaped>>.Execute(MoeTuitionFeeStandardRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class MoeTuitionFeeStandardPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<MoeTuitionFeeStandardShaped, MoeTuitionFeeStandardWritePlan>
{
    public MoeTuitionFeeStandardWritePlan Execute(MoeTuitionFeeStandardShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new MoeTuitionFeeStandardPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.Classification, r.Fee, "Y", "N", input.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<MoeTuitionFeeStandardWritePlan> IStage<MoeTuitionFeeStandardShaped, ErrorCollection<MoeTuitionFeeStandardWritePlan>>.Execute(MoeTuitionFeeStandardShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoeTuitionFeeStandardCommitStage(IMoeTuitionFeeStandardPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<MoeTuitionFeeStandardWritePlan, MoeTuitionFeeStandardCommitResult>
{
    public MoeTuitionFeeStandardCommitResult Execute(MoeTuitionFeeStandardWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<MoeTuitionFeeStandardCommitResult> IStage<MoeTuitionFeeStandardWritePlan, ErrorCollection<MoeTuitionFeeStandardCommitResult>>.Execute(MoeTuitionFeeStandardWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class MoeTuitionFeeStandardProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<MoeTuitionFeeStandardCommitResult, MoeTuitionFeeStandardOutcome>
{
    public MoeTuitionFeeStandardOutcome Execute(MoeTuitionFeeStandardCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
