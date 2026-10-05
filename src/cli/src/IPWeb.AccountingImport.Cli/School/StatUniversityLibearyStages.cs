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
public sealed class StatUniversityLibearyReadSourceStage(IStatUniversityLibearyQueryService universities, Func<DateTime> clock, AccountingSeedPipelineContext context) : IReadSourceStage<ImportRequest, StatUniversityLibearySource>
{
    public StatUniversityLibearySource Execute(ImportRequest input)
    {
        string original;
        try
        {
            using var manifest = JsonDocument.Parse(File.ReadAllText(input.SourceManifestPath ?? ""));
            var root = manifest.RootElement;
            original = root.GetProperty("sourcePath").GetString() ?? "";
            var output = root.GetProperty("outputPath").GetString() ?? "";
            if (root.GetProperty("schema").GetString() != "ipweb.school.stat-university-libeary.source-manifest.v1" || !Path.IsPathFullyQualified(original) || !Path.IsPathFullyQualified(output) || Path.GetFullPath(input.FilePath) != output || original == output || HasSymlink(original) || HasSymlink(output) || HasSymlink(input.SourceManifestPath!) || !HashMatches(original, root.GetProperty("sourceSha256").GetString()) || !HashMatches(output, root.GetProperty("outputSha256").GetString()) || !File.ReadAllBytes(original).SequenceEqual(File.ReadAllBytes(output)))
                throw new InvalidDataException();
        }
        catch (Exception ex)when (ex is not OutOfMemoryException)
        {
            throw Fail("InvalidSourceManifest", "原件、byte-copy 與 manifest 路徑及 SHA 必須一致。");
        }

        if (input.SheetName is not null)
            throw Fail("UnsupportedWorksheetSelection", "校5僅接受第一工作表。");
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
        var rows = new List<StatUniversityLibearySourceRow>();
        foreach (var row in physical.Skip(1))
        {
            var cells = Cells(book, row, shared);
            if (cells.All(c => c.IsBlank))
                break;
            var universityKey = "";
            var auditDates = new Dictionary<int, string>();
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
                    if (StatUniversityLibearyApplyBusinessRulesStage.ItemMappings.ContainsKey(header))
                        auditDates[cell.Column] = clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
                }

                rows.Add(new(checked((int)row.RowIndex!.Value), cells, universityKey, auditDates));
            }
            catch (AccountingImportException)
            {
                throw;
            }
            catch (Exception ex)when (ex is not OutOfMemoryException)
            {
                throw Fail("ReferenceLookupUnavailable", "校5參照或時鐘不可用。", checked((int)row.RowIndex!.Value));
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
    private static IReadOnlyList<StatUniversityLibearyCell> Cells(WorkbookPart book, Row row, string[] shared)
    {
        var result = new List<StatUniversityLibearyCell>();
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
                        throw Fail("UnsupportedNumericPrecision", "校5 numeric General 必須為 Int32 整數。");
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
    ErrorCollection<StatUniversityLibearySource> IStage<ImportRequest, ErrorCollection<StatUniversityLibearySource>>.Execute(ImportRequest input) => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, context, _ => 1, x => x.Rows.Count, x => context.SetSourceRowCount(x.Rows.Count));
}

[Stage("Validate")]
public sealed class StatUniversityLibearyValidateStage(AccountingSeedPipelineContext context) : IValidateStage<StatUniversityLibearySource, StatUniversityLibearyValidated>
{
    public StatUniversityLibearyValidated Execute(StatUniversityLibearySource input)
    {
        var required = new[]
        {
            "學年度",
            "學校代碼"
        }.Concat(StatUniversityLibearyApplyBusinessRulesStage.ItemMappings.Keys).ToArray();
        var headers = input.Headers.Values.ToArray();
        if (input.Rows.Count == 0 || headers.Distinct(StringComparer.Ordinal).Count() != headers.Length || required.Any(h => !headers.Contains(h)))
            throw StatUniversityLibearyReadSourceStage.Fail("InvalidHeaders", "校5完整23項來源表頭缺漏、重複或來源無資料。");
        foreach (var row in input.Rows)
        {
            var present = new HashSet<string>(StringComparer.Ordinal);
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!input.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityLibearyReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                present.Add(header);
            }

            if (required.Any(h => !present.Contains(h)))
                throw StatUniversityLibearyReadSourceStage.Fail("IncompleteItemProfile", "每列必須含年度、學校碼及23項實體儲存格，不補零。", row.RowNumber);
        }

        return new(input);
    }

    ErrorCollection<StatUniversityLibearyValidated> IStage<StatUniversityLibearySource, ErrorCollection<StatUniversityLibearyValidated>>.Execute(StatUniversityLibearySource input) => AccountingSeedStageExecution.Execute("Validate", Execute, input, context, x => x.Rows.Count, x => x.Source.Rows.Count);
}

