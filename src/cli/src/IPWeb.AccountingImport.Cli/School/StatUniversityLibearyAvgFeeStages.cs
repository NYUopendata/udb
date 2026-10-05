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
public sealed class StatUniversityLibearyAvgFeeReadSourceStage(IStatUniversityLibearyQueryService universities, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, StatUniversityLibearyAvgFeeSource>
{
    public StatUniversityLibearyAvgFeeSource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.stat-university-libeary-avg-fee.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex)when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校6僅接受第一工作表。");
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
        var rows = new List<StatUniversityLibearyAvgFeeSourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            var universityKey = "";
            try
            {
                foreach (var cell in cells)
                {
                    if (cell.IsBlank && cell.Column > cells.Count)
                        break;
                    if (!headers.TryGetValue(cell.Column, out var header))
                        throw Fail("MissingCellHeader", "實體欄缺少表頭。", checked((int)row.RowIndex!.Value));
                    if (header == "學校代碼")
                        universityKey = universities.GetUniversityKey(cell.Value.Trim().PadLeft(4, '0'));
                }

                rows.Add(new(checked((int)row.RowIndex!.Value), cells, universityKey, clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture)));
            }
            catch (AccountingImportException)
            {
                throw;
            }
            catch (Exception ex)when (ex is not OutOfMemoryException)
            {
                throw Fail("ReferenceLookupUnavailable", "校6參照或時鐘不可用。", checked((int)row.RowIndex!.Value));
            }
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
    private static IReadOnlyList<StatUniversityLibearyAvgFeeCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<StatUniversityLibearyAvgFeeCell>();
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
                        throw Fail("UnsupportedNumericPrecision", "校6 numeric General 必須為 Int32 整數。");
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
    ErrorCollection<StatUniversityLibearyAvgFeeSource> IStage<ImportRequest, ErrorCollection<StatUniversityLibearyAvgFeeSource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class StatUniversityLibearyAvgFeeValidateStage(AccountingSeedPipelineContext context) : IValidateStage<StatUniversityLibearyAvgFeeSource, StatUniversityLibearyAvgFeeValidated>
{
    public StatUniversityLibearyAvgFeeValidated Execute(StatUniversityLibearyAvgFeeSource input)
    {
        string[] required = ["學年度", "學校代碼"];
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidHeaders", "年度/學校碼表頭缺漏、重複或來源無資料。");
        return new(input);
    }

    ErrorCollection<StatUniversityLibearyAvgFeeValidated> IStage<StatUniversityLibearyAvgFeeSource, ErrorCollection<StatUniversityLibearyAvgFeeValidated>>.Execute(StatUniversityLibearyAvgFeeSource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class StatUniversityLibearyAvgFeeApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<StatUniversityLibearyAvgFeeValidated, StatUniversityLibearyAvgFeeRuled>
{
    private const NumberStyles Styles = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("zh-TW");
    public StatUniversityLibearyAvgFeeRuled Execute(StatUniversityLibearyAvgFeeValidated input)
    {
        var source = input.Source;
        var origin = "";
        foreach (var(token, value)in new[]
        {
            ("高教", "HEDB"),
            ("技專", "TVEDB"),
            ("統計處", "STAT")
        }

        )
            if (source.OriginalPath.Contains(token, StringComparison.Ordinal))
                origin = value;
        var rows = new List<StatUniversityLibearyAvgFeeBusinessRow>();
        foreach (var row in source.Rows)
        {
            string? yearText = null;
            var values = new decimal[10];
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                var value = cell.Value.Trim();
                if (header == "學年度")
                {
                    yearText = value;
                    continue;
                }

                if (header == "學校代碼")
                    continue;
                // Legacy parses the current YEAR before comparing every other header, including metadata.
                var year = Year(yearText, row.RowNumber);
                var index = -1;
                for (var offset = 2; offset <= 4; offset++)
                {
                    var prefix = $"{year - offset}學年度";
                    if (header == prefix + "購買圖書經費")
                        index = (offset - 2) * 3;
                    if (header == prefix + "學生數")
                        index = (offset - 2) * 3 + 1;
                    if (header == prefix + "每生平均圖書經費")
                        index = (offset - 2) * 3 + 2;
                }

                if (header == "近3學年度圖書經費之平均")
                    index = 9;
                if (index < 0)
                    continue;
                if (index is 1 or 4 or 7)
                {
                    if (!int.TryParse(value, Styles, Culture, out var number))
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidStudentCount", "學生數須符合Int32及既有數值格式。", row.RowNumber, header);
                    values[index] = number;
                }
                else
                {
                    if (!decimal.TryParse(value, Styles, Culture, out var number))
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidFee", "費用須符合decimal及既有數值格式。", row.RowNumber, header);
                    var rounded = Math.Round(number, 0, MidpointRounding.AwayFromZero);
                    if (rounded < -999999999999999999m || rounded > 999999999999999999m)
                        throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("FeeOutOfRange", "費用超過numeric(18,0)。", row.RowNumber, header);
                    values[index] = rounded;
                }
            }

            rows.Add(new(Year(yearText, row.RowNumber), origin, row.UniversityKey, values[0], (int)values[1], values[2], values[3], (int)values[4], values[5], values[6], (int)values[7], values[8], values[9], row.AuditDate));
        }

        return new(source.OriginalPath, rows);
    }

    private static int Year(string? value, int row)
    {
        if (!int.TryParse(value, NumberStyles.Integer, Culture, out var year))
            throw StatUniversityLibearyAvgFeeReadSourceStage.Fail("InvalidYear", "必須先讀取合法年度，缺少年度不等於0。", row, "學年度");
        return year;
    }

    ErrorCollection<StatUniversityLibearyAvgFeeRuled> IStage<StatUniversityLibearyAvgFeeValidated, ErrorCollection<StatUniversityLibearyAvgFeeRuled>>.Execute(StatUniversityLibearyAvgFeeValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class StatUniversityLibearyAvgFeeShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<StatUniversityLibearyAvgFeeRuled, StatUniversityLibearyAvgFeeShaped>
{
    public StatUniversityLibearyAvgFeeShaped Execute(StatUniversityLibearyAvgFeeRuled input) => new(input.OriginalPath, input.Rows.Select(r => new StatUniversityLibearyAvgFeeTargetRow(r.Year, r.DataSource, r.UniversityKey, r.CurrentBookFee, r.CurrentStudentCount, r.CurrentStudentAvgFee, r.Nearly1BookFee, r.Nearly1StudentCount, r.Nearly1StudentAvgFee, r.Nearly2BookFee, r.Nearly2StudentCount, r.Nearly2StudentAvgFee, r.Nearly3BookFee, r.AuditDate)).ToArray());
    ErrorCollection<StatUniversityLibearyAvgFeeShaped> IStage<StatUniversityLibearyAvgFeeRuled, ErrorCollection<StatUniversityLibearyAvgFeeShaped>>.Execute(StatUniversityLibearyAvgFeeRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class StatUniversityLibearyAvgFeePrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<StatUniversityLibearyAvgFeeShaped, StatUniversityLibearyAvgFeeWritePlan>
{
    public StatUniversityLibearyAvgFeeWritePlan Execute(StatUniversityLibearyAvgFeeShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new StatUniversityLibearyAvgFeePlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.CurrentBookFee, r.CurrentStudentCount, r.CurrentStudentAvgFee, r.Nearly1BookFee, r.Nearly1StudentCount, r.Nearly1StudentAvgFee, r.Nearly2BookFee, r.Nearly2StudentCount, r.Nearly2StudentAvgFee, r.Nearly3BookFee, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<StatUniversityLibearyAvgFeeWritePlan> IStage<StatUniversityLibearyAvgFeeShaped, ErrorCollection<StatUniversityLibearyAvgFeeWritePlan>>.Execute(StatUniversityLibearyAvgFeeShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatUniversityLibearyAvgFeeCommitStage(IStatUniversityLibearyAvgFeePersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<StatUniversityLibearyAvgFeeWritePlan, StatUniversityLibearyAvgFeeCommitResult>
{
    public StatUniversityLibearyAvgFeeCommitResult Execute(StatUniversityLibearyAvgFeeWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<StatUniversityLibearyAvgFeeCommitResult> IStage<StatUniversityLibearyAvgFeeWritePlan, ErrorCollection<StatUniversityLibearyAvgFeeCommitResult>>.Execute(StatUniversityLibearyAvgFeeWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class StatUniversityLibearyAvgFeeProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<StatUniversityLibearyAvgFeeCommitResult, StatUniversityLibearyAvgFeeOutcome>
{
    public StatUniversityLibearyAvgFeeOutcome Execute(StatUniversityLibearyAvgFeeCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