[Stage("ApplyBusinessRules")]
public sealed class StatUniversityLibearyApplyBusinessRulesStage(AccountingSeedPipelineContext context) : IApplyBusinessRulesStage<StatUniversityLibearyValidated, StatUniversityLibearyRuled>
{
    internal static readonly IReadOnlyDictionary<string, string> ItemMappings = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["總類"] = "C1",
        ["哲學類"] = "C2",
        ["宗教類"] = "C3",
        ["自然科學類"] = "C4",
        ["應用科學類"] = "C5",
        ["社會科學類"] = "C6",
        ["史地類(含世界史地類)"] = "C7",
        ["語言文學類"] = "C8",
        ["藝術類"] = "C9",
        ["外文圖書"] = "F1",
        ["期刊合訂本(含未以圖書編目/冊數)"] = "P1",
        ["線上資料庫(種)"] = "E1",
        ["光碟及其他類型資料庫(種)"] = "E2",
        ["電子期刊(種)"] = "E3",
        ["電子書(種)"] = "E4",
        ["視聽資料(件)"] = "M3",
        ["報紙(種)"] = "P2",
        ["期刊中日文(種)"] = "P3",
        ["期刊西文(種)"] = "P4",
        ["圖書閱覽座位數"] = "S1",
        ["借書(含視聽資料及其他館藏)人次"] = "S2",
        ["圖書(含視聽資料及其他館藏)借閱冊數"] = "S3",
        ["線上及光碟資料庫(含電子書及電子期刊)人次"] = "S4"
    };
    public StatUniversityLibearyRuled Execute(StatUniversityLibearyValidated input)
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
        var rows = new List<StatUniversityLibearyBusinessRow>();
        foreach (var row in source.Rows)
        {
            var year = 0;
            var items = new List<StatUniversityLibearyItem>();
            foreach (var cell in row.Cells)
            {
                if (cell.IsBlank && cell.Column > row.Cells.Count)
                    break;
                if (!source.Headers.TryGetValue(cell.Column, out var header))
                    throw StatUniversityLibearyReadSourceStage.Fail("MissingCellHeader", "實體欄缺少表頭。", row.RowNumber);
                if (header == "學年度")
                    year = Count(cell.Value.Trim(), row.RowNumber, header);
                if (ItemMappings.TryGetValue(header, out var midea))
                    items.Add(new(midea, Count(cell.Value.Trim(), row.RowNumber, header), row.AuditDates[cell.Column]));
            }

            rows.Add(new(year, origin, row.UniversityKey, items));
        }

        return new(source.OriginalPath, rows);
    }

    private static int Count(string value, int row, string field)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.GetCultureInfo("zh-TW"), out var count))
            throw StatUniversityLibearyReadSourceStage.Fail("InvalidCount", "年度與館藏數量必須可解析為Int32。", row, field);
        return count;
    }

    ErrorCollection<StatUniversityLibearyRuled> IStage<StatUniversityLibearyValidated, ErrorCollection<StatUniversityLibearyRuled>>.Execute(StatUniversityLibearyValidated input) => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, context, x => x.Source.Rows.Count, x => x.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class StatUniversityLibearyShapeTargetStage(AccountingSeedPipelineContext context) : IShapeTargetStage<StatUniversityLibearyRuled, StatUniversityLibearyShaped>
{
    public StatUniversityLibearyShaped Execute(StatUniversityLibearyRuled input) => new(input.OriginalPath, input.Rows.SelectMany(r => r.Items.Select(i => new StatUniversityLibearyTargetRow(r.Year, r.DataSource, r.UniversityKey, i.Midea, i.Count, i.AuditDate))).ToArray());
    ErrorCollection<StatUniversityLibearyShaped> IStage<StatUniversityLibearyRuled, ErrorCollection<StatUniversityLibearyShaped>>.Execute(StatUniversityLibearyRuled input) => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("PrepareWrite")]
public sealed class StatUniversityLibearyPrepareWriteStage(AccountingSeedPipelineContext context) : IPrepareWriteStage<StatUniversityLibearyShaped, StatUniversityLibearyWritePlan>
{
    public StatUniversityLibearyWritePlan Execute(StatUniversityLibearyShaped input) => new(context.Request.Target == ReportPersistenceTarget.Json, input.OriginalPath, input.Rows.Select((r, i) => new StatUniversityLibearyPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey, r.Midea, r.Count, "Y", "N", r.AuditDate, "Robot", 1)).ToArray());
    ErrorCollection<StatUniversityLibearyWritePlan> IStage<StatUniversityLibearyShaped, ErrorCollection<StatUniversityLibearyWritePlan>>.Execute(StatUniversityLibearyShaped input) => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context, x => x.Rows.Count, x => x.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatUniversityLibearyCommitStage(IStatUniversityLibearyPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<StatUniversityLibearyWritePlan, StatUniversityLibearyCommitResult>
{
    public StatUniversityLibearyCommitResult Execute(StatUniversityLibearyWritePlan input) => new(persistence.Commit(input, context.Request));
    ErrorCollection<StatUniversityLibearyCommitResult> IStage<StatUniversityLibearyWritePlan, ErrorCollection<StatUniversityLibearyCommitResult>>.Execute(StatUniversityLibearyWritePlan input) => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, x => x.Rows.Count, x => x.Persistence.PreparedRowCount);
}

[Stage("ProjectResult")]
public sealed class StatUniversityLibearyProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<StatUniversityLibearyCommitResult, StatUniversityLibearyOutcome>
{
    public StatUniversityLibearyOutcome Execute(StatUniversityLibearyCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Persistence.PreparedRowCount, input.Persistence.PreparedRowCount);
        return new(true, context.SourceRowCount, input.Persistence.PreparedRowCount, [], context.SnapshotStageTraces(), input.Persistence);
    }
}
